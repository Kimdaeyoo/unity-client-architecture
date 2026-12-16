using System;
using System.Collections.Generic;
using FixedMathSharp;

namespace HH.Combat.Actions
{
    //@brief Hit 이 났을 때 맞은 결과를 정하는 쪽(판정). 재생기는 대상 고르기와 피해 계산을 모르고 이 결과로 갈래만 고른다.
    public interface IActionHitResolver
    {
        //@param InHitNumber 타격 번호(다단 B 는 틱 순서 + 1)
        public ActionHitOutcome ResolveHit(int InHitNumber);
    }

    //@brief 엔티티가 지금 하는 액션 한 건의 재생. 1/60초 고정 틱으로 돈다.
    //@note 액션 시간 = 틱마다 히트스톱 배율(멈춤 0, 감속 SlowScale, 보통 1)만큼 흐른다. 히트스톱은 로직 시간에 들어간다(다음 Hit, 선입력 시각이 툴과 같다).
    //@note 이벤트 「언제, 어느 갈래」는 ActionEventResolver 가 정한다. 대상, 피해는 IActionHitResolver 가 정한다.
    public sealed class ActionRuntime
    {
        private readonly List<ScheduledActionEvent> _scheduledEvents = null;
        private readonly HitStopSpec _hitStopSetting = default;
        private readonly Dictionary<int, ActionHitOutcome> _hitOutcomesByHitNumber = new Dictionary<int, ActionHitOutcome>();
        private readonly List<ActionEventFired> _firedThisTick = new List<ActionEventFired>();
        private ActionHitOutcome _lastHitOutcome = ActionHitOutcome.MISS;
        private int _nextEventIndex = 0;
        private Fixed64 _elapsedFrames = Fixed64.Zero;
        private int _freezeTicksLeft = 0;
        private int _slowTicksLeft = 0;
        private Fixed64 _slowTimeScale = Fixed64.One;
        private bool _isStarted = false;

        public ActionFile File { get; }
        public EActionDirection Direction { get; }
        public int LengthFrames { get; }

        //@brief 지금 액션 프레임(1/60초, 히트스톱으로 늦어진 시간).
        public int Frame => (int)FixedMath.Floor(_elapsedFrames);
        //@brief 지금 액션 시간(프레임, 소수 포함). 애니메이션은 이 값 ÷ 60 초 지점을 그린다.
        public Fixed64 Time => _elapsedFrames;
        public bool IsFinished { get; private set; } = false;
        //@brief 지금 시간 배율 = 히트스톱 배율(멈춤 0, 감속, 보통 1) × 재생 배율(공격 속도).
        public Fixed64 TimeScale => (_freezeTicksLeft > 0 ? Fixed64.Zero : _slowTicksLeft > 0 ? _slowTimeScale : Fixed64.One) * PlaybackSpeed;
        //@brief 재생 배율(공격 속도 등). 1 = 데이터 그대로. 2 면 Hit, 선입력, 끝이 모두 절반 시각에 온다. 히트스톱 길이(틱)는 바뀌지 않는다.
        public Fixed64 PlaybackSpeed { get; set; } = Fixed64.One;
        //@brief 바로 앞 Start / AdvanceTick 에서 난 일.
        public IReadOnlyList<ActionEventFired> Fired => _firedThisTick;
        //@brief 지금 이동 커브 진행 비율(0 ~ 1). 커브가 없으면 0.
        public Fixed64 MoveProgress => MoveCurveMath.Evaluate(File.MoveCurve, _elapsedFrames);
        //@brief 바로 앞 AdvanceTick 에서 늘어난 진행 비율. 게임은 이것 × 총 거리만큼 옮긴다(히트스톱이면 액션 시간처럼 멈추고 느려진다).
        public Fixed64 MoveDelta { get; private set; } = Fixed64.Zero;

        //@param InLengthFrames 액션 길이(프레임). 다단 B 는 테이블 지속 × 60.
        //@param InTickFrames 다단 B 의 틱 프레임(ActionEventResolver.TickFrames). 다른 종류는 null.
        public ActionRuntime(ActionFile InFile, EActionDirection InDirection, int InLengthFrames, int[] InTickFrames, HitStopSpec InHitStop)
        {
            File = InFile ?? throw new ArgumentNullException(nameof(InFile));
            Direction = InDirection;
            LengthFrames = Math.Max(0, InLengthFrames);
            _hitStopSetting = InHitStop;
            _scheduledEvents = ActionEventResolver.CreateSchedule(InFile, InDirection, InTickFrames);
        }

        //@brief 0 프레임의 일을 낸다. AdvanceTick 보다 먼저 한 번 부른다.
        public void Start(IActionHitResolver InResolver)
        {
            if (_isStarted == true)
                throw new InvalidOperationException("이미 시작했다.");

            _isStarted = true;
            _firedThisTick.Clear();
            FireDueEvents(InResolver);
        }

        //@brief 한 틱(1/60초 실제 시간) 진행하고, 그 사이 지난 일을 낸다.
        public void AdvanceTick(IActionHitResolver InResolver)
        {
            if (_isStarted == false)
                throw new InvalidOperationException("Start 를 먼저 부른다.");

            _firedThisTick.Clear();
            MoveDelta = Fixed64.Zero;
            if (IsFinished == true)
                return;

            var scale = TimeScale;
            if (_freezeTicksLeft > 0)
                _freezeTicksLeft -= 1;
            else if (_slowTicksLeft > 0)
                _slowTicksLeft -= 1;

            var before = MoveProgress;
            _elapsedFrames += scale;
            MoveDelta = MoveProgress - before;
            FireDueEvents(InResolver);
        }

        private void FireDueEvents(IActionHitResolver InResolver)
        {
            var now = Frame;
            while (_nextEventIndex < _scheduledEvents.Count && _scheduledEvents[_nextEventIndex].Frame <= now)
            {
                var e = _scheduledEvents[_nextEventIndex++];
                if (e.Kind == EActionEventKind.Hit)
                {
                    var outcome = InResolver != null ? InResolver.ResolveHit(e.HitNumber) : ActionHitOutcome.MISS;
                    _hitOutcomesByHitNumber[e.HitNumber] = outcome;
                    _lastHitOutcome = outcome;
                    _firedThisTick.Add(new ActionEventFired(e.Kind, e.Index, e.Frame, e.HitNumber, outcome));
                    continue;
                }

                var condition = ActionEventResolver.ConditionOf(File, e.Kind, e.Index);
                var branch = e.BranchHitNumber > 0 && _hitOutcomesByHitNumber.TryGetValue(e.BranchHitNumber, out var linked) ? linked : _lastHitOutcome;
                if (ActionEventResolver.BranchOn(condition, branch, ActionEventResolver.IsPerTarget(File, e.Kind, e.Index)) == false)
                    continue;

                _firedThisTick.Add(new ActionEventFired(e.Kind, e.Index, e.Frame, e.HitNumber, branch));
                if (e.Kind == EActionEventKind.Feedback && File.Feedback[e.Index].Kind == EFeedbackKind.HitStop)
                    ApplyHitStop(_hitStopSetting);
            }

            if (IsFinished == false && now >= LengthFrames)
            {
                IsFinished = true;
                _firedThisTick.Add(new ActionEventFired(EActionEventKind.End, -1, LengthFrames, 0, ActionHitOutcome.MISS));
            }
        }
    }
}