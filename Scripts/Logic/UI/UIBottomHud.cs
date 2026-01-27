public class UIBottomHud : UIBase
{
    [Inject("Button_Attack")] private UIButton Button_Attack = null;
    [Inject("Button_Dash")] private UIButton Button_Dash = null;
    [Inject("Button_Common")] private UIButton Button_Common = null;

    protected override void SubscribeObservable()
    {
        base.SubscribeObservable();

        SubscribeDelayComponent(Button_Attack, LogicContext.ENTITY.Player.OnCheckAttack, 80f);
        SubscribeDelayComponent(Button_Dash, LogicContext.ENTITY.Player.OnDash);
        SubscribeComponent(Button_Common, () => 
        {
            LogicContext.UI.OpenCommonBoxAsync("Test", () => 
                                                            { 
                                                                Debugger.Log("Confirm Test"); 
                                                            }).Forget(); 
        });
    }
}