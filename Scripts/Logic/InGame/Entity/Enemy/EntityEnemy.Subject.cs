using Repository.Model;
using System;
using UniRx;

public partial class EntityEnemy : EntityEnemyBase
{
    protected Subject<AttackData> _attackStream = new ();
    public IObservable<AttackData> AttackStream { get { return _attackStream; } }

    protected Subject<double> _hitStream = new ();
    public IObservable<double> HitStream { get { return _hitStream; } }

    protected Subject<double> _recoveryStream = new ();
    public IObservable<double> RecoveryStream { get { return _recoveryStream; } }

    protected Subject<TdEnemy> _deadStream = new ();
    public IObservable<TdEnemy> DeadStream { get { return _deadStream; } }
    protected Subject<TdEnemy> _deadAnimEndStream = new();
    public IObservable<TdEnemy> DeadAnimEndStream { get { return _deadAnimEndStream; } }

    protected Subject<bool> _isEnableHpBarStream = new();
    public IObservable<bool> IsEnableHpBarStream { get { return _isEnableHpBarStream; } }

    private void SubscribeObservable()
    {

    }

    public void OnNextDeadAnimEndStream() 
    {
        _deadAnimEndStream.OnNext(_enemyInfo.TdEnemy);
    }
}