using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public partial class UIWidgetBase
{
    protected static void SetText(Text InComponent, string InValue)
    {
        try
        {
            InComponent.text = InValue;
        }
        catch (Exception e)
        {
            Debugger.LogWarning($"SetText : {e}");
        }
    }

    protected static void SetText(Text InComponent, string InText, params object[] InArgs)
    {
        try
        {
            InComponent.text = string.Format(InText, InArgs);
        }
        catch (Exception e)
        {
            Debugger.LogWarning($"SetText : {e}");
        }
    }

    protected static void SetActive(Component InComponent, bool InIsValue)
    {
        try
        {
            InComponent.gameObject.SetActive(InIsValue);
        }
        catch (Exception e)
        {
            Debugger.LogWarning($"SetActive : {e}");
        }
    }

    protected void SubscribeComponent(UIButton InButton, Action InAction)
    {
        InButton?.OnClickAsObservable()
                    .TakeUntilDisable(this)
                    .Subscribe(_ =>
                    {
                        InAction?.Invoke();
                    }).AddTo(this);
    }

    protected void SubscribeDelayComponent(UIButton InButton, Action InAction, double InTime = 100f)
    {
        InButton?.OnClickAsObservable()
             .Delay(TimeSpan.FromMilliseconds(InTime))
             .Subscribe(_ =>
             {
                 InAction?.Invoke();
             }).AddTo(this);
    }
}