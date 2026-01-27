using UnityEngine;

public partial class UIWidgetBase : MonoBehaviour
{
    protected virtual void Awake()
    {
        InstallBindings();
    }

    protected virtual void OnEnable()
    {
        SubscribeObservable();
    }

    public void InstallBindings()
    {
        BindContainer.InstallBindings(this);
    }

    protected virtual void SubscribeObservable() { }
    public virtual void Render() { }
}