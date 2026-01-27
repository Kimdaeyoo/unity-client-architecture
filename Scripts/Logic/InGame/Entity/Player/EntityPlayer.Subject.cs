using System;
using UniRx;
using UnityEngine;

public partial class EntityPlayer : EntityBase
{
    private IDisposable _moveDisposable = null;
    private IDisposable _sightDisposable = null;

    [Header("Subject")]
    protected Subject<(AttackData attackData, Vector3 targetPos)> _attackStream = new();
    public IObservable<(AttackData attackData, Vector3 targetPos)> AttackStream { get { return _attackStream; } }

    protected Subject<bool> _deadStream = new();
    public IObservable<bool> DeadStream { get { return _deadStream; } }

    protected Subject<(Vector2 rightDiagonal, Vector2 leftDiagonal, Vector2 rightDiagonalDown, Vector2 leftDiagonalDown, Vector2 up, Vector2 down, Vector2 right, Vector2 left)> _sightStream = new();
    public IObservable<(Vector2 rightDiagonal, Vector2 leftDiagonal, Vector2 rightDiagonalDown, Vector2 leftDiagonalDown, Vector2 up, Vector2 down, Vector2 right, Vector2 left)> SightStream { get { return _sightStream; } }

    private void SubscribeObservable()
    {
        _moveDisposable = null;
        _moveDisposable?.Dispose();
        _moveDisposable = _moveController.DirectionStream.TakeUntilDisable(this.gameObject)
                                                          .Subscribe(direction =>
                                                          {
                                                              _renderer.SetDirection(direction);
                                                              _sight.OnChangedSightAngle(_renderer.Dir);
                                                          }).AddTo(this);

        _sightDisposable = null;
        _sightDisposable?.Dispose();
        _sightDisposable = _sight.SightStream.TakeUntilDisable(this.gameObject)
                                             .Subscribe(sightData =>
                                             {
                                                 _sightStream.OnNext(sightData);
                                             }).AddTo(this);
    }
}