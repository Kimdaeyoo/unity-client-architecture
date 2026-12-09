using System;
using KTech.DI;
using KTech.Resource;

namespace KTech.UI.UGUI
{
    public sealed partial class UIManager
    {
        //@brief 열린 UI 하나와 그 UI가 소유한 것(DI 자식 스코프, 리소스 스코프, 닫기 요청 구독).
        private sealed class OpenedUI
        {
            public UIBase UI { get; }
            //@brief 열 때 맨 위에 있던 UI. 주인이 닫히면 함께 닫힌다. 없으면 null.
            public UIBase Owner { get; }
            public Scope ChildScope { get; }
            public IResourceScope ResourceScope { get; }
            public IDisposable CloseSubscription { get; set; }

            public OpenedUI(UIBase InUI, UIBase InOwner, Scope InChildScope, IResourceScope InResourceScope)
            {
                UI = InUI;
                Owner = InOwner;
                ChildScope = InChildScope;
                ResourceScope = InResourceScope;
            }
        }
    }
}