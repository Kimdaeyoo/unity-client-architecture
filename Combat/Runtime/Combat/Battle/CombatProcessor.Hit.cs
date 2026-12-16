using System;
using FixedMathSharp;
using HH.Combat.Actions;
using HH.Data;

namespace HH.Combat
{
    //@brief Hit 판정(편 구분 없음): 그 타의 범위(table_SkillHit + 능력치 보너스) 안 상대에게 피해를 준다. 맞은 결과로 재생기가 일반 / 치명 갈래를 고른다.
    public sealed partial class CombatProcessor
    {
        //@note 그 타 줄이 없으면 1타 줄을 쓰고, 그것도 없으면 맞지 않는다.
        //@note 대상마다 무적 → 회피 → 피해 굴림 → 적용 순이다. 난수는 회피(대상에게 회피가 있을 때), 치명(치명 확률이 있을 때), 흔들림(스킬일 때) 순으로 굴린다.
        //@warning 대상 목록은 코어의 대상 찾기 버퍼다. 피해 적용은 사건만 남기고 다른 찾기를 부르지 않으므로 도는 동안 덮이지 않는다.
        public ActionHitOutcome ResolveHit(int InHitNumber)
        {
            var data = _core.Data;
            if (data.TryGetSkillHit(_actionSkillIndex, InHitNumber, out var hit) == false && data.TryGetSkillHit(_actionSkillIndex, 1, out hit) == false)
            {
                _core.Events.Add(BattleEvent.DataMissing(Id, _actionId, _actionSkillIndex));
                return ActionHitOutcome.MISS;
            }

            if (TryFaceTarget() == false)
                return ActionHitOutcome.MISS;

            //@note 패시브(범위 반각, 대상 수)를 더한다.
            var halfAngle = FixedMath.Min(Fixed64.OneEighty, hit.HalfAngle + _stats.HitHalfAngle);
            var range = new HitRange(hit.Shape, hit.Radius, halfAngle, hit.Width, hit.TargetCount + (int)FixedMath.Round(_stats.GetBonus(ESTAT_KIND.TARGET_COUNT), MidpointRounding.AwayFromZero));
            _core.TargetFinder.Select(_model, range, _core, out var targets);
            if (targets.Count == 0)
                return ActionHitOutcome.MISS;

            var factor = FixedValueUtility.PercentToRatio(SkillEffectUtility.DamagePercent(_actionSkill, InHitNumber));
            //@note 스킬 타격만 피해 흔들림을 더한다(기본 공격력과 상한 중 작은 쪽까지).
            var variance = State == ECombatState.Skill ? FixedMath.Min(_stats.GetBase(ESTAT_KIND.ATTACK), _spec.SkillVarianceCap) : Fixed64.Zero;
            var knockback = _model.MoveInput * hit.Knockback;
            //@note 이 타의 맞은 대상 기록을 비우고 아래 반복에서 다시 채운다(데미지도 아래 반복에서 매긴다).
            ClearHitTargets(InHitNumber);

            //@note 범위 안 대상마다: 무적, 회피면 건너뛰고, 데미지를 굴려 적용하고, 적용된 대상을 일반, 치명으로 세어 기록한다.
            int normal = 0, critical = 0;
            for (int i = 0, count = targets.Count; i < count; ++i)
            {
                var target = targets[i];
                if (target.IsInvincible == true)
                    continue;
                if (IsEvadedBy(target.Id) == true)
                    continue;

                //@note 데미지 계산(공격력 × 배율, 치명, 흔들림). 이미 죽었거나 꺼진 대상이면 Apply 가 false 다.
                var result = _damage.Roll(_stats.Attack, factor, _stats.CriticalRate, _stats.CriticalDamage, variance);
                var damage = new DamageEvent(Id, target.Id, _actionSkillIndex, result.Damage, result.IsCritical, knockback);
                if (_core.Damage.Apply(damage) == false)
                    continue;

                if (result.IsCritical == true)
                    ++critical;
                else
                    ++normal;

                RecordHitTarget(InHitNumber, new BattleHitTarget(target.Id, result.Damage, result.IsCritical));
            }

            //@note 일반, 치명 수를 돌려준다. 재생기가 이 결과로 이어질 연출 갈래(일반 타격, 치명 타격)를 고른다.
            return new ActionHitOutcome(normal, critical);
        }
    }
}