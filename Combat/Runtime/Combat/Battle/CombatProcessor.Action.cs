using System.Collections.Generic;
using FixedMathSharp;
using HH.Combat.Actions;

namespace HH.Combat
{
    //@brief 지금 액션 재생: 1/60초 고정 틱으로 ActionRuntime 을 돌리고, 난 일(FX, 흔들림, 히트스톱, 선입력, 끝, 이동 효과)을 사건으로 남긴다.
    //@note 시각과 갈래는 ActionRuntime 이 정한다(액션툴 미리보기와 같다). Hit 때 맞은 대상은 Hit 번호별로 남겨 FX, 히트스톱 사건이 가리킨다.
    public sealed partial class CombatProcessor
    {
        private ActionRuntime _runtime = null;
        //@brief 액션 한 틱. 이동 효과(MOVE)가 있는 스킬(대시)은 이동 커브가 늘어난 진행 × 총 거리만큼 이동을 요청한다.
        private void TickAction()
        {
            if (_runtime == null)
                return;

            //@note 이번 틱에 액션이 끝나 다음 콤보가 바로 시작돼도(_actionSkill 이 바뀐다), 이동량은 틱을 시작할 때의 스킬(예: 대시 거리)로 계산한다. 그래서 먼저 담아 둔다.
            var skill = _actionSkill;
            _runtime.AdvanceTick(this);
            var moveDelta = _runtime.MoveDelta;
            DispatchFired();

            if (moveDelta == Fixed64.Zero || SkillEffectUtility.TryGetMove(skill, out var distance, out var kind) == false)
                return;

            var direction = SkillEffectUtility.MoveDirection(kind, _model.MoveInput, FacingOf(_model.ActionDirection));
            _core.Events.Add(BattleEvent.MoveRequested(Id, direction, moveDelta * distance));
        }
    }
}