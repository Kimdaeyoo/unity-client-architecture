using KTech.DI;
using KTech.Resource;

namespace KTech.UI.UGUI
{
    //@brief UI 하나의 DI 자식 스코프 등록. 그 UI의 리소스 스코프를 IResourceScope로 등록해 UI 안 [Inject]가 받게 한다.
    internal sealed class UIScopeInstaller : IInstaller
    {
        private readonly IResourceScope _resourceScope = null;

        public UIScopeInstaller(IResourceScope InResourceScope)
        {
            _resourceScope = InResourceScope;
        }

        public void Install(ContainerBuilder InBuilder)
        {
            InBuilder.RegisterInstance(_resourceScope);
        }
    }
}