using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;

public partial class EntityContainer : IContainerBase
{
    private Dictionary<string, IResourceLocation> _bundlePathList = new();

    public static AbillityController ABILLITY { get; private set; } = new();

    public void OnAwake()
    {
        _bundlePathList.LoadResourceLocations("Entity", typeof(GameObject));
    }

    public void OnStart() { }

    public void OnClear()
    {
        Player = null;
        _enemyList.Clear();
    }

    public void OnFixedUpdate()
    {
        Player?.OnFixedUpdate();

        foreach (var datas in _enemyList.Values)
        {
            foreach (var enemy in datas)
            {
                enemy.Entity.OnFixedUpdate();
            }
        }
    }

    public void InstantiateEntity()
    {
        InstantiatePlayer();
    }

    public void Initialize()
    {
        InitializePlayer();
    }

    public EntityEnemy RentEnemy(string InName, Vector3 InPos, Transform InParent = null)
    {
        var pool = LogicContext.RESOURCE.RentEntityPool(InName, InParent);
        var enemy = pool.GetComponent<EntityEnemy>();

        enemy.transform.position = InPos;
        enemy.gameObject.name = InName;
        enemy.gameObject.SetActive(true);

        return enemy;
    }

    public IResourceLocation GetLocationFromAssetName(string InName)
    {
        return _bundlePathList.TryGetValue(InName, out var outValue) ? outValue : null;
    }
}