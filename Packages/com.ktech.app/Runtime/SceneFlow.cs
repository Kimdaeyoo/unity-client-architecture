using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using KTech.DI;
using UnityEngine.Scripting;

namespace KTech.App
{
    //@brief 씬 전환의 순서를 맡는다. 새 씬 로드 → 활성화 → 루트 찾기 → 주입 → 진입 → 이전 씬 이탈 → 이전 씬 언로드 → 완료 알림.
    public sealed class SceneFlow
    {
        private readonly ISceneLoader _loader = null;
        private readonly Scope _scope = null;
        private ISceneRoot _currentRoot = null;

        private string _currentSceneName = string.Empty;
        public string CurrentSceneName => _currentSceneName;
        
        public bool IsTransitioning { get; private set; } = false;

        [Preserve]
        public SceneFlow(ISceneLoader InLoader, Scope InScope)
        {
            _loader = InLoader;
            _scope = InScope;
        }

        //@brief InSceneName 씬으로 전환한다. 끝나면 그 씬이 현재 씬이다.
        public async UniTask TransitionToAsync(string InSceneName, CancellationToken InCancellation)
        {
            if (string.IsNullOrEmpty(_currentSceneName) == true)
            {
                _currentSceneName = _loader.GetActiveSceneName();
            }

            IsTransitioning = true;
            try
            {
                var previousSceneName = _currentSceneName;
                var previousRoot = _currentRoot;
                var nextRoot = await EnterNextSceneAsync(InSceneName, previousSceneName, InCancellation);

                _currentRoot = nextRoot;
                _currentSceneName = InSceneName;

                if (previousRoot != null)
                {
                    await previousRoot.ExitAsync();
                }

                if (string.IsNullOrEmpty(previousSceneName) == false)
                {
                    await _loader.UnloadAsync(previousSceneName);
                }
            }
            finally
            {
                IsTransitioning = false;
            }

            _currentRoot?.OnSceneTransitionCompleted();
        }

        //@brief 현재 씬 루트에서 나간다. 씬은 언로드하지 않는다. 다음 TransitionToAsync가 이 씬을 언로드할 때 ExitAsync를 다시 부르지 않는다.
        public async UniTask ExitCurrentAsync()
        {
        }
    }
}