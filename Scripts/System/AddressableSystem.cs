using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public partial class AddressableSystem
{
    private static IEnumerable<object> _resourceList = null;

    public void OnAwake()
    {
        Initialize();
    }

    public async UniTask<T> LoadAssetAsync<T>(IResourceLocation InAssetLocation) where T : Object
    {
        var handle = Addressables.LoadAssetAsync<T>(InAssetLocation);
        await handle.Task;

        var result = handle.Result;
        OnRelease(handle);

        return result;
    }

    public T LoadAsset<T>(IResourceLocation InAssetLocation) where T : Object
    {
        var handle = Addressables.LoadAssetAsync<T>(InAssetLocation).WaitForCompletion();

        return handle;
    }

    public async UniTask<SceneInstance> LoadSceneAsync(IResourceLocation InResourceLocation, LoadSceneMode InMode)
    {
        var handle = Addressables.LoadSceneAsync(InResourceLocation, InMode);
        await handle.Task;

        var result = handle.Result;

        OnRelease(handle);

        return result;
    }

    public async UniTask<GameObject> InstantiateAsync(IResourceLocation InAssetLocation, Transform InParent = null)
    {
        var asset = await LoadAssetAsync<GameObject>(InAssetLocation);
        var result = GameObject.Instantiate(asset, InParent);

        return result;
    }

    public GameObject Instantiate(IResourceLocation InAssetLocation, Transform InParent = null)
    {
        var asset = LoadAsset<GameObject>(InAssetLocation);
        var result = GameObject.Instantiate(asset, InParent);

        return result;
    }

    public GameObject Instantiate(IResourceLocation InAssetLocation, Vector3 InPosition, Transform InParent = null)
    {
        var asset = LoadAsset<GameObject>(InAssetLocation);
        var result = GameObject.Instantiate(asset, InPosition, Quaternion.identity, InParent);

        return result;
    }

    public IList<IResourceLocation> LoadResourceLocations(string InLableName, Type InType)
    {
        IList<IResourceLocation> handle = null;
        if (InType == null)
            handle = Addressables.LoadResourceLocationsAsync(InLableName).WaitForCompletion();
        else
            handle = Addressables.LoadResourceLocationsAsync(InLableName, InType).WaitForCompletion();

        return handle;
    }

    public async UniTask UnloadSceneAsync(SceneInstance InSceneInstance)
    {
        await Addressables.UnloadSceneAsync(InSceneInstance);
    }

    private void OnRelease(AsyncOperationHandle InHandle)
    {
        Addressables.Release(InHandle);
    }
}