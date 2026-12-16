using FixedMathSharp;

namespace HH.Combat
{
    //@brief 피해 적용 규칙: 꺼졌거나 죽었거나 무적이면 적용하지 않고, 아니면 체력을 줄이고 0 이 되면 죽인다. 결과를 사건으로 남기고 대상 전투원에 알린다.
    //@note 체력과 생사를 바꾸는 곳은 여기 하나다. 클라, 서버가 같은 규칙으로 적용한다.
    public sealed class DamageApplier
    {
        private readonly CombatantRegistry _registry = null;
        private readonly BattleEvents _events = null;

        public DamageApplier(CombatantRegistry InRegistry, BattleEvents InEvents)
        {
            _registry = InRegistry;
            _events = InEvents;
        }

        //@brief 피해를 적용한다. 적용했으면 true(맞음), 대상이 없거나 꺼졌거나 죽었거나 무적이면 false.
        //@note 사건 순서: 피해 → 대상 전투원의 반응(넉백 요청) → 사망.
        public bool Apply(in DamageEvent InHit)
        {
            if (_registry.TryGetModel(InHit.TargetId, out var target) == false)
                return false;
            if (target.IsActive == false || target.IsAlive == false || target.IsInvincible == true)
                return false;

            var amount = HpUtility.ToDamage(InHit.Amount);
            var hp = FixedMath.Max(Fixed64.Zero, target.Hp - amount);
            target.SetHp(hp);
            if (hp <= Fixed64.Zero)
                target.SetAlive(false);

            var applied = InHit.WithApplied(amount, hp);
            _events.Add(BattleEvent.Damaged(applied));
            if (_registry.TryGetCombatant(InHit.TargetId, out var combatant) == true)
                combatant.OnHitTaken(applied);

            if (hp <= Fixed64.Zero)
                _events.Add(BattleEvent.Died(applied));

            return true;
        }
    }
}