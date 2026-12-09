using UnityEngine;
using UnityEngine.UI;

namespace KTech.UI.UGUI
{
    //@brief 화면을 덮는 윈도우. 루트에 Canvas와 GraphicRaycaster를 둔다.
    [RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
    public abstract class UIWindowBase : UIBase
    {
        private Canvas _canvas = null;
        private GraphicRaycaster _raycaster = null;

        private protected override void InitializeBase()
        {
            base.InitializeBase();
            _canvas = GetComponent<Canvas>();
            _raycaster = GetComponent<GraphicRaycaster>();
        }

        private protected override void ApplyShown(bool InIsShown)
        {
            SetEnabled(_canvas, InIsShown);
            SetEnabled(_raycaster, InIsShown);
        }
    }
}