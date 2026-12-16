using FixedMathSharp;
using HH.Data;

namespace HH.Combat
{
    //@brief 전투원의 공격 판단(편 구분 없음): 노릴 대상 정하기, 대상이 공격 거리 안인가, 지금 공격을 시작할 수 있나.
    //@note 플레이어와 적이 같은 규칙을 쓴다. 공격을 정하는 쪽(입력 명령, 자동 사냥, 몬스터 AI)과 스킬 고르는 방식만 호출부가 다르다.
    //@note 대상 찾기는 Hit 판정과 같은 HitTargetFinder 로 한다(원 범위, 대상 1명). 거리는 전투원 위치(중심 사이), 공격 거리는 표 값이다.
    public static class AttackDecider
    {
        //@brief 공격 거리 안에서 가장 가까운, 장애물에 가리지 않은 상대를 찾는다. 거리가 같으면 먼저 등록된 쪽.
        //@warning 코어의 대상 찾기(BattleCore.TargetFinder)를 쓴다. 다른 찾기 결과를 도는 중에 부르지 말 것.
        public static bool TryFindTarget(CombatantModel InSelf, Fixed64 InAttackDistance, BattleCore InCore, out CombatantModel OutTarget)
        {
            OutTarget = null;
            if (IsReady(InSelf, InAttackDistance, InCore) == false)
                return false;

            InCore.TargetFinder.Select(InSelf, CreateRange(InAttackDistance), InCore, out var targets);
            if (targets.Count == 0)
                return false;

            OutTarget = targets[0];
            return true;
        }

        //@brief 노릴 대상 번호를 정한다: 노리는 대상이 아직 전투에 있으면 그대로, 없으면 선공일 때만 공격 거리 안에서 새로 찾는다. 없으면 0.
        //@note 비선공은 맞거나 쫓아가 도착했을 때(호출부) TryFindTarget 으로 대상을 정한다.
        public static int GetTargetId(CombatantModel InSelf, int InTargetId, bool InIsAggressive, Fixed64 InAttackDistance, BattleCore InCore)
        {
            if (InCore == null)
                return 0;
            if (InTargetId != 0 && InCore.Registry.TryGetModel(InTargetId, out _) == true)
                return InTargetId;
            if (InIsAggressive == false)
                return 0;

            return TryFindTarget(InSelf, InAttackDistance, InCore, out var target) == true ? target.Id : 0;
        }

        //@brief 공격 거리 = 원 범위(전방위), 대상 1명.
        private static HitRange CreateRange(Fixed64 InAttackDistance)
        {
            return new HitRange(EHIT_SHAPE.CIRCLE, InAttackDistance, Fixed64.Zero, Fixed64.Zero, 1);
        }
    }
}