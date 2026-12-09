namespace KTech.DI
{
    //@brief 등록 하나의 인스턴스를 어느 컨테이너에 두는가.
    public enum ELifetime
    {
        //@brief 요청할 때마다 새로 만든다. 컨테이너가 해제를 추적하지 않는다. 해제는 받은 쪽이 한다.
        Transient = 0,
        //@brief 선언한 컨테이너에 하나. 자식이 요청해도 선언한 컨테이너가 만들고, 그 컨테이너를 해제할 때 함께 해제한다.
        Singleton,
        //@brief 요청한 컨테이너마다 하나. 부모에 선언돼 있어도 요청한 자식마다 따로 만들고, 그 자식을 해제할 때 함께 해제한다.
        Scoped
    }
}