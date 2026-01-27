using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public partial class UIContainer : IContainerBase
{
    private Dictionary<string, IResourceLocation> _bundlePathList = new();
    private Dictionary<string, UIBase> _openList = new();

    public void OnAwake()
    {
        var rootCanvas = GameObject.Find("@Canvas").transform;
        if (rootCanvas == null)
            return;

        for (int i = 0, Lengh = rootCanvas.childCount; i < Lengh; ++i)
        {
            var child = rootCanvas.GetChild(i);
            var canvas = child.GetComponent<Canvas>();

            switch (child.name)
            {
                case "UIHudCanvas":
                    HudCanvas = canvas;
                    break;
                case "PanelCanvas":
                    PanelCanvas = canvas;
                    break;
                case "PopupCanvas":
                    PopupCanvas = canvas;
                    break;
                case "SystemCanvas":
                    SystemCanvas = canvas;
                    break;
                case "EffectCanvas":
                    EffectCanvas = canvas;
                    break;
            }

            var canvasScaler = child.GetComponent<CanvasScaler>();
            if (canvasScaler != null)
            {
                canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                canvasScaler.referenceResolution = new Vector2(1080, 1920);
            }
        }

        _bundlePathList.LoadResourceLocations("UI", typeof(GameObject));
    }

    public void OnStart()
    {
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    public void OnClear()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void OnActiveSceneChanged(Scene InPreviousActiveScene, Scene InNewActiveScene)
    {
        LogicContext.UI.AllCloseUI();
    }

    public void CloseUI(string InName)
    {
        if (_openList.TryGetValue(InName, out var outUIBase) == false)
            return;

        Object.Destroy(outUIBase.gameObject);
        _openList.Remove(InName);
    }

    public void AllCloseUI()
    {
        foreach (var ui in _openList.Values)
        {
            ui.Close();
        }
    }

    public bool TryGetUI<T>(string InName, out T outUI) where T : UIBase
    {
        if (_openList.TryGetValue(InName, out var ui) == true)
        {
            outUI = ui as T;
            return true;
        }

        outUI = null;
        return false;
    }

    public async UniTask<T> OpenUIAsync<T>(string InName) where T : UIBase
    {
        var ui = await OpenUIAsync(InName, HudTransform);
        return ui.GetComponent<T>();
    }

    public async UniTaskVoid OpenPanelUIAsync(string InName)
    {
        await OpenUIAsync(InName, PanelTransform);
    }

    public async UniTask<T> OpenPanelUIAsync<T>(string InName) where T : UIBase
    {
        var panel = await OpenUIAsync(InName, PanelTransform);
        return panel as T;
    }

    public async UniTaskVoid OpenPopupUIAsync(string InName)
    {
        await OpenUIAsync(InName, PopupTransform);
    }

    public async UniTask<T> OpenPopupUIAsync<T>(string InName) where T : UIBase
    {
        var popup = await OpenUIAsync(InName, PopupTransform);
        return popup as T;
    }

    private async UniTask<UIBase> OpenUIAsync(string InName, Transform InParent)
    {
        if (_bundlePathList.TryGetValue(InName, out var location) == false)
            return null;

        if (_openList.TryGetValue(InName, out var ui) == false)
        {
            var go = await SystemContext.ADDRESSABLE.InstantiateAsync(location, InParent);
            go.name = InName;

            ui = go.GetComponent<UIBase>();

            if (_openList.ContainsKey(InName))
                return ui;

            if (InParent.Equals(HudCanvas) == false)
                _openList.Add(InName, ui);
        }

        ui.Open();

        return ui;
    }

    public async UniTask<UICommonPopup> OpenCommonBoxAsync(string InKey)
    {
        var ui = await OpenPopupUIAsync<UICommonPopup>("UI_Common_Popup");
        if (ui == null)
            return null;

        ui.SetContent(InKey);
        return ui;
    }

    public async UniTaskVoid OpenCommonBoxAsync(string InKey, Action InConfirmCallback, Action InCancelCallback = null)
    {
        var ui = await OpenPopupUIAsync<UICommonPopup>("UI_Common_Popup");
        if (ui == null)
            return;

        ui.SetContent(InKey)
          .SetConfirm(InConfirmCallback)
          .SetCancel(InCancelCallback);
    }
}