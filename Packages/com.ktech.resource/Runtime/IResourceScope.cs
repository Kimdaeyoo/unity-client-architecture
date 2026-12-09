using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KTech.Resource
{
    public interface IResourceScope : IDisposable
    {
        public TAsset LoadAsset<TAsset>(string InAddress) where TAsset : Object;

        public bool TryLoadAsset<TAsset>(string InAddress, out TAsset OutAsset) where TAsset : Object;

        public void Release(string InAddress);

        public GameObject Instantiate(string InAddress, Transform InParent = null);

        public bool TryInstantiate(string InAddress, Transform InParent, out GameObject OutInstance);

        public void ReleaseInstance(GameObject InInstance);

        public bool TryGetSprite(string InAtlasAddress, string InSpriteName, out Sprite OutSprite);

        public void ReleaseSprites(string InAtlasAddress);

        public bool TryRentFromPool(string InAddress, Transform InParent, out GameObject OutInstance);

        public bool TryRentFromPool<TComponent>(string InAddress, Transform InParent, out GameObject OutInstance, out TComponent OutComponent) where TComponent : Component;

        public void ReturnToPool(GameObject InInstance);

        public void PrewarmPool(string InAddress, int InCount);

        public void ClearPool(string InAddress);

        public UniTask<TAsset> LoadAssetAsync<TAsset>(string InAddress, CancellationToken InToken = default) where TAsset : Object;

        public UniTask<GameObject> InstantiateAsync(string InAddress, Transform InParent = null, CancellationToken InToken = default);

        public UniTask PrewarmPoolAsync(string InAddress, int InCount, CancellationToken InToken = default);

        public UniTask PreloadAsync(string InLabel, CancellationToken InToken = default);

        public void ReleasePreload(string InLabel);
    }
}