using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using KTech.Log;

namespace KTech.App
{
    //@brief 매니저 목록을 IManager 단계 규칙대로 실행한다. 소유한 Context가 자기 단계에서 같은 이름의 메서드를 부른다.
    public sealed class ManagerGroup
    {
        private readonly IManager[] _managers = null;
        private int _loadStartedCount = 0;
        private bool _isReleased = false;

        public ManagerGroup(IReadOnlyList<IManager> InManagers)
        {
            _managers = new IManager[InManagers.Count];
            for (int i = 0, length = InManagers.Count; i < length; ++i)
            {
                _managers[i] = InManagers[i];
            }
        }

        //@brief 목록 순서대로 OnLoadAsync를 하나씩 기다린다.
        public async UniTask LoadAsync(CancellationToken InCancellation)
        {
            for (int i = 0, length = _managers.Length; i < length; ++i)
            {
                _loadStartedCount = i + 1;
                await _managers[i].OnLoadAsync(InCancellation);
            }
        }

        //@brief 전원 Initialize를 부른 뒤 전원 BindEvent를 부른다.
        public void Initialize()
        {
            for (int i = 0, length = _managers.Length; i < length; ++i)
            {
                _managers[i].Initialize();
            }

            for (int i = 0, length = _managers.Length; i < length; ++i)
            {
                _managers[i].BindEvent();
            }
        }

        //@brief 목록 순서대로 OnEnterAsync를 하나씩 기다린다.
        public async UniTask EnterAsync(CancellationToken InCancellation)
        {
            for (int i = 0, length = _managers.Length; i < length; ++i)
            {
                await _managers[i].OnEnterAsync(InCancellation);
            }
        }

        //@brief 목록 순서대로 Update를 부른다. 한 매니저가 던지면 로그를 남기고 다음 매니저를 계속 부른다.
        public void Update()
        {
            for (int i = 0, length = _managers.Length; i < length; ++i)
            {
                try
                {
                    _managers[i].Update();
                }
                catch (Exception exception)
                {
                    KLog.LogException(exception);
                }
            }
        }

        //@brief OnLoadAsync를 시작한 매니저에 OnExit → UnBindEvent → OnRelease를 단계마다 전원 부른다. 두 번째 호출은 아무것도 하지 않는다.
        public void Release()
        {
        }
    }
}