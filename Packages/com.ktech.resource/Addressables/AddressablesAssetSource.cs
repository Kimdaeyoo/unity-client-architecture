using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.Scripting;
using Object = UnityEngine.Object;

namespace KTech.Resource
{
    //@brief Addressables 공급자. 주소는 Addressables 주소(키) 그대로다.
    public sealed class AddressablesAssetSource : IAssetSource
    {
        [Preserve]
        public AddressablesAssetSource()
        {
        }

        public IAssetHandle Load<TAsset>(string InAddress) where TAsset : Object
        {
            if (TryLocate(InAddress, typeof(TAsset), out var location) == false)
            {
                return new AddressablesAssetHandle($"Addressables에 없는 주소다(타입 {typeof(TAsset).Name}). 초기화 전이면 InitializeAsync를 먼저 끝낼 것.");
            }

            return new AddressablesAssetHandle(Addressables.LoadAssetAsync<TAsset>(location));
        }

        //@brief 카탈로그들에서 주소의 위치 하나를 찾는다. 같은 주소가 여러 카탈로그에 있으면 먼저 읽힌 것.
        private static bool TryLocate(string InAddress, Type InType, out IResourceLocation OutLocation)
        {
            OutLocation = null;
            foreach (var locator in Addressables.ResourceLocators)
            {
                if (locator.Locate(InAddress, InType, out var locations) == true && locations.Count > 0)
                {
                    OutLocation = locations[0];
                    return true;
                }
            }

            return false;
        }
    }
}