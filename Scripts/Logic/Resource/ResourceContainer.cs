using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;

public enum eADDRESSABLE_GROUP_TYPE
{
    DEFAULT,
    UI,
    SCENES,
    TABLE,
    ATLAS,
    ENTITY,
    MAP,
    SOUND,
    EFFECT,
}

public partial class ResourceContainer : IContainerBase
{
    private static SpriteController _spriteController { get; set; } = new SpriteController();
    private static PoolingController _poolingController { get; set; } = new PoolingController();

    public void OnAwake()
    {
        _spriteController.OnAwake();
        _poolingController.OnAwake();
    }

    public void OnStart()
    {
        _spriteController.OnStart();
    }

    public void OnClear()
    {
        _poolingController.OnClear();
    }

    public Sprite GetSprite(string InAtlasName, string InSpriteName)
    {
        return _spriteController.GetSprite(InAtlasName, InSpriteName);
    }

    public GameObject RentEntityPool(string InName, Transform InParent = null) => _poolingController.RentEntityPool(InName, InParent);
    public GameObject RentUIPool(string InName, Transform InParent = null) => _poolingController.RentUIPool(InName, InParent);
    public GameObject RentEffectPool(string InName, Transform InParent = null) => _poolingController.RentEffectPool(InName, InParent);

    public void OnReturn(GameObject InGameObject)
    {
        _poolingController.OnReturn(InGameObject);
    }

    public GameObject Instantiate(IResourceLocation InAssetLocation, Transform InParent = null)
    {
        return SystemContext.ADDRESSABLE.Instantiate(InAssetLocation, InParent);
    }
}