using System;

public interface IPopup
{
    public IPopup SetConfirm(Action InAction);
    public IPopup SetCancel(Action InAction);
}

public class UIPopupBase : UIBase, IPopup
{
    [Inject("Button_Close")] protected UIButton Button_Close = null;
    [Inject("Button_Cancel")] protected UIButton Button_Cancel = null;
    [Inject("Button_Confirm")] protected UIButton Button_Confirm = null;
    [Inject("Bg_Background")] protected UIButton Bg_Background = null;

    protected Action _callbackConfirm = null;
    protected Action _callbackCancel = null;

    protected override void SubscribeObservable()
    {
        base.SubscribeObservable();

        SubscribeComponent(Button_Close, OnClick_Cancel);
        SubscribeComponent(Button_Cancel, OnClick_Cancel);
        SubscribeComponent(Button_Confirm, OnClicked_Confirm);
        SubscribeComponent(Bg_Background, OnClick_Cancel);
    }

    public IPopup SetConfirm(Action InAction)
    {
        _callbackConfirm = InAction;
        return this;
    }

    public IPopup SetCancel(Action InAction)
    {
        _callbackCancel = InAction;
        return this;
    }

    protected virtual void OnClicked_Confirm()
    {
        Close();

        _callbackConfirm?.Invoke();
    }

    protected virtual void OnClick_Cancel()
    {
        Close();

        _callbackCancel?.Invoke();
    }
}