using Repository.Model;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

public partial class EntityContainer
{
    private Dictionary<int, List<(EntityEnemy Entity, TdEnemy Data)>> _enemyList = new();

    public EntityEnemy InstantiateEnemy(int InMapIndex, (int index, eENTITY_TYPE type, Vector3 position) InDatas, Transform InParent)
    {
        var enemyData = RepositoryContext.ENEMY.Get(InDatas.index);
        var enemy = RentEnemy(enemyData.ASSET_NAME, InDatas.position, InParent);
        if (enemy == null)
            return null;

        if (_enemyList.TryGetValue(InMapIndex, out var list) == true)
        {
            list.Add((enemy, enemyData));
        }
        else
        {
            var enemyList = new List<(EntityEnemy, TdEnemy)>();
            enemyList.Add((enemy, enemyData));
            _enemyList.Add(InMapIndex, enemyList);
        }

        OnSubscribeEnemyStream(enemy);

        enemy.Initialize();
        enemy.InitializeEnemyInfo(enemyData);

        return enemy;
    }

    private void OnSubscribeEnemyStream(EntityEnemy InEnemy)
    {
        InEnemy.AttackStream
               .TakeUntilDisable(InEnemy)
               .Subscribe(attackData =>
               {
                   LogicContext.EFFECT.OnEnemyAttack(InEnemy, attackData, true);
               });
    }

    public void OnRemoveEnemies(int InMapIndex)
    {
        if (_enemyList.TryGetValue(InMapIndex, out var enemylist) == false)
            return;

        foreach (var enemy in enemylist.ToList())
        {
            enemy.Entity.OnClear();
            LogicContext.RESOURCE.OnReturn(enemy.Entity.gameObject);
        }

        _enemyList.Remove(InMapIndex);
    }
}