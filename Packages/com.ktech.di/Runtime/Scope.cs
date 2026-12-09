using System;
using System.Collections.Generic;
using UnityEngine;

namespace KTech.DI
{
    //@brief 수명 경계마다 하나씩 두는 DI 스코프. 컨테이너 소유, 부모 연결, 해석, 주입을 감춘다.
    public sealed class Scope : IDisposable
    {
        private Container _container = null;

        private Scope()
        {
        }

        //@brief 루트 스코프를 연다.
        public static Scope CreateRoot(IInstaller InInstaller)
        {
            return Create(null, InInstaller);
        }

        //@brief 이 스코프를 부모로 하는 자식 스코프를 연다. InInstaller가 자식 전용 등록을 한다.
        public Scope CreateChild(IInstaller InInstaller)
        {
            return Create(_container, InInstaller);
        }

        //@brief 이 스코프(와 부모)에서 타입을 해석한다.
        public T Resolve<T>() where T : class
        {
            return _container.Resolve<T>();
        }

        public object Resolve(Type InType)
        {
            return _container.Resolve(InType);
        }

        //@brief 이미 있는 인스턴스(씬 MonoBehaviour 등)의 [Inject] 멤버를 이 스코프 기준으로 채운다.
        public void Inject(object InInstance)
        {
            _container.Inject(InInstance);
        }

        //@brief 이 GameObject와 자손 전체의 MonoBehaviour에 [Inject] 멤버를 채운다. 런타임에 만든 프리팹용이다.
        public void InjectGameObject(GameObject InRoot)
        {
            var behaviours = InRoot.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0, length = behaviours.Length; i < length; ++i)
            {
                _container.Inject(behaviours[i]);
            }
        }

        //@brief 스코프를 닫는다. 컨테이너가 만든 IDisposable을 생성 역순으로 해제한다(밖에서 받은 인스턴스는 제외). 그 뒤 해석하면 ObjectDisposedException이다.
        public void Dispose()
        {
            _container.Dispose();
        }

        private static Scope Create(Container InParent, IInstaller InInstaller)
        {
            var scope = new Scope();
            var builder = new ContainerBuilder();
            //@note 자기 등록: 자식을 열 쪽이 Scope를 주입받을 수 있게 한다.
            builder.RegisterInstance(scope);
            InInstaller?.Install(builder);

            //@note 컨테이너를 필드에 넣은 뒤에 콜백을 부른다. 엔트리포인트가 이 스코프를 받아 써야 하기 때문이다.
            scope._container = builder.CreateContainerWithoutCallbacks(InParent);
            builder.InvokeContainerCreatedCallbacks(scope._container);
            return scope;
        }
    }
}