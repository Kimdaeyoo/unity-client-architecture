using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public interface IPlayerEntity
{
    public void SetLevel(int InLevel);
    public void AddExp(long InExp);
}

public partial class EntityPlayer : EntityBase, IPlayerEntity
{
    [Header("HeroInfo")]
    [SerializeField] private Abillity _abillity = null;

    private PlayerMoveController _moveController = null;
    private EntityPlayerRenderer _renderer = null;
    private Sight2DPlayer _sight = null;
    private DashTrail _dashTrail = null;

    public int Level { get; private set; } = default;
    public long Exp { get; private set; } = default;

    public int TargetCount => _abillity.TARGET_COUNT;

    private static readonly float ATTACK_MOVE_DISTANCE = 2f;
    private static readonly float NACKBACK_DISTANCE = 4f;
    private static readonly int CRITICAL_FACTOR = 2;

    private static readonly long FIRST_SKILL_INDEX = 10000;
    private static readonly long SECOND_SKILL_INDEX = 10001;
    private static readonly long THIRD_SKILL_INDEX = 10002;

    public void OnFixedUpdate()
    {
        if (_sight == null)
            return;

        _sight.OnFixedUpdate();

        if (State != eCHARACTOR_STATE.Idle)
            return;

        if (State.Equals(eCHARACTOR_STATE.Dash) == true)
            return;

        _moveController.OnFixedUpdate();
    }

    public void Initialize()
    {
        _moveController = GetComponent<PlayerMoveController>();
        _renderer = GetComponentInChildren<EntityPlayerRenderer>();
        _sight = GetComponent<Sight2DPlayer>();
        _dashTrail = GetComponentInChildren<DashTrail>();

        _renderer.Initialize();
        _renderer.ResetMaterial();

        _moveController.Initialize();
        _comboCountQueue = new();
        _attackInfo = new();

        transform.localEulerAngles = Vector3.zero;

        SetPlayerData();
        SetAbillity();
        SubscribeObservable();
    }

    private void SetPlayerData()
    {
        var playerInfo = LogicContext.DATA_MODEL.PlayerInfo;
        Level = playerInfo.Level;
        Exp = playerInfo.Exp;
    }

    public void SetAbillity()
    {
        _abillity = new()
        {
            ATTACK = 2,
            CRITICAL = 10f,
            CRITICAL_ATTACK = 100f,
            MAXHP = 100,
            CURRENTHP = 100,
            TARGET_COUNT = 2,
        };
    }

    public void OnCheckAttack()
    {
        if (State.Equals(eCHARACTOR_STATE.Dash) == true)
            return;

        if (CheckCombo() == true)
            return;

        OnAttack().Forget();
    }

    public async UniTaskVoid OnAttack()
    {
        SetState(eCHARACTOR_STATE.Attack);

        if (OnSelectedComboCount(out var count) == false)
            return;

        OnRenderer(count);

        var direction = _moveController.DashDirection * ATTACK_MOVE_DISTANCE;

        if (TryGetTarget(out var enemyList) == false)
            return;

        _attackInfo.Direction = _moveController.DashDirection * NACKBACK_DISTANCE;

        CheckCritical(count);

        await OnHitStop();

        while (enemyList.MoveNext())
        {
            var enemy = enemyList.Current;
            enemy.ProcessDamage(_attackInfo);
            _attackStream.OnNext((_attackInfo, enemy.transform.position));
        }
    }

    public async UniTask OnHitStop()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(0.07f));
        Time.timeScale = 0;
        await UniTask.Delay(TimeSpan.FromSeconds(RepositoryContext.CONST.HITSTOP_TIME), ignoreTimeScale: true);
        Time.timeScale = 0.3f;
        await UniTask.Delay(TimeSpan.FromSeconds(RepositoryContext.CONST.HITSLOW_TIME), ignoreTimeScale: true);
        Time.timeScale = 1f;
    }

    private void OnRenderer(int InComboCount)
    {
        if (InComboCount == 0)
        {
            _renderer.OnAttack();
        }
        else if (InComboCount == 1)
        {
            _renderer.OnAttackCombo();
        }
        else if (InComboCount == 2)
        {
            _renderer.OnAttackCombo2();
        }
    }

    public void OnFinishedAttack()
    {
        if (_comboCountQueue.TryDequeue(out var count) == true)
        {
            if (count == 2)
            {
                SetState(eCHARACTOR_STATE.Idle);
                InitCombo();
                return;
            }

            if (IsCombo == true)
            {
                OnAttack().Forget();
                return;
            }
            else
            {
                SetState(eCHARACTOR_STATE.Idle);
                InitCombo();
                return;
            }
        }
        else
        {
            SetState(eCHARACTOR_STATE.Idle);
            InitCombo();
        }
    }

    public void OnFinishedDash()
    {
        SetState(eCHARACTOR_STATE.Idle);
        InitCombo();
        _dashTrail.SetEnabled(false);
    }

    private bool TryGetTarget(out IEnumerator<EntityEnemy> OutEnemyList)
    {
        if (_sight.TryGetNearTargetList(out var enemyList) == false)
        {
            OutEnemyList = null;
            return false;
        }

        OutEnemyList = enemyList;
        return true;
    }

    protected void CheckCritical(int InComboCount)
    {
        var _selectAttack = SelectAttackCritical();

        var attackInfo = GetAttackInfo(InComboCount);
        _attackInfo.Type = _selectAttack;
        _attackInfo.SkillIndex = attackInfo.skillIndex;
        _attackInfo.Damage = _selectAttack == eATTACK_TYPE.NOMAL ? attackInfo.damage : attackInfo.damage * CRITICAL_FACTOR;
    }

    private (long skillIndex, double damage) GetAttackInfo(int InComboCount)
    {
        var skillIndex = FIRST_SKILL_INDEX;
        if (InComboCount == 0)
            skillIndex = FIRST_SKILL_INDEX;
        else if (InComboCount == 1)
            skillIndex = SECOND_SKILL_INDEX;
        else if (InComboCount == 2)
            skillIndex = THIRD_SKILL_INDEX;

        var skillData = RepositoryContext.SKILL.Get(skillIndex);
        var factor = skillData.DAMAGE_FACTOR.GetPercentage();
        var damage = _abillity.ATTACK * factor;

        return (skillIndex, damage);
    }

    protected eATTACK_TYPE SelectAttackCritical()
    {
        eATTACK_TYPE selectAttackCritical = eATTACK_TYPE.NOMAL;
        double _weight = 0;
        double _selectNum = 0;

        _selectNum = Random.Range(0.0f, 100.0f);

        _weight += _abillity.CRITICAL;
        if (_selectNum <= _weight)
        {
            selectAttackCritical = eATTACK_TYPE.CRITICAL;
            return selectAttackCritical;
        }

        return selectAttackCritical;
    }

    public override void ProcessDamage(AttackData InData)
    {
        var _damage = InData.Damage;

        _abillity.CURRENTHP -= _damage;

        if (this.gameObject.activeSelf)
            StartCoroutine(_renderer.HitEffect());

        if (_abillity.CURRENTHP <= 0)
        {
            SetState(eCHARACTOR_STATE.Dead);
            _abillity.CURRENTHP = 0;
        }
    }

    public void OnDash()
    {
        if (State.Equals(eCHARACTOR_STATE.Idle) == false)
            return;

        SetState(eCHARACTOR_STATE.Dash);

        _renderer.OnDash();
        _dashTrail.SetEnabled(true);

        _moveController.OnDash();
    }
}