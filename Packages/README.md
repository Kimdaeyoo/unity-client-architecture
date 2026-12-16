[← README](../README.md) · [← 1. v1 — Previous Architecture](../Scripts/README.md) · **2. v2 — Current Architecture (Packages)** · [3. v2 — Combat →](../Combat/README.md)

# v2 — Current Architecture (Packages)

최근(2026년) 설계한 클라이언트 아키텍처입니다. 코드는 개인 UPM 패키지에서 발췌했습니다.

- **패키지로 만든 이유**: 여러 프로젝트와 회사를 거치며 새 프로젝트를 시작할 때마다 비슷한 로직(앱 시작, 리소스, 테이블, UI 등)을 매번 새로 만들어야 했습니다. 이것을 장르와 상관없이 쓸 수 있는 큰 뼈대(프레임워크)로 묶어 자산으로 남기면, 새 프로젝트를 빠르게 구성할 수 있다고 판단했습니다.

- **v1에서 바꾼 점**: v1의 가장 큰 한계는 "계층 규칙을 사람이 지켜야 한다"는 점이었습니다. v2는 이를 **어셈블리, 계약, 스코프로 막는** 방향입니다.

- 패키지 저장소는 비공개이고, 구조를 볼 수 있는 범위만 옮겼습니다.

| 패키지 | 코드 | 한 줄 |
|---|---|---|
| [`com.ktech.app`](com.ktech.app) | 발췌 | 앱 시작점, Context와 매니저 실행 순서, 씬 전환 |
| [`com.ktech.di`](com.ktech.di) | 발췌 | 생성자 주입 컨테이너와 스코프 |
| [`com.ktech.resource`](com.ktech.resource) | 발췌 | 리소스 스코프, 풀 |
| [`com.ktech.data`](com.ktech.data) | 발췌 | 테이블 로더 |
| [`com.ktech.ui`](com.ktech.ui) | 발췌 | UI 매니저, 위젯 기반 클래스, 위젯 공통 함수 |
| `com.ktech.log` | — | 로거 |
| `com.ktech.core` | — | 공용 유틸: 컬렉션, PCG 난수, 시간, 확장 메서드 |
| `com.ktech.save` | — | 로컬 저장: 설정, 게임 진행 데이터, 백업, 변조 검사 |
| `com.ktech.localize` | — | 현지화: 언어별 문구, 이미지, 스프라이트, 음성 |
| `com.ktech.font` | — | 언어별 폰트 폴백, 머티리얼 프리셋 |
| `com.ktech.build` | — | 빌드 파이프라인: 코드 생성 → 검사 → 테스트 → 빌드 |
| `com.ktech.cheat` | — | 개발용 치트 명령, 치트 패널 |
| `com.ktech.importpolicy` | — | 에디터 임포트 정책: 텍스처, 오디오, 모델 설정 규칙과 위반 보고 |
| `Tools/TableConverter` | — | 기획 엑셀 → 테이블 바이트, C# 코드(.NET 8) |

## Key Architecture

`GameManager`, `SystemContext`, `RepositoryContext`, `LogicContext`는 게임 쪽 코드의 사용 예입니다(패키지 가이드 예시). 패키지는 계약과 실행 규칙만 갖고, 어떤 Context를 어떤 순서로 만들지는 게임이 `CreateContexts()`에서 정합니다.

![Context Architecture Diagram](../Docs/UML/Current_Context.png)

![Context Boot Sequence Diagram](../Docs/UML/Current_ContextBoot.png)

| 층 | 맡는 일 | v1에서는 | 코드 |
|---|---|---|---|
| Entry | `CompositionRoot`(추상 MonoBehaviour)를 게임이 상속해 Context 목록을 의존 순서대로 만듦 | `GameManager`가 직접 호출 | `com.ktech.app/Runtime/CompositionRoot.cs` |
| Context 실행 | `ContextRunner`가 단계마다 모든 Context를 끝낸 뒤 다음 단계로, 해제는 역순, 부팅 실패, 취소 처리 | 리플렉션으로 메서드 이름 호출 | `ContextRunner.cs`, `IContext.cs` |
| Manager 실행 | Context 안 매니저를 `ManagerGroup`이 같은 규칙으로 실행. 형제 매니저는 초기화부터 이탈까지만 호출 가능 | 컨테이너가 static으로 서로 호출 | `ManagerGroup.cs`, `IManager.cs` |
| 씬 전환 | `SceneFlow`: 새 씬 로드 → 루트에 주입 → 진입 → 이전 씬 이탈 → 언로드. 실패하면 되돌림 | `SceneContainer` | `SceneFlow.cs`, `ISceneRoot.cs` |
| 계층 규칙 | 패키지마다 asmdef. 의존 방향 밖의 타입은 이름조차 쓸 수 없음 | 구두 규칙 | 각 패키지 `*.asmdef` |


## Core Systems

### DI
- `ContainerBuilder`(등록) → `Container`(생성, 해석) 분리. 컨테이너에는 등록 API가 없음
- 수명 3종: Transient, Singleton(선언한 컨테이너에 하나), Scoped(요청한 컨테이너마다 하나)
- 수명 경계마다 `Scope`. 해제하면 그 스코프가 만든 `IDisposable`을 생성 역순으로 해제
- 미등록 타입은 만들지 않고 예외. 순환 참조는 요청 경로가 담긴 예외
- v1에서는: 없음(static 직접 참조)

![DI Architecture Diagram](../Docs/UML/Current_DI.png)
- 코드: `com.ktech.di/Runtime/` (Container, Scope, Registration …)

### Data
- 기획 엑셀을 `TableConverter`가 MessagePack 바이트 테이블과 C# 코드로 바꿉니다. 게임 폴더에 생기는 것은 생성 코드와 손으로 쓰는 partial 테이블 파일뿐입니다.

![Data Pipeline Diagram](../Docs/UML/Current_DataPipeline.png)

- 생성되는 코드: 엑셀 시트 하나가 테이블 클래스 하나(`MonsterTable`, 행은 `TdMonster`)가 됩니다. 테이블 전체 클래스 `GameTables`가 이 테이블들을 속성(`Monster`, `Level` …)으로 갖고, 게임은 `_tables.Monster`처럼 꺼내 씁니다.
- 패치보다 먼저 써야 하는 테이블(변환기에서 "패치 전"으로 체크한 파일의 시트)은 `GameTables` 대신 `PrePatchTables`에 들어가고, 바이트는 빌드에 포함되는 Resources에 놓입니다.
- 그 밖에 enum, 문자열 키 상수(`*Keys`)가 생성됩니다.
- 프로그래머는 partial 파일에서 키 열(`[TableKey]`)과 다른 기준 조회용 캐시(`OnCreateCache`)만 씁니다. 변환기가 이 파일을 읽어 코드 생성에 반영하므로 실행 중 리플렉션이 없습니다.

![Data Architecture Diagram](../Docs/UML/Current_Data.png)

- 로드: 패치 전 테이블은 빌드에 든 Resources에서, 나머지는 패치 뒤 Addressables에서 받습니다.
- `TableLoader`는 칸 4개가 테이블을 하나씩 가져가 **작업 스레드**에서 역직렬화와 키 사전을 만들고, 메인 스레드에서 바이트를 바로 놓습니다. 메모리에 있는 바이트는 칸 수만큼이라 최고점이 낮습니다.
- 조회: `_tables.Monster.Get(1001)`, `_tables.Const.MAX_INVENTORY_COUNT`. 문자열 키는 생성된 상수로 적어 오타가 컴파일 오류로 잡힙니다.

![Data Load Sequence Diagram](../Docs/UML/Current_DataLoad.png)

- v1에서는: `[TableName]` 리플렉션, 메인 스레드에서 라벨 일괄 로드
- 코드: `com.ktech.data/Runtime/DataTable.cs`, `KeyedDataTable.cs`, `TableKeyAttribute.cs`, `Unity/TableLoader.cs`

### UI
- `UIManager`가 주소 테이블에서 주소를 찾아 열고, **UI마다 리소스 스코프와 DI 자식 스코프**를 열어 주입. 닫으면 두 스코프를 해제
- 층 캔버스 7개: Hud, Window, Popup, Wait, MessageBox, Floating, Toast. 윈도우가 열리면 HUD 층을 끄고 맨 위 윈도우만 보임
- 윈도우와 팝업을 타입으로 나눠 엶(`OpenWindow<T>`, `OpenPopup<T>`). 팝업은 주인 UI가 닫히면 함께 닫힘
- 뒤로 가기 처리 순서를 패키지가 정함(운반 취소 → 대기 → 메시지박스 → 팝업 → 윈도우)
- 위젯 수명: `UIWidgetBase` → `UIBase` → `UIWindowBase`, `UIPopupBase`. 켜질 때 연결한 구독은 꺼질 때 자동 해제
- v1에서는: `UIContainer`가 열고 `Destroy`로 닫음, 씬 변경 시 전부 닫음, 리소스 해제는 따로 챙김
- 코드: `com.ktech.ui/Runtime/UGUI/UIManager.cs`, `UIScopeInstaller.cs`, `UIWidgetBase.cs`, `UIBase.cs`

![UI Architecture Diagram](../Docs/UML/Current_UI.png)

### Resource
- `IResourceService.CreateScope`로 연 스코프가 에셋, 인스턴스, 풀, 아틀라스 스프라이트를 **소유**
- 주소 하나에 에셋 핸들 하나. 같은 주소를 여러 번 로드해도 공급자 로드는 한 번
- 스코프를 닫으면 풀 → 스프라이트 → 인스턴스 → 에셋 순으로 전부 해제
- 시작할 때 테이블이 가리키는 주소가 모두 있는지 미리 검사
- Addressables는 어댑터(`AddressablesAssetSource`)로 분리. 핵심 코드는 Addressables를 모름
- v1에서는: `ResourceContainer`가 풀 대여, 반납을 모았지만 해제 시점은 호출하는 쪽이 챙김
- 코드: `com.ktech.resource/Runtime/ResourceScope.cs`, `ResourceScope.Pool.cs`, `PrefabPool.cs`, `Addressables/AddressablesAssetSource.cs`

![Resource Architecture Diagram](../Docs/UML/Current_Resource.png)

스코프는 쓰는 쪽의 수명에 맞춰 열고 닫습니다.

| 수명 | 여는 곳 | 닫는 곳 | 넣는 것 |
|---|---|---|---|
| 앱 | 루트 매니저 `Initialize` | 앱 종료 | 사운드 믹서, 공용 UI 아틀라스, 공용 이펙트 풀 |
| 스테이지, 씬 | 스테이지 매니저 `OnLoadAsync` 또는 `Initialize` | `OnRelease` | 배경, 몬스터 프리팹, 스테이지 이펙트 풀 |
| UI 하나 | `UIManager`가 UI를 열 때 | UI를 닫을 때 | 그 화면에서만 쓰는 이미지, 언어별 이미지 |

UI 하나의 스코프가 열리고 닫히는 흐름입니다. 창 코드는 `[Inject]`로 자기 스코프를 받아 쓰고, 해제는 신경 쓰지 않습니다.

![Resource Scope Usage Diagram](../Docs/UML/Current_ResourceUsage.png)

[← README](../README.md) · [← 1. v1 — Previous Architecture](../Scripts/README.md) · **2. v2 — Current Architecture (Packages)** · [3. v2 — Combat →](../Combat/README.md)
