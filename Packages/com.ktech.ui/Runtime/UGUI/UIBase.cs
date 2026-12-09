using System;
using KTech.DI;
using KTech.Resource;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace KTech.UI.UGUI
{
    //@brief 열고 닫을 수 있는 UI(윈도우, 팝업)의 기반. 열기, 닫기, 보이기, 감추기는 매니저가 하고, 이 클래스는 상태와 재정의 함수를 가진다.
    public abstract class UIBase : UIWidgetBase
    {
        [SerializeField] private Button[] CloseButtons = Array.Empty<Button>();
        [SerializeField] private EBackAction BackAction = EBackAction.Close;

        [Inject] private IResourceScope _resourceScope = null;

        private bool _isOpen = false;
        private bool _isShown = false;
        private bool _isCloseLocked = false;

        public bool IsOpen => _isOpen;
        public bool IsShown => _isShown;
        public bool IsCloseLocked => _isCloseLocked;

        private readonly Subject<Unit> _closeRequested = new Subject<Unit>();
        //@brief 닫기 버튼, 뒤로 가기, Close로 닫기를 요청했다. 닫기 잠금 중에는 내지 않는다.
        public Observable<Unit> OnCloseRequested => _closeRequested;

        //@brief 닫기를 요청한다. 닫기 잠금 중이거나 열려 있지 않으면 무시한다.
        public void Close()
        {
            if (_isOpen == false || _isCloseLocked == true)
                return;

            _closeRequested.OnNext(Unit.Default);
        }

        //@brief true인 동안 닫기 버튼, 뒤로 가기, Close를 모두 무시한다. 서버 요청처럼 도중에 닫히면 안 될 때 쓴다.
        public void SetCloseLocked(bool InIsLocked)
        {
            _isCloseLocked = InIsLocked;
        }

        //@brief 뒤로 가기를 받는다. 이 UI가 뒤로 가기를 먹었으면 true(아래 UI로 넘기지 않음).
        public virtual bool TryHandleBack()
        {
            if (BackAction == EBackAction.Close)
            {
                Close();
            }

            return true;
        }

        protected virtual void OnOpened()
        {
        }

        protected virtual void OnClosed()
        {
        }

        private protected override void BindBaseEvent()
        {
            base.BindBaseEvent();
            for (int i = 0, length = CloseButtons.Length; i < length; ++i)
            {
                BindEvent(CloseButtons[i], Close);
            }
        }

        private protected override void TerminateBase()
        {
            _closeRequested.Dispose();
            base.TerminateBase();
        }

        //@brief 보이기를 실제로 바꾼다. 윈도우는 캔버스를, 팝업은 GameObject를 끈다.
        private protected abstract void ApplyShown(bool InIsShown);

        //@brief 매니저가 연 직후 부른다.
        internal void NotifyOpened()
        {
            _isOpen = true;
            _isShown = true;
            ApplyShown(true);
            OnOpened();
        }

        //@brief 매니저가 해제하기 직전에 부른다.
        internal void NotifyClosed()
        {
            _isOpen = false;
            _isCloseLocked = false;
            OnClosed();
        }

        internal void Show()
        {
            _isShown = true;
            ApplyShown(true);
        }

        internal void Hide()
        {
            _isShown = false;
            ApplyShown(false);
        }
    }
}