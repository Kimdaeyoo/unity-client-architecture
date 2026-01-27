using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public enum eSCENE_TYPE
{
    NONE = 0,
    INTRO,
    LOGIN,
    INGAME
}

public interface ISceneBase
{
    public UniTaskVoid OnEnterScene();
    public UniTask OnExitScene();
    public UniTaskVoid OnActiveSceneChanged();
}

public class SceneContainer : IContainerBase
{
    private Dictionary<eSCENE_TYPE, ISceneBase> _sceneList = null;
    private Dictionary<string, IResourceLocation> _bundlePathList { get; set; } = new Dictionary<string, IResourceLocation>();

    private ISceneBase _currentScene = null;

    public void OnAwake()
    {
        _sceneList = new();

        _bundlePathList.LoadResourceLocations("Scene", typeof(SceneInstance));
    }

    public void OnStart()
    {
        _sceneList.Add(eSCENE_TYPE.INTRO, new SceneIntro());
        _sceneList.Add(eSCENE_TYPE.LOGIN, new SceneLogin());
        _sceneList.Add(eSCENE_TYPE.INGAME, new SceneGame());

        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    public void OnClear()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void OnActiveSceneChanged(Scene InPreviousActiveScene, Scene InNewActiveScene)
    {
        _currentScene?.OnActiveSceneChanged();
    }

    public async UniTaskVoid OnSceneChangeAsync(eSCENE_TYPE InType)
    {
        if (_currentScene != null)
            await _currentScene.OnExitScene();

        if (_sceneList.TryGetValue(InType, out var scene) == true)
        {
            _currentScene = scene;
            scene.OnEnterScene();
        }
    }

    public async UniTask<SceneInstance> OpenSceneAsync(string InName, LoadSceneMode InMode)
    {
        if (_bundlePathList.TryGetValue(InName, out var location) == false)
            return default;

        var scene = await SystemContext.ADDRESSABLE.LoadSceneAsync(location, InMode);

        return scene;
    }
}