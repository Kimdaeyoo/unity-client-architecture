using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using KTech.Core;

namespace KTech.Data
{
    //@brief 표를 표 단위로 받아 작업 스레드에서 만든다. 동시에 처리하는 표 수를 제한한다.
    public sealed class TableLoader
    {
        public static readonly int DEFAULT_MAX_CONCURRENCY = 4;

        private readonly int _maxConcurrency = 0;

        public TableLoader() : this(DEFAULT_MAX_CONCURRENCY)
        {
        }

        public TableLoader(int InMaxConcurrency)
        {
            _maxConcurrency = InMaxConcurrency;
        }

        public async UniTask<Result> LoadAsync(TableSet InTables, IAsyncTableSource InSource, IProgress<float> InProgress = null, CancellationToken InToken = default)
        {
            InTables.BeginLoad();
            try
            {
                var workerCount = Math.Min(_maxConcurrency, InTables.Count);
                if (workerCount > 0)
                {
                    var batch = await BeginBatchAsync(InTables, InSource, InToken);
                    try
                    {
                        var state = new LoadState(InTables, InSource, InProgress, InToken);
                        var workers = new UniTask[workerCount];
                        for (var i = 0; i < workerCount; ++i)
                        {
                            workers[i] = RunWorkerAsync(state);
                        }

                        await UniTask.WhenAll(workers);
                        InToken.ThrowIfCancellationRequested();

                        if (state.Error.IsEmpty == false)
                            return Result.Fail(state.Error);
                    }
                    finally
                    {
                        batch?.Dispose();
                    }
                }

                return InTables.CompleteLoad();
            }
            finally
            {
                InTables.EndLoad();
            }
        }

        //@brief 칸 하나. 남은 표를 하나씩 가져가 끝까지 처리한다. 상태는 메인 스레드에서만 바꾼다.
        private static async UniTask RunWorkerAsync(LoadState InState)
        {
            while (InState.Error.IsEmpty == true && InState.NextIndex < InState.Tables.Count)
            {
                InState.Token.ThrowIfCancellationRequested();

                var index = InState.NextIndex;
                ++InState.NextIndex;

                var read = await InState.Source.LoadAsync(InState.Tables.GetTableName(index), InState.Token);
                if (read.IsFailure == true)
                {
                    InState.Fail(read.Error);
                    return;
                }

                var bytes = read.Value;
                Result<DataTableBase> created = default;
                Exception exception = null;
                await UniTask.SwitchToThreadPool();
                try
                {
                    created = InState.Tables.CreateTable(index, bytes.Memory);
                }
                catch (Exception caught)
                {
                    exception = caught;
                }
                await UniTask.SwitchToMainThread();
                bytes.Dispose();
                if (exception != null)
                {
                    ExceptionDispatchInfo.Capture(exception).Throw();
                }

                InState.Token.ThrowIfCancellationRequested();

                if (created.IsFailure == true)
                {
                    InState.Fail(created.Error);
                    return;
                }

                InState.Tables.SetTable(index, created.Value);
                ++InState.CompletedCount;
                InState.Progress?.Report((float)InState.CompletedCount / InState.Tables.Count);
            }
        }
    }
}