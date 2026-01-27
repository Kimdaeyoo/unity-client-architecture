using System;
using UniRx;
using UnityEngine;

public partial class EntityContainer
{
    private IDisposable _attackDisposable = null;
    private IDisposable _sightDisposable = null;

    public EntityPlayer Player { get; private set; } = null;

    protected Subject<(Vector2 rightDiagonal, Vector2 leftDiagonal, Vector2 rightDiagonalDown, Vector2 leftDiagonalDown, Vector2 up, Vector2 down, Vector2 right, Vector2 left)> _sightStream = new();
    public IObservable<(Vector2 rightDiagonal, Vector2 leftDiagonal, Vector2 rightDiagonalDown, Vector2 leftDiagonalDown, Vector2 up, Vector2 down, Vector2 right, Vector2 left)> SightStream { get { return _sightStream; } }

    public void InstantiatePlayer()
    {
        if (_bundlePathList.TryGetValue("Player", out var location) == false)
            return;

        var playerInfo = LogicContext.DATA_MODEL.PlayerInfo;
        var createPosition = new Vector3(playerInfo.POSITION_X, playerInfo.POSITION_Y, playerInfo.POSITION_Z);
        var player = SystemContext.ADDRESSABLE.Instantiate(location, createPosition);

        Player = player.GetComponent<EntityPlayer>();
        OnSubscribePlayerStream();
    }

    private void OnSubscribePlayerStream()
    {
        _attackDisposable = null;
        _attackDisposable?.Dispose();
        _attackDisposable = Player.AttackStream
            .TakeUntilDisable(Player.gameObject)
            .Subscribe(data =>
            {
                LogicContext.EFFECT.OnPlayerAttack(data.attackData, data.targetPos, true);
                LogicContext.CAMERA.Shake(data.attackData.Type == eATTACK_TYPE.CRITICAL ? true : false);
            });

        _sightDisposable = null;
        _sightDisposable?.Dispose();
        _sightDisposable = Player.SightStream.TakeUntilDisable(Player.gameObject)
                                            .Subscribe(sightData =>
                                            {
                                                _sightStream.OnNext(sightData);
                                            });
    }

    private void InitializePlayer()
    {
        Player.Initialize();
    }
}