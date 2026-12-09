using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using KTech.Log;

namespace KTech.App
{
    //@brief Context 목록을 단계 규칙대로 실행한다. 부팅(로드 → 초기화 → 진입), 매 프레임 Update, 역순 해제.
    public sealed class ContextRunner
    {
        private readonly IContext[] _contexts = null;
        private int _loadStartedCount = 0;
        private int _loadedCount = 0;
        private bool _isReleased = false;
        public bool IsBootCompleted { get; private set; } = false;
        private static readonly int PHASE_COUNT = 3;

        public ContextRunner(IReadOnlyList<IContext> InContexts)
        {
            _contexts = new IContext[InContexts.Count];
            for (int i = 0, length = InContexts.Count; i < length; ++i)
            {
                _contexts[i] = InContexts[i];
            }
        }

        //@brief 모든 Context를 단계마다 끝까지 실행한다. 로드는 목록 순서대로 하나씩, 그다음 전원 Initialize, 그다음 진입을 하나씩 기다린다.
        public async UniTask RunBootAsync(Action<float> InOnProgress, CancellationToken InCancellation)
        {
            var totalSteps = _contexts.Length * PHASE_COUNT;
            var completedSteps = 0;
            InOnProgress?.Invoke(0f);

            for (int i = 0, length = _contexts.Length; i < length; ++i)
            {
                _loadStartedCount = i + 1;

                await _contexts[i].OnLoadAsync(InCancellation);

                _loadedCount = i + 1;

                ReportProgress(InOnProgress, ++completedSteps, totalSteps);
            }

            for (int i = 0, length = _contexts.Length; i < length; ++i)
            {
                _contexts[i].Initialize();
                ReportProgress(InOnProgress, ++completedSteps, totalSteps);
            }

            for (int i = 0, length = _contexts.Length; i < length; ++i)
            {
                await _contexts[i].OnEnterAsync(InCancellation);

                ReportProgress(InOnProgress, ++completedSteps, totalSteps);
            }

            IsBootCompleted = true;
        }

        //@brief 로드가 끝난 Context의 Update를 목록 순서대로 부른다.
        public void Update()
        {
            for (int i = 0; i < _loadedCount; ++i)
            {
                try
                {
                    _contexts[i].Update();
                }
                catch (Exception exception)
                {
                    KLog.LogException(exception);
                }
            }
        }

        //@brief OnLoadAsync를 시작한 Context를 목록 역순으로 OnRelease한다. 두 번째 호출은 아무것도 하지 않는다.
        public void Release()
        {
            if (_isReleased == true)
                return;

            _isReleased = true;
            for (int i = _loadStartedCount - 1; i >= 0; --i)
            {
                try
                {
                    _contexts[i].OnRelease();
                }
                catch (Exception exception)
                {
                    KLog.LogException(exception);
                }
            }
        }

        private static void ReportProgress(Action<float> InOnProgress, int InCompletedSteps, int InTotalSteps)
        {
            InOnProgress?.Invoke((float)InCompletedSteps / InTotalSteps);
        }
    }
}