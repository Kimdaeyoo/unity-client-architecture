using UnityEngine.UI;

public interface ICommonPopup
{
    public UICommonPopup SetContent(string InContent);
}

public class UICommonPopup : UIPopupBase, ICommonPopup
{
    [Inject("Text_Title")] private Text Text_Title = null;
    [Inject("Text_Description")] private Text Text_Description = null;
    [Inject("Text_Cancel")] private Text Text_Cancel = null;
    [Inject("Text_Confirm")] private Text Text_Confirm = null;

    public virtual UICommonPopup SetContent(string InKey)
    {
        var data = RepositoryContext.MESSAGE.Get(InKey);
        if (data == null)
            return this;

        SetText(Text_Title, data.TITLE);
        SetText(Text_Description, data.DESCRIPTION);
        SetText(Text_Cancel, data.CANCELTEXT);
        SetText(Text_Confirm, data.CONFIRMTEXT);

        SetActive(Button_Cancel, data.BUTTONTYPE == eMESSAGE_POPUP_TYPE.OneButton ? false : true);
        SetActive(Button_Confirm, true);

        return this;
    }
}