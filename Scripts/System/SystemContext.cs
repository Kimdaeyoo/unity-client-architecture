using UnityEngine;

public class SystemContext
{
    public static AddressableSystem ADDRESSABLE { get; private set; } = new();

    public static void OnAwake()
    {
        ADDRESSABLE.OnAwake();
    }

    public static void RemoveResourceLocator()
    {
        ADDRESSABLE.RemoveResourceLocator();
    }
}
