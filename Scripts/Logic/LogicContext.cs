using System.Reflection;
using UnityEngine;

public class LogicContext
{
    public static DataModelContainer DATA_MODEL { get; private set; } = new();
    public static SceneContainer SCENE { get; private set; } = new();
    public static GameWorldContainer GAMEWORLD { get; private set; } = new();
    public static CameraContainer CAMERA { get; private set; } = new();
    public static WeatherContainer WEATHER { get; private set; } = new();
    public static LightingContainer LIGHT { get; private set; } = new();
    public static DayNightContainer DAYNIGHT { get; private set; } = new();
    public static UIContainer UI { get; private set; } = new();
    public static ResourceContainer RESOURCE { get; private set; } = new();
    public static EffectContainer EFFECT { get; private set; } = new();
    public static EntityContainer ENTITY { get; private set; } = new();
    public static MapContainer MAP { get; private set; } = new();
    public static SpawnContainer SPAWN { get; private set; } = new();
    public static ItemContainer ITEM { get; private set; } = new();
    public static SystemContainer SYSTEM { get; private set; } = new();

    private static readonly string AWAKE_METHODNAME = "OnAwake";
    private static readonly string START_METHODNAME = "OnStart";
    private static readonly string CLEAR_METHODNAME = "OnClear";

    public static void OnAwake()
    {
        Debugger.LogColorFormat("LogicContext OnAwake", Color.green);
        OnReflection(AWAKE_METHODNAME);
    }

    public static void OnStart()
    {
        Debugger.LogColorFormat("LogicContext OnStart", Color.green);
        OnReflection(START_METHODNAME);
    }

    public static void OnClear()
    {
        OnReflection(CLEAR_METHODNAME);
    }

    public static void OnFixedUpdate()
    {
        GAMEWORLD.OnFixedUpdate();
        WEATHER.OnFixedUpdate();
        DAYNIGHT.OnFixedUpdate();
    }

    public static void OnUpdate()
    {
        EFFECT.OnUpdate();
        MAP.OnUpdate();
    }

    private static void OnReflection(string InMethodName)
    {
        var type = typeof(LogicContext);
        PropertyInfo[] properties = type.GetProperties();

        foreach (var property in properties)
        {
            var method = property.PropertyType.GetMethod(InMethodName);
            if (method is null)
                continue;

            var obj = property.GetValue(type, null);
            method.Invoke(obj, null);
            Debugger.LogColorFormat($"LogicContext {InMethodName} {property.Name}", Color.yellow);
        }
    }
}