using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;

public class ObjectPooling : ObjectPoolBase
{
    private eADDRESSABLE_GROUP_TYPE _locationType = eADDRESSABLE_GROUP_TYPE.DEFAULT;
    private IResourceLocation _location = null;

    private string _name = string.Empty;
    private Transform _parentTransform = null;

    public ObjectPooling(string InAssetName, IResourceLocation InLocation, Transform InParent, eADDRESSABLE_GROUP_TYPE InLocationType = eADDRESSABLE_GROUP_TYPE.DEFAULT)
    {
        _name = InAssetName;
        _location = InLocation;
        _parentTransform = InParent;
        _locationType = InLocationType;
    }

    protected override GameObject CreateInstance()
    {
        var obj = LogicContext.RESOURCE.Instantiate(_location, _parentTransform);
        obj.name = _name;

        return obj;
    }

    protected override void OnBeforeRent(GameObject InInstance)
    {
        if (_locationType != eADDRESSABLE_GROUP_TYPE.UI)
            InInstance.SetActive(true);
    }

    protected override void OnBeforeReturn(GameObject InInstance)
    {
        InInstance.SetActive(false);
        InInstance.transform.SetParent(_parentTransform);
    }
}