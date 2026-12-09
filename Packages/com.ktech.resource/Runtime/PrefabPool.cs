using System.Collections.Generic;
using KTech.Core.Pooling;
using UnityEngine;

namespace KTech.Resource
{
    //@brief 주소 하나의 풀. 만든 인스턴스를 전부 알고, 빌려주기, 돌려받기, 미리 만들기, 파괴를 한다. 프리팹 참조는 ResourceScope가 걸고 내린다.
    internal sealed partial class PrefabPool
    {
        private readonly GameObject _prefab = null;
        private readonly Transform _root = null;
        private readonly Dictionary<GameObject, PooledInstance> _instances = new Dictionary<GameObject, PooledInstance>();
        private readonly Queue<PooledInstance> _inactive = new Queue<PooledInstance>();

        public AssetEntry Entry { get; }
        public bool IsEmpty => _instances.Count == 0;

        public PrefabPool(AssetEntry InEntry, GameObject InPrefab, Transform InRoot)
        {
            Entry = InEntry;
            _prefab = InPrefab;
            _root = InRoot;
        }

        public bool TryRent(Transform InParent, out GameObject OutInstance)
        {
            OutInstance = null;
            if (TryRentInstance(InParent, out var pooled) == false)
                return false;

            OutInstance = pooled.Instance;
            return true;
        }

        //@brief 빌려 간 인스턴스를 돌려받는다. 이 풀 것이 아니거나 빌려 간 상태가 아니면 무시한다.
        public void Return(GameObject InInstance)
        {
            if (_instances.TryGetValue(InInstance, out var pooled) == false || pooled.IsRented == false)
                return;

            pooled.SetRented(false);
            pooled.PooledObject?.Release();
            Deactivate(pooled);
        }

        //@brief 빌려 간 것까지 인스턴스를 전부 파괴한다. 참조만 끊으면 씬에 인스턴스가 남는다.
        public void DestroyAll()
        {
            foreach (var instance in _instances.Keys)
            {
                DestroyDetached(instance);
            }

            _instances.Clear();
            _inactive.Clear();
        }

        private bool TryRentInstance(Transform InParent, out PooledInstance OutPooled)
        {
            OutPooled = null;
            if (TryTakeInactive(out var pooled) == false)
            {
                if (TryCreateInstance(out pooled) == false)
                    return false;
            }

            pooled.Instance.transform.SetParent(InParent, false);
            pooled.SetRented(true);
            pooled.Instance.SetActive(true);
            pooled.PooledObject?.Restore();
            OutPooled = pooled;
            return true;
        }

        private bool TryCreateInstance(out PooledInstance OutPooled)
        {
            OutPooled = null;
            var instance = Object.Instantiate(_prefab, _root);
            var pooled = new PooledInstance(instance, FindPooledObject(instance));
            _instances.Add(instance, pooled);
            OutPooled = pooled;
            return true;
        }

        private void Deactivate(PooledInstance InPooled)
        {
            var instanceTransform = InPooled.Instance.transform;
            instanceTransform.SetParent(_root, false);
            InPooled.Instance.SetActive(false);
            _inactive.Enqueue(InPooled);
        }
    }
}