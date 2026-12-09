using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using KTech.Log;
using UnityEngine;

namespace KTech.App
{
    //@brief 앱의 단일 시작점. 게임은 이 클래스를 상속해 CreateContexts에서 Context를 의존 순서대로 만들어 돌려준다.
    public abstract class CompositionRoot : MonoBehaviour
    {
        private ContextRunner _runner = null;

        protected virtual void Awake()
        {
            DontDestroyOnLoad(gameObject);

            try
            {
                _runner = new ContextRunner(CreateContexts());
            }
            catch (Exception exception)
            {
                KLog.LogException(exception);
                OnBootFailed(exception);
            }
        }

        protected virtual void Start()
        {
            RunBootAsync().Forget();
        }

        protected virtual void Update()
        {
            _runner?.Update();
        }

        protected virtual void OnDestroy()
        {
            _runner?.Release();
        }

        //@brief 이 앱의 Context를 실행 순서(의존 순서)대로 만들어 돌려준다. 해제는 그 역순이다.
        protected abstract IReadOnlyList<IContext> CreateContexts();

        //@brief 단계 하나가 끝날 때마다 (끝난 단계 수 / 전체 단계 수)로 불린다. 부팅을 시작할 때 0을 한 번 받는다.
        protected virtual void OnBootProgress(float InProgress)
        {
        }

        //@brief 모든 Context의 진입이 끝나면 한 번 불린다.
        protected virtual void OnBootCompleted()
        {
        }

        //@brief CreateContexts나 부팅 단계에서 예외가 나면 한 번 불린다. 예외 로그는 이미 남겼다. 오류 안내나 종료를 여기서 정한다.
        protected virtual void OnBootFailed(Exception InException)
        {
        }

        private async UniTaskVoid RunBootAsync()
        {
            try
            {
                await _runner.RunBootAsync(OnBootProgress, destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception)
            {
                KLog.LogException(exception);
                OnBootFailed(exception);
                return;
            }

            OnBootCompleted();
        }
    }
}