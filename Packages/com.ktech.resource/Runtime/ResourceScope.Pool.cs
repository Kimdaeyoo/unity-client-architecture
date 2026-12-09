using System.Collections.Generic;
using UnityEngine;

namespace KTech.Resource
{
    //@brief 주소별 프리팹 풀. 풀 하나가 프리팹 에셋 참조를 하나 걸고, 인스턴스는 Object.Instantiate로 복제한다.
    internal sealed partial class ResourceScope
    {
        private readonly Dictionary<string, PrefabPool> _pools = new Dictionary<string, PrefabPool>();
        private readonly Dictionary<GameObject, PrefabPool> _poolByRentedInstance = new Dictionary<GameObject, PrefabPool>();
        private Transform _poolRoot = null;

        public bool TryRentFromPool(string InAddress, Transform InParent, out GameObject OutInstance)
        {
            OutInstance = null;
            if (TryGetOrCreatePool(InAddress, out var pool) == false)
                return false;

            if (pool.TryRent(InParent, out var instance) == false)
                return false;

            _poolByRentedInstance[instance] = pool;
            OutInstance = instance;
            return true;
        }

        public void ReturnToPool(GameObject InInstance)
        {
            if (_poolByRentedInstance.Remove(InInstance, out var pool) == false)
                return;

            pool.Return(InInstance);
        }

        //@brief 주소의 풀을 찾는다. 없으면 프리팹을 먼저 로드한 뒤 풀을 만든다. 로드에 실패하면 빈 풀을 남기지 않는다.
        private bool TryGetOrCreatePool(string InAddress, out PrefabPool OutPool)
        {
            OutPool = null;
            if (_pools.TryGetValue(InAddress, out var pool) == true)
            {
                OutPool = pool;
                return true;
            }

            if (TryAcquire<GameObject>(InAddress, out var entry, out var prefab) == false)
                return false;

            entry.AddReference();
            OutPool = AddPool(InAddress, entry, prefab);
            return true;
        }

        private PrefabPool AddPool(string InAddress, AssetEntry InEntry, GameObject InPrefab)
        {
            var pool = new PrefabPool(InEntry, InPrefab, GetOrCreatePoolRoot());
            _pools.Add(InAddress, pool);
            return pool;
        }

        //@brief 풀마다 인스턴스를 전부 파괴하고(빌려 간 것 포함) 프리팹 참조를 내린 뒤, 대기 부모를 파괴한다.
        private void DisposePools()
        {
            foreach (var pool in _pools.Values)
            {
                pool.DestroyAll();
                RemoveReference(pool.Entry);
            }

            _pools.Clear();
            _poolByRentedInstance.Clear();
            if (_poolRoot != null)
            {
                UnityObjectUtility.Destroy(_poolRoot.gameObject);
            }

            _poolRoot = null;
        }
    }
}