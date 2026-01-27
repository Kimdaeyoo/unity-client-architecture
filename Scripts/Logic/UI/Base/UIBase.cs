public class UIBase : UIWidgetBase
{
    public virtual void Open()
    {
        this.gameObject.SetActive(true);
        Render();
    }

    public virtual void Close()
    {
        this.gameObject.SetActive(false);
    }
}