using System.Collections.Generic;
using HH.Combat;
using HH.Combat.Actions;
using HH.Context.Logic;
using HH.Context.Logic.Managers;
using KTech.Log;
using R3;
using UnityEngine;

//@brief 클라이언트에서 전투 틱을 돌리는 루트. 시드 난수, 전투원 등록부, 데이터(BattleCore)를 가지고 엔진 쪽 일(클라 값 넣기, 입력, 화면)을 잇는다.
//@note 틱 순서, 명령 처리 순서, 대상 찾기, 판정은 코어(CombatantRegistry, CombatProcessor)가 정한다. 서버는 이 클래스를 쓰지 않고 같은 코어로 자기 루트를 만든다.
//@note 틱 하나: ① 엔진 상태를 모델에 맞추기 ② 코어 틱(명령 → 전투원 틱) ③ 쌓인 사건을 화면에 알리고 비우기. 화면 코드는 판정이 끝난 뒤에만 돈다.
//@note 사건 전달: 전투원 화면 일은 번호로 찾아 바로 부르고(NotifyViews), 연출(FX, 흔들림)은 스트림으로 낸다(NotifyEffects). EffectManager, CameraManager 가 BindEvent 에서 구독한다(이 클래스는 그 매니저들을 모른다).
//@note FixedUpdate 한 번 = 전투 틱 하나다. Fixed Timestep 을 전투 틱(1/60초)에 맞춰 두어 시간을 틱으로 바꾸는 계산이 없다.
public sealed class BattleManager : ManagerBase, IBattleAccess
{
    //@note 전투 데이터는 계약(IBattleData)만 받는다(DI 로 주입).
    private readonly IBattleData _data = null;
    private readonly Subject<ActionFxFiredEvent> _fxStream = new();
    private readonly Subject<FeedbackEvent> _shakeStream = new();

    private BattleCore _core = null;

    //@brief 틱 끝에 띄울 액션 FX.
    public Observable<ActionFxFiredEvent> FxStream => _fxStream;
    //@brief 틱 끝에 줄 카메라 흔들림(액션 데이터의 흔들림 이벤트).
    public Observable<FeedbackEvent> ShakeStream => _shakeStream;

    //@brief 전투 틱 하나를 돈다. 엔진 값을 모델에 넣고, 코어 틱을 돌고, 그 틱의 사건을 화면에 넘긴다.
    public void Tick()
    {
        SyncEntityStates();
        _core.Registry.Tick();
        NotifyViews();
        NotifyEffects();
        _core.Events.Clear();
    }

    //@brief 쌓인 사건 중 전투원 하나의 화면 일(액션, 피해, 사망, 체력, 이동 요청, 히트스톱)을 그 화면에 알린다.
    //@note 화면을 아는 쪽은 루트다. 코어는 사건만 쌓고, 서버 루트는 화면 없이 같은 코어를 돈다.
    private void NotifyViews()
    {
        var events = _core.Events.Events;
        var targets = _core.Events.Targets;
        for (int i = 0, count = events.Count; i < count; ++i)
        {
            var e = events[i];
            switch (e.Kind)
            {
                case EBattleEventKind.ActionStarted:
                    if (_core.Registry.TryGetView(e.CombatantId, out var started) == true)
                        started.OnActionStarted(e);
                    break;
                case EBattleEventKind.ActionEnded:
                    if (_core.Registry.TryGetView(e.CombatantId, out var ended) == true)
                        ended.OnActionEnded(e);
                    break;
                case EBattleEventKind.Damaged:
                    if (_core.Registry.TryGetView(e.CombatantId, out var damaged) == true)
                        damaged.OnDamaged(e.Damage);
                    break;
                case EBattleEventKind.Died:
                    if (_core.Registry.TryGetView(e.CombatantId, out var died) == true)
                        died.OnDied(e.Damage);
                    break;
            }
        }
    }

    //@brief 엔티티 하나에 묶이지 않는 연출을 스트림으로 내고(FX, 흔들림), 데이터 없음은 경고를 남긴다. 엔티티 화면 일은 NotifyViews 가 먼저 넘겼다.
    private void NotifyEffects()
    {
        var events = _core.Events.Events;
        for (int i = 0, count = events.Count; i < count; ++i)
        {
            var e = events[i];
            switch (e.Kind)
            {
                case EBattleEventKind.Fx:
                    PlayActionFx(e);
                    break;
                case EBattleEventKind.Shake:
                    _shakeStream.OnNext(e.File.Feedback[e.Index]);
                    break;
                case EBattleEventKind.DataMissing:
                    WarnMissing(e);
                    break;
            }
        }
    }
}