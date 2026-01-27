using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneGame : ISceneBase
{
    public async UniTaskVoid OnEnterScene()
    {
        await LogicContext.SCENE.OpenSceneAsync("GameScene", LoadSceneMode.Single);
        Debugger.LogColorFormat("SceneGame OnEnterScene", Color.yellow);
    }

    public async UniTask OnExitScene()
    {
        await Resources.UnloadUnusedAssets();
    }

    public async UniTaskVoid OnActiveSceneChanged()
    {
        LogicContext.GAMEWORLD.Instantiate();
        await OpenUI();
        Initialize();
    }

    private async UniTask OpenUI()
    {
        List<UniTask> tasks = new List<UniTask>
        {
            LogicContext.UI.OpenUIAsync<UITopHud>("UI_Top_Hud"),
            LogicContext.UI.OpenUIAsync<UIBottomHud>("UI_Bottom_Hud"),
         };

        await UniTask.WhenAll(tasks);
    }

    private void Initialize()
    {
        LogicContext.GAMEWORLD.Initialize();
        LogicContext.CAMERA.OnEnterInGame();
    }
}