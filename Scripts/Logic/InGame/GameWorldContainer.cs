using System.Linq;
using UniRx;
using UnityEngine;

public partial class GameWorldContainer : IContainerBase
{
    private Transform _entityRoot = null;
    
    public Transform GameWorld { get; private set; } = null;

    public void OnAwake() { }
    public void OnStart() { }
    public void OnClear() { }

    public void OnFixedUpdate()
    {
        LogicContext.ENTITY.OnFixedUpdate();
    }

    public void Instantiate()
    {
        GameWorld = GameObject.Find("InGameWorld").transform;
        _entityRoot = GameObject.Find("Entities").transform;

        LogicContext.ENTITY.InstantiateEntity();

        OnSubscribeSpawnStream();

        LogicContext.MAP.Instantiate();
        LogicContext.MAP.CreateMapStream.Subscribe(mapIndex =>
                                        {
                                            LogicContext.SPAWN.Instantiate(mapIndex);
                                        });

        LogicContext.MAP.RemoveMapStream.Subscribe(mapIndex =>
                                        {
                                            LogicContext.SPAWN.OnRemoveSpawnPoints(mapIndex);
                                            LogicContext.ENTITY.OnRemoveEnemies(mapIndex);
                                        });

        LogicContext.ENTITY.SightStream.TakeUntilDisable(LogicContext.ENTITY.Player.gameObject)
                                        .DelayFrame(10)
                                        .Subscribe(sightData =>
                                        {
                                            LogicContext.MAP.InstantiateMaps(sightData).Forget();
                                        });
    }

    private void OnSubscribeSpawnStream()
    {
        LogicContext.SPAWN.SpawnStream.Subscribe(data =>
                                        {
                                            if (data.SpawnTpye == eENTITY_TYPE.MONSTER)
                                            {
                                                var position = RepositoryContext.SPAWN.GetPosition(data.Index);
                                                var enemy = LogicContext.ENTITY.InstantiateEnemy(data.MapIndex, (data.SpawnIndex, data.SpawnTpye, position), _entityRoot);

                                                enemy.DeadStream
                                                       .TakeUntilDisable(enemy)
                                                       .Take(1)
                                                       .Subscribe(enemyData =>
                                                       {
                                                           LogicContext.ENTITY.Player.AddExp(enemyData.EXP);
                                                           LogicContext.EFFECT.RentGold(LogicContext.GAMEWORLD.GameWorld, enemy.transform.position);
                                                       });

                                                enemy.DeadAnimEndStream
                                                       .TakeUntilDisable(enemy)
                                                       .Take(1)
                                                       .Subscribe(enemyData =>
                                                       {
                                                           data.OnSpawnCoolTime().Forget();
                                                           LogicContext.RESOURCE.OnReturn(enemy.gameObject);
                                                       });

                                                LogicContext.LIGHT.UpdateShadows();
                                            }
                                        });
    }

    public void Initialize()
    {
        LogicContext.ENTITY.Initialize();
        LogicContext.LIGHT.Initialize();
        LogicContext.DAYNIGHT.Initialize();
        LogicContext.WEATHER.Initialize();

        LogicContext.DAYNIGHT.CycleCurrentTimeStream.Subscribe(cycleTime =>
        {
            LogicContext.LIGHT.SetDirectionalLightAngleValue(cycleTime);
        });
    }
}