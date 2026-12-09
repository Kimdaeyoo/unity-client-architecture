using System;
using System.Collections.Generic;
using KTech.App;
using KTech.Core;
using KTech.DI;
using KTech.Resource;
using KTech.UI.Hovers;
using R3;

namespace KTech.UI.UGUI
{
    //@brief uGUI 윈도우와 팝업을 열고 닫는다. 앱의 매니저(IManager)로 등록한다.
    public sealed partial class UIManager : IManager
    {
        private readonly UIRoot _root = null;
        private readonly Scope _scope = null;
        private readonly IResourceService _resourceService = null;
        private readonly IUIAddressTable _addressTable = null;

        private readonly List<OpenedUI> _openedUIs = new List<OpenedUI>();

        private bool _isWindowOpen = false;

        //@brief 윈도우가 하나라도 열려 있다. 이때 HUD 층이 꺼진다.
        public bool IsWindowOpen => _isWindowOpen;

        private readonly Subject<Unit> _backUnhandled = new Subject<Unit>();
        //@brief 뒤로 가기를 받을 UI가 없었다. 종료 확인 같은 게임 처리를 붙인다.
        public Observable<Unit> OnBackUnhandled => _backUnhandled;

        public UIManager(UIRoot InRoot, Scope InScope, IResourceService InResourceService, IUIAddressTable InAddressTable, UIMotionClock InMotionClock, HoverRegistry InHoverRegistry, ITimeProvider InTimeProvider)
        {
            _root = InRoot;
            _scope = InScope;
            _resourceService = InResourceService;
            _addressTable = InAddressTable;
        }

        public T OpenWindow<T>(Action<T> InSetup = null) where T : UIWindowBase
        {
            var ui = Create<T>(null, ECanvasLayer.Window);
            InSetup?.Invoke(ui);
            CompleteOpen(ui);
            return ui;
        }

        public T OpenPopup<T>(Action<T> InSetup = null, bool InIsOwned = true) where T : UIPopupBase
        {
            var ui = Create<T>(FindOwner(InIsOwned), ECanvasLayer.Popup);
            InSetup?.Invoke(ui);
            CompleteOpen(ui);
            return ui;
        }

        //@brief InUI와 거기에 딸린 UI를 닫는다. 열려 있지 않거나 닫기 잠금 중이면 false.
        public bool Close(UIBase InUI)
        {
            if (IndexOf(InUI) < 0 || InUI.IsCloseLocked == true)
                return false;

            PrepareUIChange();
            CloseTree(InUI);
            RefreshVisibility();
            return true;
        }

        //@brief 열린 UI를 모두 닫는다(닫기 잠금 무시). 씬 전환, 로그아웃 때 쓴다.
        public void CloseAll()
        {
            PrepareUIChange();
            while (_openedUIs.Count > 0)
            {
                CloseTree(_openedUIs[_openedUIs.Count - 1].UI);
            }

            RefreshVisibility();
        }

        //@brief 뒤로 가기를 처리한다. 운반 중이면 취소 → 대기가 입력을 막는 중이면 먹기만 → 메시지박스 → 보이는 팝업(나중에 연 것부터) → 맨 위 윈도우 순서다. 받을 곳이 없으면 OnBackUnhandled를 내고 false.
        public bool HandleBack()
        {
        }

        private UIBase FindOwner(bool InIsOwned)
        {
            return InIsOwned == true && _openedUIs.Count > 0 ? _openedUIs[_openedUIs.Count - 1].UI : null;
        }

        //@brief 만들고 주입하고 층에 올려 켠다. 받을 값 넘기기와 OnOpened는 CompleteOpen 전에 부르는 쪽이 한다.
        private T Create<T>(UIBase InOwner, ECanvasLayer InLayer) where T : UIBase
        {
            if (_addressTable.TryGetAddress(typeof(T), out var address) == false)
            {
                return null;
            }

            var resourceScope = _resourceService.CreateScope();
            if (resourceScope.TryInstantiate(address, _root.GetStaging(), out var instance) == false)
            {
                resourceScope.Dispose();
                return null;
            }

            if (instance.TryGetComponent<T>(out var ui) == false)
            {
                resourceScope.Dispose();
                return null;
            }

            PrepareUIChange();
            var childScope = _scope.CreateChild(new UIScopeInstaller(resourceScope));
            childScope.InjectGameObject(instance);
            var openedUI = new OpenedUI(ui, InOwner, childScope, resourceScope);
            _openedUIs.Add(openedUI);

            instance.transform.SetParent(_root.GetCanvas(InLayer).transform, false);
            instance.transform.SetAsLastSibling();
            openedUI.CloseSubscription = ui.OnCloseRequested.Subscribe(ui, (_, InUI) => Close(InUI));
            return ui;
        }

        private void CompleteOpen(UIBase InUI)
        {
            InUI.NotifyOpened();
            RefreshVisibility();
        }

        //@brief InUI에 딸린 UI(나중에 연 것부터)를 닫은 뒤 InUI를 닫는다.
        private void CloseTree(UIBase InUI)
        {
            for (int i = _openedUIs.Count - 1; i >= 0; --i)
            {
                if (i < _openedUIs.Count && _openedUIs[i].Owner == InUI)
                {
                    CloseTree(_openedUIs[i].UI);
                }
            }

            var index = IndexOf(InUI);
            var openedUI = _openedUIs[index];
            _openedUIs.RemoveAt(index);
            openedUI.CloseSubscription?.Dispose();
            InUI.NotifyClosed();
            openedUI.ChildScope.Dispose();
            openedUI.ResourceScope.Dispose();
        }
    }
}