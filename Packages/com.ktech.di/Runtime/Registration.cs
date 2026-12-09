using System;
using System.Collections.Generic;

namespace KTech.DI
{
    //@brief 등록 하나. 구현 타입 + 수명 + 계약 목록 + 만드는 방법(주입기 또는 이미 있는 인스턴스).
    internal sealed class Registration
    {
        private readonly IInjector _injector = null;
        private readonly object _instance = null;

        public Type ImplementationType { get; }
        public ELifetime Lifetime { get; }
        //@brief 이 등록을 찾을 때 쓰는 타입들. As로 지정하지 않았으면 구현 타입 하나다.
        public IReadOnlyList<Type> ContractTypes { get; }
        //@brief 밖에서 받은 인스턴스인가. 그렇다면 컨테이너가 해제하지 않는다.
        public bool IsExistingInstance { get; }

        //@brief 생성자 주입으로 만드는 등록.
        public Registration(Type InImplementationType, ELifetime InLifetime, IReadOnlyList<Type> InContractTypes, IInjector InInjector)
        {
            _injector = InInjector;
            ImplementationType = InImplementationType;
            Lifetime = InLifetime;
            ContractTypes = InContractTypes;
            IsExistingInstance = false;
        }

        //@brief 밖에서 받은 인스턴스의 등록. 수명은 Singleton이다.
        public Registration(Type InImplementationType, IReadOnlyList<Type> InContractTypes, object InInstance)
        {
            _instance = InInstance;
            ImplementationType = InImplementationType;
            Lifetime = ELifetime.Singleton;
            ContractTypes = InContractTypes;
            IsExistingInstance = true;
        }

        //@brief 인스턴스를 얻는다. 생성자 인자는 InResolver 기준으로 해석한다.
        public object SpawnInstance(Container InResolver)
        {
            return IsExistingInstance == true ? _instance : _injector.CreateInstance(InResolver);
        }
    }
}