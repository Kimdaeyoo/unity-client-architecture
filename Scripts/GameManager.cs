using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 60;
        OnAwake();
    }

    private void Start()
    {
        OnStartAsync().Forget();
        OnStart();
    }

    private void FixedUpdate()
    {
        LogicContext.OnFixedUpdate();
    }

    private void Update() 
    {
        LogicContext.OnUpdate();
    }

    private void OnAwake()
    {
        SystemContext.OnAwake();
        RepositoryContext.OnAwake();
        LogicContext.OnAwake();

        SystemContext.RemoveResourceLocator();
    }

    private void OnStart()
    {
        LogicContext.OnStart();

        LogicContext.SCENE.OnSceneChangeAsync(eSCENE_TYPE.LOGIN).Forget();
    }

    private async UniTaskVoid OnStartAsync()
    {
        await RepositoryContext.OnStartAsync();
    }

    private void OnClear()
    {
        LogicContext.OnClear();
    }
}