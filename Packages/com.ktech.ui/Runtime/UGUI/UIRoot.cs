using System;
using UnityEngine;
using UnityEngine.UI;

namespace KTech.UI.UGUI
{
    //@brief UI 층 캔버스(ECanvasLayer)를 만들어 가진다. 씬에 하나 두고 DI에 등록한다(RegisterComponent).
    [DisallowMultipleComponent]
    public sealed class UIRoot : MonoBehaviour
    {
        private Canvas[] _layers = null;
        private GraphicRaycaster _hudRaycaster = null;
        private Transform _staging = null;

        private bool _isBuilt = false;

        private static readonly int LAYER_ORDER_STEP = 100;

        private void Awake()
        {
            Build();
        }

        //@brief 층 캔버스. UI는 이 캔버스의 Transform 아래에 둔다.
        public Canvas GetCanvas(ECanvasLayer InLayer)
        {
            Build();
            return _layers[(int)InLayer];
        }

        //@brief HUD 층 캔버스와 레이캐스터를 켜고 끈다. 전체 화면 윈도우가 열리면 UIManager가 끈다.
        public void SetHudShown(bool InIsShown)
        {
            Build();
            _layers[(int)ECanvasLayer.Hud].enabled = InIsShown;
            _hudRaycaster.enabled = InIsShown;
        }

        //@brief 만든 직후 주입 전까지 둘 꺼진 자리.
        internal Transform GetStaging()
        {
            Build();
            return _staging;
        }

        private void Build()
        {
            if (_isBuilt == true)
                return;

            _isBuilt = true;
            var staging = new GameObject("Staging", typeof(RectTransform));
            staging.SetActive(false);
            staging.transform.SetParent(transform, false);
            _staging = staging.transform;

            var count = Enum.GetValues(typeof(ECanvasLayer)).Length;
            _layers = new Canvas[count];
            for (int i = 0; i < count; ++i)
            {
                var layer = (ECanvasLayer)i;
                var raycaster = CreateLayer(layer, out _layers[i]);
                if (layer == ECanvasLayer.Hud)
                {
                    _hudRaycaster = raycaster;
                }
            }
        }

        private GraphicRaycaster CreateLayer(ECanvasLayer InLayer, out Canvas OutCanvas)
        {
            var layerObject = new GameObject(InLayer.ToString(), typeof(RectTransform));
            layerObject.transform.SetParent(transform, false);
            OutCanvas = layerObject.AddComponent<Canvas>();
            OutCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            OutCanvas.sortingOrder = (int)InLayer * LAYER_ORDER_STEP;

            if (InLayer == ECanvasLayer.Toast)
                return null;

            return layerObject.AddComponent<GraphicRaycaster>();
        }
    }
}