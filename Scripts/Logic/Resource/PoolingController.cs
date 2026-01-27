using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;

public class PoolingController : IControllerBase
{
    private Transform _poolHolder = null;

    public Dictionary<string, ObjectPooling> PoolList { get; private set; } = null;

    public void OnAwake()
    {
        PoolList = new();

        var parent = GameObject.Find("@Container");
        _poolHolder = new GameObject("PoolingController").transform;
        _poolHolder.transform.SetParent(parent.transform);
    }

    public void OnClear()
    {
        PoolList.Clear();

        _poolHolder.transform.ClearChildren();
    }

    public void OnStart() { }

    public GameObject RentEntityPool(string InName, Transform InParent = null) => InternalGet(InName, eADDRESSABLE_GROUP_TYPE.ENTITY, InParent);
    public GameObject RentUIPool(string InName, Transform InParent = null) => InternalGet(InName, eADDRESSABLE_GROUP_TYPE.UI, InParent);
    public GameObject RentEffectPool(string InName, Transform InParent = null) => InternalGet(InName, eADDRESSABLE_GROUP_TYPE.EFFECT, InParent);

    private GameObject InternalGet(string InName, eADDRESSABLE_GROUP_TYPE InType, Transform InParent = null)
    {
        if (PoolList.TryGetValue(InName, out var pooling))
        {
            var go = pooling.Rent();

            if (go != null)
                go.transform.SetParent(InParent);

            return go;
        }
        else
        {
            if (TryAddPool(InName, InType, out var newPooling) == false)
            {
                Debugger.LogWarning($"TryAddPool Fail : {InName}");
                return null;
            }

            var go = newPooling.Rent();

            if (go != null)
                go.transform.SetParent(InParent);

            return go;
        }
    }

    private bool TryAddPool(string InAssetName, eADDRESSABLE_GROUP_TYPE InLocationType, out ObjectPoolBase OutPool)
    {
        if (PoolList.ContainsKey(InAssetName))
        {
            OutPool = null;
            return false;
        }

        var location = GetLocationFromAssetName(InAssetName, InLocationType);

        if (location is null)
        {
            OutPool = null;
            return false;
        }

        var pool = new ObjectPooling(InAssetName, location, _poolHolder.transform);
        PoolList.Add(InAssetName, pool);
        OutPool = pool;

        return true;
    }

    private static IResourceLocation GetLocationFromAssetName(string InAssetName, eADDRESSABLE_GROUP_TYPE InLocationType)
    {
        return InLocationType switch
        {
            eADDRESSABLE_GROUP_TYPE.SCENES => null,
            eADDRESSABLE_GROUP_TYPE.ENTITY => LogicContext.ENTITY.GetLocationFromAssetName(InAssetName),
            eADDRESSABLE_GROUP_TYPE.EFFECT => LogicContext.EFFECT.GetLocationFromAssetName(InAssetName),
            _ => null
        };
    }

    public void OnReturn(GameObject InGameObject)
    {
        if (PoolList.TryGetValue(InGameObject.name, out var pool))
        {
            pool.Return(InGameObject);
        }
        else
        {
            Object.Destroy(InGameObject.gameObject);
        }
    }
}