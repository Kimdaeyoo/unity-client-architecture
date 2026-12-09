using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KTech.Resource
{
    //@brief IResourceScope 구현. 주소마다 AssetEntry 하나를 두고, 인스턴스, 풀, 스프라이트가 그 참조를 함께 쓴다.
    internal sealed partial class ResourceScope : IResourceScope
    {
        private readonly IAssetSource _source = null;
        private readonly Dictionary<string, AssetEntry> _entries = new Dictionary<string, AssetEntry>();
        private readonly Dictionary<GameObject, AssetEntry> _instanceEntries = new Dictionary<GameObject, AssetEntry>();
        private bool _isDisposed = false;

        public ResourceScope(IAssetSource InSource)
        {
            _source = InSource;
        }

        public bool TryLoadAsset<TAsset>(string InAddress, out TAsset OutAsset) where TAsset : Object
        {
            OutAsset = null;
            if (TryAcquire<TAsset>(InAddress, out var entry, out var asset) == false)
                return false;

            entry.AddLoad();
            OutAsset = asset;
            return true;
        }

        public void Release(string InAddress)
        {
            if (_entries.TryGetValue(InAddress, out var entry) == false)
                return;

            entry.RemoveLoad();
            RemoveReference(entry);
        }

        public bool TryInstantiate(string InAddress, Transform InParent, out GameObject OutInstance)
        {
            OutInstance = null;
            if (TryAcquire<GameObject>(InAddress, out var entry, out var prefab) == false)
                return false;

            var instance = Object.Instantiate(prefab, InParent);
            entry.AddReference();
            _instanceEntries.Add(instance, entry);

            OutInstance = instance;
            return true;
        }

        public void ReleaseInstance(GameObject InInstance)
        {
            if (_instanceEntries.Remove(InInstance, out var entry) == false)
            {
                return;
            }

            //@warning 인스턴스를 먼저 파괴하고 참조를 내린다. 에셋이 먼저 내려가면 살아 있는 인스턴스의 머티리얼, 메시 참조가 끊긴다.
            UnityObjectUtility.Destroy(InInstance);
            RemoveReference(entry);
        }

        //@note 순서: 풀 → 스프라이트 → 인스턴스 → 에셋. 오브젝트를 전부 파괴한 뒤 에셋 핸들을 놓는다.
        public void Dispose()
        {
            _isDisposed = true;
            DisposePools();
            DestroySprites();
            DestroyInstances();
            ReleaseEntries();
        }

        //@brief 주소의 에셋을 찾거나 동기로 로드하고 타입을 확인한다. 참조는 걸지 않는다(호출부가 용도에 맞게 건다).
        private bool TryAcquire<TAsset>(string InAddress, out AssetEntry OutEntry, out TAsset OutAsset) where TAsset : Object
        {
            OutEntry = null;
            OutAsset = null;
            if (_entries.TryGetValue(InAddress, out var entry) == false)
            {
                entry = new AssetEntry(InAddress, _source.Load<TAsset>(InAddress));
                _entries.Add(InAddress, entry);
            }

            if (entry.Handle.IsDone == false)
                entry.Handle.WaitForCompletion();

            if (entry.Handle.IsSucceeded == false)
            {
                return false;
            }

            if (entry.Handle.Asset is TAsset asset == false)
            {
                return false;
            }

            OutEntry = entry;
            OutAsset = asset;
            return true;
        }

        //@brief 참조 하나를 내리고, 0이면 핸들을 놓는다. 공급자 Release는 주소마다 정확히 한 번이다.
        private void RemoveReference(AssetEntry InEntry)
        {
            if (InEntry.RemoveReference() > 0)
                return;

            _entries.Remove(InEntry.Address);
            InEntry.Handle.Release();
        }

        private void DestroyInstances()
        {
            foreach (var instance in _instanceEntries.Keys)
            {
                UnityObjectUtility.Destroy(instance);
            }

            _instanceEntries.Clear();
        }

        private void ReleaseEntries()
        {
            foreach (var entry in _entries.Values)
            {
                entry.Handle.Release();
            }

            _entries.Clear();
        }
    }
}