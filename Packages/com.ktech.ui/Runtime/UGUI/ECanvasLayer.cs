namespace KTech.UI.UGUI
{
    //@brief UIRoot의 층 캔버스(캔버스 단위의 층). 유니티 GameObject Layer, Sorting Layer와는 무관하다. 값 순서가 그리는 순서다(뒤에 오는 층이 위에 그려진다).
    public enum ECanvasLayer
    {
        //@brief 게임 화면 위 상시 UI. 윈도우가 열려 있으면 캔버스를 끈다.
        Hud = 0,
        //@brief 화면을 덮는 윈도우.
        Window = 1,
        //@brief 덮지 않는 팝업.
        Popup = 2,
        //@brief 대기 오버레이. 메시지박스보다 아래다. 대기 중에 뜬 시스템 메시지박스를 누를 수 있게 하기 위해서다.
        Wait = 3,
        MessageBox = 4,
        //@brief 떠다니는 표시(호버 위젯, 드래그 고스트). 호버 입력 차단막이 동작하도록 레이캐스터를 둔다.
        Floating = 5,
        //@brief 토스트. 입력을 받지 않는다(레이캐스터 없음).
        Toast = 6,
    }
}