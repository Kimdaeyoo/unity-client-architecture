using Repository.Model;
using System;
using System.Collections;
using UnityEngine;

public partial class EntityEnemy : EntityEnemyBase
{
    [Header("EnemyInfo")]
    private EnemyInfo _enemyInfo = null;

    private EnemyMoveController _moveController = null;
    private EntityEnemyRenderer _renderer = null;
    private Sight2DEnemy _sight = null;
    private EnemyHPBar _hpBar = null;

    private Vector3 _originSpawnPosition = Vector3.zero;
    private bool _isComebackMoving = false;

    public EntityPlayer TargetPlayer { get; private set; } = null;
    public bool FlipX => _renderer.FlipX;

    public void OnFixedUpdate()
    {
        if (_sight == null)
            return;

        _sight.OnFixedUpdate();

        Vector2 normDir = this.transform.position - LogicContext.ENTITY.Player.transform.position;
        normDir = normDir.normalized;

        if (_renderer == null)
            return;

        _renderer.SetFlipX(normDir.x > 0 ? false : true);
    }

    public void Initialize()
    {
        _moveController = GetComponent<EnemyMoveController>();
        _renderer = GetComponentInChildren<EntityEnemyRenderer>();
        _sight = GetComponent<Sight2DEnemy>();

        _hpBar = GetComponentInChildren<EnemyHPBar>();
        _hpBar.Subscribe(this);

        _moveController.Initialize();
        _renderer.Initialize();
        _renderer.ResetMaterial();

        transform.localEulerAngles = Vector3.zero;

        SubscribeObservable();
    }

    public virtual void InitializeEnemyInfo(TdEnemy InEnemyInfo)
    {
        _enemyInfo = new(InEnemyInfo);

        _originSpawnPosition = this.transform.position;
        TargetPlayer = null;

        _isComebackMoving = false;

        _attackInfo = new()
        {
            Type = eATTACK_TYPE.NOMAL,
            Damage = _enemyInfo.ATTACK
        };

        _sight.SetDetectionSightData(new DetectionSightData()
        {
            HorizontalViewAngle = 360f,
            Distance = InEnemyInfo.SIGHT_DETECT_RADIUS,
            ViewRotateZ = 0,
            HalfAngle = 360f * 0.5f
        });

        _moveController.SetStoppingDistance(InEnemyInfo.STOPING__DISTANCE);
        _hpBar.InitSlider(_enemyInfo.MAX_HP, _enemyInfo.MAX_HP);

        OnEnableHpBar(false);
    }

    public override void ProcessDamage(AttackData InData)
    {
        if (this.gameObject.activeSelf)
            StartCoroutine(_renderer.HitEffect());

        if (_isComebackMoving == true)
            return;

        if(_enemyInfo.KNOCK_BACK_TYPE == true)
            transform.position += InData.Direction;

        _enemyInfo.CURRENT_HP -= InData.Damage;
        _hitStream.OnNext(_enemyInfo.CURRENT_HP);

        if (_enemyInfo.CURRENT_HP <= 0)
        {
            SetState(eCHARACTOR_STATE.Dead);
        }

        CheckTarget();
    }

    private void CheckTarget()
    {
        if (GetTargetInRange() == false)
        {
            if (_sight.IsDetectsion == true)
                SetState(eCHARACTOR_STATE.Move);
            else
                Debugger.Log("제자리");
        }
        else
            TargetPlayer = _sight.HitedTarget;
    }

    private bool GetTargetInRange()
    {
        return _sight.HitedTarget == null ? false : true;
    }

    protected override IEnumerator Idle()
    {
        if (_isComebackMoving == true)
            _isComebackMoving = false;

        do
        {
            yield return null;

            if (State == eCHARACTOR_STATE.Dead)
                yield break;

            if (_isPlayStop)
                break;

            if (TargetPlayer == true)
            {
                SetState(eCHARACTOR_STATE.Attack);
            }
        } while (!m_IsNewState);
    }

    protected virtual IEnumerator Attack()
    {
        yield return null;

        if (_isPlayStop)
            SetState(eCHARACTOR_STATE.Idle);

        if (TargetPlayer == null)
            SetState(eCHARACTOR_STATE.Idle);

        CheckTarget();
    }

    public void OnAttack()
    {
        if (TargetPlayer == null)
            return;

        if (TargetPlayer.State == eCHARACTOR_STATE.Dash)
            return;

        var skillIndex = CheckSkillIndex();

        var skillInfo = GetSkillInfo(skillIndex);
        _attackInfo.Damage = skillInfo.damage;
        _attackInfo.SkillIndex = skillInfo.index;

        TargetPlayer.ProcessDamage(_attackInfo);

        _attackStream.OnNext(_attackInfo);

        SetState(eCHARACTOR_STATE.Idle);
    }

    private long CheckSkillIndex()
    {
        if (_enemyInfo.SKILL_LIST.Length < 2)
            return _enemyInfo.SKILL_LIST[0].SKILL_INDEX;

        long skillIndex = 0;
        long weight = 0;
        long selectNum = 0;

        selectNum = Mathf.RoundToInt(100 * UnityEngine.Random.Range(0.0f, 1.0f));
        for (int i = 0; i < _enemyInfo.SKILL_LIST.Length; i++)
        {
            weight += _enemyInfo.SKILL_LIST[i].PERCENT;
            if (selectNum <= weight)
            {
                skillIndex = _enemyInfo.SKILL_LIST[i].SKILL_INDEX;
                break;
            }
        }

        return skillIndex;
    }

    private (long index, double damage) GetSkillInfo(long InSkillIndex)
    {
        var skillData = RepositoryContext.SKILL.Get(InSkillIndex);
        var factor = skillData.DAMAGE_FACTOR.GetPercentage();
        var damage = _enemyInfo.ATTACK * factor;

        return (InSkillIndex, damage);
    }

    protected virtual IEnumerator Move()
    {
        var destinationPosition = LogicContext.ENTITY.Player.transform.position;
        _moveController.SetDestination(destinationPosition);

        do
        {
            yield return null;

            if (State == eCHARACTOR_STATE.Dead)
                yield break;

            if (_isPlayStop)
                break;

            if (_isComebackMoving == false)
            {
                if (_sight.IsDetectsion == false)
                {
                    destinationPosition = _originSpawnPosition;
                    _isComebackMoving = true;

                    _enemyInfo.CURRENT_HP = _enemyInfo.MAX_HP;
                    _recoveryStream.OnNext(_enemyInfo.MAX_HP);
                }
                else
                {
                    destinationPosition = LogicContext.ENTITY.Player.transform.position;
                }
            }

            _moveController.SetDestination(destinationPosition);

            if (_moveController.RemainingDistance <= _moveController.StoppingDistance)
            {
                TargetPlayer = _sight.HitedTarget;
                SetState(eCHARACTOR_STATE.Idle);
            }

        } while (!m_IsNewState);
    }

    protected virtual IEnumerator Dead()
    {
        State = eCHARACTOR_STATE.Dead;

        _moveController.Stop();
        _moveController.ResetPath();

        _deadStream.OnNext(_enemyInfo.TdEnemy);

        yield return null;
    }

    public void OnEnableHpBar(bool InEnable)
    {
        _isEnableHpBarStream.OnNext(InEnable);
    }

    public void OnClear() 
    {
        _moveController.Stop();
        _moveController.ResetPath();
    }

    public void OnEnableTargeting(bool InEnable)
    {
        _renderer.OnEnableTargeting(InEnable);
    }
}