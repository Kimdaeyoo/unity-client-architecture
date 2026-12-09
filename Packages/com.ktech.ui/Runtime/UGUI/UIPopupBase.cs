using UnityEngine;
using UnityEngine.UI;

namespace KTech.UI.UGUI
{
    //@brief 윈도우나 게임 화면 위에 뜨는 팝업. 캔버스 없이 팝업 층 캔버스 아래에 놓인다.
    public abstract class UIPopupBase : UIBase
    {
        [SerializeField] private Button Button_Background = null;
        [SerializeField] private bool IsClosedByBackgroundClick = false;

        private protected override void BindBaseEvent()
        {
            base.BindBaseEvent();
            if (IsClosedByBackgroundClick == true && Button_Background != null)
            {
                BindEvent(Button_Background, Close);
            }
        }

        private protected override void ApplyShown(bool InIsShown)
        {
            SetActive(gameObject, InIsShown);
        }
    }
}