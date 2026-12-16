[← README](../README.md) · [← 2. v2 — Current Architecture (Packages)](../Packages/README.md) · **3. v2 — Combat**

# v2 — Combat

v1 프로젝트(Hero History)를 v2 아키텍처(개인 UPM 패키지) 위로 옮기면서 전투를 다시 설계했습니다. 애니메이션에 묶인 시각은 액션툴 데이터로, 밸런스 값은 기획 테이블로, 판정은 엔진을 모르는 코어로 나눠 나중에 서버도 같은 규칙을 돌릴 수 있게 하는 것이 목표입니다.

- **판정 분리**: 판정, 범위, 효과 규칙은 엔진 참조가 없는 어셈블리(`HH.Combat`, `noEngineReferences`)에 둡니다. 엔진 쪽은 값을 넣고 결과를 보여 주기만 합니다.
- **액션툴 데이터**: Hit, 선입력, 이동 커브, FX, 흔들림, 히트스톱 시점은 액션툴에서 편집해 액션 데이터(MessagePack)로 저장합니다.
- **테이블 데이터 기반 스킬**: 평타, 대시도 스킬입니다. 스킬 하나에 효과(피해, 무적, 이동, 능력치, 회복)를 테이블 한 줄씩 붙입니다.

> 작성 범위: v1 전투(2024)는 직접 작성했습니다. v2쪽의 구조는 설계, 결정, 검증을 직접 했고 구현은 Claude Code로 했습니다. 코드는 구조를 볼 수 있는 범위만 일부 발췌했습니다.

## Key Architecture

![Combat Tick Diagram](../Docs/UML/Current_Combat_Tick.png)

| 층 | 맡는 일 | v1에서는 | 코드 |
|---|---|---|---|
| 엔진 쪽 루트 | FixedUpdate 한 번에 전투 틱 하나. 엔진 상태(위치, 이동 입력)를 모델에 맞추고, 틱 끝에 사건을 읽어 화면에 알림 | 엔티티마다 Update, 코루틴 | `BattleManager` |
| 전투 코어 | 전투 하나의 상태(전투원 목록, 시드 난수, 사건, 대상 찾기, 데이터)를 묶음 | 없음(엔티티가 각자 가짐) | `BattleCore` |
| 　전투원 목록 | 등록 순서(= 틱 순서), 명령 큐 | 컨테이너가 리스트로 보관 | `CombatantRegistry` |
| 　전투원 처리 | 전투원마다 명령, 액션 재생, Hit 판정과 데미지 계산, 능력치, 스스로 공격 | MonoBehaviour 안 | `CombatProcessor` |
| 　데미지 처리 | 계산된 데미지로 체력을 깎고 사망을 판정(무적, 이미 죽은 대상은 제외). 클라이언트, 서버가 같은 규칙 | 엔티티가 직접 | `DamageApplier` |
| 　액션 재생 | 액션 데이터를 1/60초 틱으로 재생, 이벤트가 언제, 어느 갈래로 나는지 계산 | 애니메이션 이벤트 | `ActionRuntime`, `ActionEventResolver` |
| 화면 | 전투원 화면(애니, 체력 바)은 직접 호출, FX와 카메라는 R3 구독 | 엔티티가 직접 | `IEntityView`, `EffectManager`, `CameraManager` |

## Core Systems

### Tick
- **고정 틱**: FixedUpdate 한 번이 전투 틱 하나(1/60초)입니다. 수는 고정소수점(`Fixed64`), 난수는 전투마다 시드 하나로 만든 결정적 난수를 씁니다(둘 다 외부 라이브러리 FixedMathSharp).
- **등록 순서**: 전투원은 등록 순서(플레이어 먼저, 적은 스폰 순)로 돕니다. 입력은 명령 큐에 넣고 다음 틱 처음에 처리합니다.
- **틱 끝 일괄 전달**: 판정 중에는 화면 코드를 부르지 않습니다. 사건(피해, 사망, FX, 흔들림)을 쌓아 두고, 틱이 끝나면 루트가 읽어 전투원 화면은 번호로 찾아 부르고(`NotifyViews`), FX와 카메라 흔들림은 R3 스트림으로 내보냅니다(`NotifyEffects`). 코어는 화면을 모릅니다. 이펙트, 카메라 매니저는 생명주기 `BindEvent`에서 구독하므로 전투 루트는 두 매니저를 모릅니다.

```csharp
// BattleManager.cs
public void Tick()
{
    SyncEntityStates();
    _core.Registry.Tick();
    NotifyViews();
    NotifyEffects();
    _core.Events.Clear();
}
```

- v1에서는: 엔티티가 공격, 피격, 연출을 한 클래스에서 바로 처리했습니다.
- 코드: [BattleManager.cs](Runtime/Context/Logic/Battle/BattleManager.cs), [BattleCore.cs](Runtime/Combat/Battle/BattleCore.cs), [CombatantRegistry.cs](Runtime/Combat/Battle/CombatantRegistry.cs), [CombatProcessor.cs](Runtime/Combat/Battle/CombatProcessor.cs), [DamageApplier.cs](Runtime/Combat/Battle/DamageApplier.cs)

### Action Data
- **데이터 경계**: 애니메이션에 묶인 시각은 액션툴 데이터, 밸런스 값은 기획 테이블에 둡니다. 게임은 두 데이터를 보여 줄 뿐입니다.
- **액션툴**: 애니메이션을 보며 Hit, 선입력 받는 시작, 이동 커브, FX, 흔들림, 히트스톱을 놓습니다.
- **시간 단위**: 파일에는 ms로 저장하고, 읽을 때 전투 틱(1/60초) 프레임으로 바꿉니다. 나중에 틱 길이를 바꿔도 데이터를 다시 만들지 않아도 됩니다.
- **같은 규칙으로 미리보기**: 이벤트가 언제, 어느 갈래(맞음, 치명)로 나는지는 `ActionEventResolver` 하나가 정하고, 게임 재생과 툴 미리보기가 같이 씁니다. 툴에서 고친 범위, 효과 값은 엑셀에 쓰고 테이블 변환을 돌립니다.

![HH Action Tool](../Docs/Demo/hh-action-tool.png)

![Combat Data Diagram](../Docs/UML/Current_Combat_Data.png)

- v1에서는: 타격 시점은 애니메이션 이벤트, 히트스톱은 전역 `Time.timeScale`, 수치는 코드 상수였습니다.
- 코드: [ActionRuntime.cs](Runtime/Combat/Actions/ActionRuntime.cs), [CombatProcessor.Action.cs](Runtime/Combat/Battle/CombatProcessor.Action.cs), [CombatProcessor.Hit.cs](Runtime/Combat/Battle/CombatProcessor.Hit.cs)

### Skill Effects & Stats
- **효과 테이블**: 스킬 하나에 효과를 테이블 한 줄씩 붙입니다. 효과 줄은 `INDEX`(GROUP × 100 + ORDER)가 키이고, 스킬의 `EFFECTS` 칸 번호와 같은 `GROUP`끼리 묶입니다. 효과 종류(DAMAGE, INVINCIBLE, MOVE, STAT, HEAL)와 발동 시점(ON_START 스킬 시작, ON_HIT 맞을 때, PASSIVE 가지고 있는 동안)을 고릅니다.
- **능력치 두 축**: 능력치는 종류(공격력, 치명, 최대 체력, 공격 속도 등)와 값 방식(더하기, 곱하기)으로 나눕니다. 출처(패시브, 버프)별로 쌓고 지웁니다.
- **테이블 enum 공유**: 능력치 종류, 값 방식, 효과 종류 같은 enum은 기획 테이블에서 생성한 것을 코어가 그대로 씁니다.

| INDEX | GROUP | TYPE | TRIGGER | DURATION | VALUE | STAT | VALUE_TYPE |
|---|---|---|---|---|---|---|---|
| 1000501 | 10005 | STAT | ON_START | 30 | -30 | MAX_HP | PERCENT |
| 1000502 | 10005 | STAT | ON_START | 30 | 30 | ATTACK_SPEED | PERCENT |
| 1100501 | 11005 | STAT | PASSIVE | 0 | 1 | CRITICAL_RATE | VALUE |

- 능력치 계산: 지금 값 = (기본 + 더하기 합) × (1 + 곱하기 합 / 100)

### Enemy
- **공격 판단**: 공격 거리(테이블 값, 중심 사이 거리) 안의 가장 가까운 상대를 노립니다. 스킬은 테이블의 비중대로 시드 난수로 고릅니다.
- **쫓기와 돌아가기**: 쫓는 중 상대가 시야 밖으로 나가면 제자리로 돌아가며 체력을 채웁니다. 이 판단도 코어가 합니다.
- **편 구분 없는 공격 흐름**: 플레이어와 적이 같은 공격 흐름을 씁니다. 편마다 다른 것은 정책(누구를 노리나)뿐입니다.

```csharp
// AttackDecider.cs: 공격 거리 = 원 범위(전방위), 대상 1명. Hit 판정과 같은 대상 찾기를 쓴다.
InCore.TargetFinder.Select(InSelf, CreateRange(InAttackDistance), InCore, out var targets);
```

- v1에서는: 적 상태를 코루틴으로 돌리고, 공격할지를 프리팹의 시야 원에 상대 콜라이더가 걸리는지로 정했습니다.
- 코드: [AttackDecider.cs](Runtime/Combat/Battle/AttackDecider.cs)

## Design Decisions & Limits

| 결정 | 이유 | 알고 있는 한계 |
|---|---|---|
| 판정을 엔진 없는 어셈블리로 | 서버가 같은 규칙을 돌리게 하고, 판정을 씬 없이 시험 | 서버 루트는 아직 없음(설계만) |
| 고정소수점, 시드 난수, 고정 틱 | 같은 입력이면 같은 계산 | 위치, 이동은 지금 클라이언트가 기준. 서버 위치 검증은 추출한 맵 데이터로 할 예정 |
| 틱 끝 일괄 전달 | 판정 순서와 화면 코드를 떼어 냄 | 같은 틱 안의 사건은 다음 화면 갱신에서 한꺼번에 보임 |
| 액션툴 데이터와 테이블 분리 | 시각은 툴, 값은 테이블 한 곳이 주인 | - |
| 등록 순서로 틱 | 클라이언트, 서버가 같은 순서를 쓰면 결과가 같음 | 같은 틱에 서로 치면 먼저 등록된 쪽이 먼저 적용 |

[← README](../README.md) · [← 2. v2 — Current Architecture (Packages)](../Packages/README.md) · **3. v2 — Combat**
