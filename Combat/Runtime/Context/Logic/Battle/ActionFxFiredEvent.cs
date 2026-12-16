using System.Collections.Generic;
using HH.Combat.Actions;
using UnityEngine;

//@brief 액션 데이터의 FX 이벤트가 이번 틱에 났다. BattleManager 가 틱 끝에 FxStream 으로 내고, EffectManager 가 받아 띄운다.
//@warning HitTargets 는 재사용 버퍼다. 구독 함수 안에서만 읽고 들고 있지 않는다.
public readonly struct ActionFxFiredEvent
{
    public readonly FxEvent Fx;
    public readonly EActionDirection Direction;
    public readonly Transform Self;
    //@note 이 Hit 에 맞은 대상(Transform)과 공격 결과. 맞은 대상 FX 가 아니면 비어 있다.
    public readonly IReadOnlyList<(Transform Target, AttackData Attack)> HitTargets;

    public ActionFxFiredEvent(FxEvent InFx, EActionDirection InDirection, Transform InSelf, IReadOnlyList<(Transform Target, AttackData Attack)> InHitTargets)
    {
        Fx = InFx;
        Direction = InDirection;
        Self = InSelf;
        HitTargets = InHitTargets;
    }
}
