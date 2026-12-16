[← README](../README.md) · **1. v1 — Previous Architecture** · [2. v2 — Current Architecture (Packages) →](../Packages/README.md) · [3. v2 — Combat →](../Combat/README.md)

# v1 — Previous Architecture

이전(2024년) 설계한 클라이언트 아키텍처입니다. 코드는 이 구조를 적용한 2D 액션 RPG 프로젝트에서 발췌했습니다.

## Key Architecture

![GameManager Architecture Diagram](../Docs/UML/V1_GameManager.png)

| 층 | 맡는 일 | 코드 |
|---|---|---|
| Entry | `GameManager`만 Unity 생명주기를 받고, Context에 System → Repository → Logic 순서로 전달 | [GameManager.cs](GameManager.cs) |
| SystemContext | Addressables 래핑, 리소스 로드와 해제 | [SystemContext.cs](System/SystemContext.cs), [AddressableSystem.cs](System/AddressableSystem.cs) |
| RepositoryContext | 테이블 데이터 로드와 조회 | [RepositoryContext.cs](Repository/RepositoryContext.cs) |
| LogicContext | 게임 로직 허브. 하위 컨테이너(Scene, GameWorld, Entity, UI, Resource …)를 static 프로퍼티로 들고, 생명주기(`OnAwake`, `OnStart`, `OnClear`)를 리플렉션으로 일괄 호출 | [LogicContext.cs](Logic/LogicContext.cs) |

UML: [Context](../Docs/UML/Context.png)

## Core Systems

### Data / Repository
- 테이블 클래스에 `[TableName]`을 달면 Addressables `Table` 라벨에서 위치를 찾아 전 테이블을 로드
- 테이블을 추가해도 로더 코드를 고치지 않음, 로드 후 Dictionary로 캐싱
- 코드: [RepositoryContext.cs](Repository/RepositoryContext.cs), [TableEnemy.cs](Repository/TableEnemy.cs)

### Entity / World
- **Player / Enemy 분리**: `EntityBase` 아래 `EntityPlayer`, `EntityEnemyBase` → `EntityEnemy`
- **Move / Renderer / Sight 모듈화**: 엔티티는 MoveController(이동), Renderer(스프라이트, 피격 셰이더), Sight(시야) 컴포넌트를 조합
- **Object Pooling**: 적은 Instantiate가 아니라 풀에서 대여(`RentEntityPool`)하고 반납
- **월드 이벤트 흐름(UniRx 스트림)**: 엔티티는 상태를 스트림으로 알리고, 컨테이너가 구독해 맵, 스폰, 연출에 연결. 엔티티는 맵과 스폰을 직접 알지 않음
- 이 프로젝트의 전투는 [3. v2 — Combat](../Combat/README.md)에서 다시 설계했습니다.

![World Event Architecture Diagram](../Docs/UML/V1_WorldEvent.png)

- 코드: [GameWorldContainer.cs](Logic/InGame/GameWorldContainer.cs), [EntityContainer.cs](Logic/InGame/Entity/EntityContainer.cs), [EntityContainer.Player.cs](Logic/InGame/Entity/EntityContainer.Player.cs), [EntityContainer.Enemy.cs](Logic/InGame/Entity/EntityContainer.Enemy.cs), [EntityPlayer.cs](Logic/InGame/Entity/Player/EntityPlayer.cs), [EntityEnemy.cs](Logic/InGame/Entity/Enemy/EntityEnemy.cs), [EntityRendererBase.cs](Logic/InGame/Entity/EntityRendererBase.cs)

![Entity UML](../Docs/UML/Entity.png)

![GameWorld UML](../Docs/UML/InGame.png)

### UI
- **Panel / Popup / Widget 계층**: `UIWidgetBase` → `UIBase` → `UIPanelBase`, `UIPopupBase`
- **캔버스 층 분리**: Hud, Panel, Popup, System, Effect
- **Async UI 로딩**: Addressables `UI` 라벨, `OpenPanelUIAsync<T>`, `OpenPopupUIAsync<T>`
- **씬 변경 시 자동 정리**: `activeSceneChanged`에서 열린 UI를 모두 닫음
- 코드: [UIContainer.cs](Logic/UI/UIContainer.cs), [UI/Base](Logic/UI/Base)

![UI UML](../Docs/UML/UI.png)

### Resource
- Addressables 로드와 풀 대여, 반납을 `ResourceContainer` 한곳으로 모음(Entity, UI, Effect 풀)
- 코드: [ResourceContainer.cs](Logic/Resource/ResourceContainer.cs), [PoolingController.cs](Logic/Resource/PoolingController.cs), [ObjectPooling.cs](Logic/Resource/ObjectPooling.cs)

## Design Decisions & Limits

| 결정 | 이유 | 알고 있는 한계 |
|---|---|---|
| MonoBehaviour 진입점 1개 | 초기화 순서를 Unity 실행 순서에 맡기지 않고 코드로 고정 | GameManager에 순서 지식이 몰림 |
| Context 3층 분리 | 엔진 의존(System)과 데이터(Repository)를 게임 로직에서 떼기 | **규칙일 뿐 강제가 아님**. 어디서든 static으로 접근 가능 |
| 컨테이너끼리 스트림으로 연결 | 엔티티가 맵, 스폰, 연출을 직접 알지 않게 | 구독이 컨테이너 곳곳에 흩어져 흐름 추적이 어려움 |
| `[TableName]` + 라벨 일괄 로드 | 테이블 추가 시 로더 수정 없음 | 리플렉션 비용, 테이블 간 로드 순서 제어 없음 |
| 풀링을 ResourceContainer로 | 대여, 반납 지점 일원화 | 해제 시점은 호출하는 쪽이 챙겨야 함 |

이 한계를 어떻게 막았는지는 다음 페이지에 있습니다.

[← README](../README.md) · **1. v1 — Previous Architecture** · [2. v2 — Current Architecture (Packages) →](../Packages/README.md) · [3. v2 — Combat →](../Combat/README.md)
