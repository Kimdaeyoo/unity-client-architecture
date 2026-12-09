namespace KTech.DI
{
    //@brief 스코프에 무엇을 등록할지 적는다. 스코프는 Install만 부르고, 무엇을 등록하는가는 구현이 감춘다.
    public interface IInstaller
    {
        //@brief 빌더에 등록한다. 여기서는 선언만 하고, 인스턴스는 컨테이너가 만들어진 뒤 해석할 때 생긴다.
        public void Install(ContainerBuilder InBuilder);
    }
}