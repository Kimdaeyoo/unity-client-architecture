using System;
using System.Collections.Generic;

namespace KTech.DI
{
    //@brief 생성자 주입 DI 컨테이너. ContainerBuilder가 만들고, 등록 표를 보고 인스턴스를 해석한다. 등록 API는 없다.
    public sealed class Container : IDisposable
    {
        private readonly Container _parent = null;
        private readonly Registry _registry = null;
        private readonly Dictionary<Registration, object> _sharedInstances = new Dictionary<Registration, object>();
        private readonly List<Registration> _resolving = new List<Registration>();
        private readonly List<IDisposable> _disposables = new List<IDisposable>();
        private bool _isDisposed = false;

        internal Container(Container InParent, Registry InRegistry)
        {
            _parent = InParent;
            _registry = InRegistry;
        }

        public T Resolve<T>() where T : class
        {
            return (T)Resolve(typeof(T));
        }

        //@brief 대상 타입을 해석한다. 등록을 자기 → 부모 순으로 찾고, 없으면 컬렉션(IReadOnlyList<T>, IEnumerable<T>)인지 본다.
        public object Resolve(Type InType)
        {
            if (TryFindRegistration(InType, out var registration) == true)
                return Resolve(registration);

            if (TryGetCollectionElementType(InType, out var elementType) == true)
                return ResolveCollection(InType, elementType);

            throw new InvalidOperationException($"{LOG_PREFIX} 등록되지 않은 타입 '{InType.FullName}'은(는) 만들 수 없다. 이 스코프나 부모에 등록할 것.{CreateRequestPathText()}");
        }

        //@brief 이미 있는 인스턴스(주로 Unity가 만든 MonoBehaviour)의 [Inject] 필드, 프로퍼티를 이 컨테이너 기준으로 채운다.
        public void Inject(object InInstance)
        {
            ReflectionInjector.GetOrCreate(InInstance.GetType()).Inject(InInstance, this);
        }

        //@brief 이 컨테이너가 만든 IDisposable을 생성 역순으로 해제하고 캐시를 비운다. 여러 번 불러도 한 번만 해제한다.
        public void Dispose()
        {
            if (_isDisposed == true)
                return;

            _isDisposed = true;
            for (int i = _disposables.Count - 1; i >= 0; --i)
            {
                _disposables[i].Dispose();
            }

            _disposables.Clear();
            _sharedInstances.Clear();
        }

        //@brief 등록 하나를 수명 규칙대로 해석한다.
        internal object Resolve(Registration InRegistration)
        {
            switch (InRegistration.Lifetime)
            {
                case ELifetime.Singleton:
                    if (_parent == null || _registry.IsOwned(InRegistration) == true)
                        return CreateSharedInstance(InRegistration);

                    return _parent.Resolve(InRegistration);
                case ELifetime.Scoped:
                    return CreateSharedInstance(InRegistration);
                default:
                    return SpawnInstance(InRegistration);
            }
        }

        //@brief 자기 → 부모 순으로 등록을 찾는다. 자식 등록이 부모 등록보다 우선한다.
        private bool TryFindRegistration(Type InType, out Registration OutRegistration)
        {
            for (var container = this; container != null; container = container._parent)
            {
                if (container._registry.TryGet(InType, out var registration) == true)
                {
                    OutRegistration = registration;
                    return true;
                }
            }

            OutRegistration = null;
            return false;
        }

        //@brief 그 원소 계약의 등록이 있는 가장 가까운 컨테이너의 등록 전부를 등록 순서대로 해석해 배열로 돌려준다.
        private object ResolveCollection(Type InCollectionType, Type InElementType)
        {
            for (var container = this; container != null; container = container._parent)
            {
                if (container._registry.TryGetCollection(InElementType, out var registrations) == false)
                    continue;

                var array = Array.CreateInstance(InElementType, registrations.Count);
                for (int i = 0, count = registrations.Count; i < count; ++i)
                {
                    array.SetValue(Resolve(registrations[i]), i);
                }

                return array;
            }

            throw new InvalidOperationException($"{LOG_PREFIX} '{InCollectionType}'을(를) 해석할 수 없다. '{InElementType.FullName}'(으)로 등록된 것이 없다.{CreateRequestPathText()}");
        }

        //@brief 이 컨테이너에 하나인 인스턴스를 돌려준다. 처음 만들 때 IDisposable이면 해제 대상으로 기록한다.
        private object CreateSharedInstance(Registration InRegistration)
        {
            if (_sharedInstances.TryGetValue(InRegistration, out var shared) == true)
                return shared;

            var created = SpawnInstance(InRegistration);
            _sharedInstances[InRegistration] = created;

            if (created is IDisposable disposable && InRegistration.IsExistingInstance == false)
                _disposables.Add(disposable);

            return created;
        }

        //@brief 등록으로 인스턴스를 얻는다. 생성자 인자는 이 컨테이너 기준으로 해석한다.
        private object SpawnInstance(Registration InRegistration)
        {
            _resolving.Add(InRegistration);
            try
            {
                return InRegistration.SpawnInstance(this);
            }
            finally
            {
                _resolving.RemoveAt(_resolving.Count - 1);
            }
        }
    }
}