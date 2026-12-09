using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace KTech.UI.UGUI
{
    //@brief 모든 uGUI UI(위젯, 셀, 윈도우, 팝업)의 뿌리. Unity 메시지를 받아 수명 재정의 함수(Initialize, BindUIEvent, UnbindUIEvent, Terminate)를 부른다.
    public abstract partial class UIWidgetBase : UIBehaviour
    {
        private readonly List<IDisposable> _bindings = new List<IDisposable>();

        protected sealed override void Awake()
        {
            InitializeBase();
            Initialize();
        }

        protected sealed override void OnEnable()
        {
            BindBaseEvent();
            BindUIEvent();
        }

        protected sealed override void OnDisable()
        {
            UnbindUIEvent();
            UnbindBaseEvent();
            ReleaseBindings();
        }

        protected sealed override void OnDestroy()
        {
            Terminate();
            TerminateBase();
        }

        //@brief 처음 한 번. 자식 참조 캐시, 초기 상태를 정한다.
        protected virtual void Initialize()
        {
        }

        //@brief 켜질 때마다. BindEvent, AddBinding으로 이벤트를 연결한다.
        protected virtual void BindUIEvent()
        {
        }

        //@brief 꺼질 때마다. BindEvent, AddBinding으로 연결한 것은 이 뒤에 자동 해제되므로 그 밖의 정리만 한다.
        protected virtual void UnbindUIEvent()
        {
        }

        //@brief 파괴될 때 한 번.
        protected virtual void Terminate()
        {
        }

        //@brief 이 어셈블리의 기반 클래스(UIBase 등)만 쓰는 재정의 함수. 하위 게임 코드의 재정의 함수보다 먼저 불린다.
        private protected virtual void InitializeBase()
        {
        }

        private protected virtual void BindBaseEvent()
        {
        }

        //@brief 하위 게임 코드의 UnbindUIEvent 뒤, 구독 해제 전에 불린다.
        private protected virtual void UnbindBaseEvent()
        {
        }

        private protected virtual void TerminateBase()
        {
        }

        //@brief OnDisable 때 해제할 구독을 넘긴다(R3 Subscribe 결과 등).
        protected void AddBinding(IDisposable InBinding)
        {
            _bindings.Add(InBinding);
        }

        private void ReleaseBindings()
        {
            for (int i = 0, length = _bindings.Count; i < length; ++i)
            {
                _bindings[i].Dispose();
            }

            _bindings.Clear();
        }
    }
}