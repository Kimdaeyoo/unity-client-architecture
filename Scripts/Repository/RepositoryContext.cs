using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;

public static class RepositoryContext
{
    public static TableLocaliztion LOCALIZTION { get; private set; } = new();
    public static TableSkill SKILL { get; private set; } = new();
    public static TableMessage MESSAGE { get; private set; } = new();
    public static TableConst CONST { get; private set; } = new();
    public static TableEnemy ENEMY { get; private set; } = new();
    public static TableArrangementEnemy ARRANGEMENT_ENEMY { get; private set; } = new();

    private static Dictionary<string, IResourceLocation> _bundlePathList { get; set; } = new();

    private static readonly string METHOD_NAME = "LoadAsync";

    public static void OnAwake()
    {
        _bundlePathList.LoadResourceLocations("Table", typeof(TextAsset));
    }

    public static async UniTask OnStartAsync()
    {
        await LoadAsync();
    }

    private static async UniTask LoadAsync()
    {
        var tasks = new List<UniTask>();
        var type = typeof(RepositoryContext);

        var properties = type.GetProperties();

        foreach (var property in properties)
        {
            var method = property.PropertyType.GetMethod(METHOD_NAME);
            if (method == null)
                continue;

            var obj = property.GetValue(type, null);

            if (GetLocation(property, out IResourceLocation location) == false)
                continue;

            tasks.Add((UniTask)method.Invoke(obj, new object[] { location }));
        }

        await UniTask.WhenAll(tasks);
    }

    private static bool GetLocation(PropertyInfo InPropertyInfo, out IResourceLocation InLocation)
    {
        var attribute = Attribute.GetCustomAttributes(InPropertyInfo.PropertyType);
        if (attribute.Length <= 0)
        {
            InLocation = null;
            return false;
        }

        if (_bundlePathList.TryGetValue((attribute[0] as TableName).Name, out var location) == false)
        {
            InLocation = null;
            return false;
        }

        InLocation = location;
        return true;
    }
}