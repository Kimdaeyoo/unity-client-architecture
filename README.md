# Unity Client Portfolio

Unity 클라이언트 개발 포트폴리오입니다. 직접 설계한 클라이언트 아키텍처(v1 → v2), 다시 설계한 전투 구조, 참여한 프로젝트를 정리했습니다.

## Architecture

> **[아키텍처 문서 보기 (v1, v2, Combat 탭) →](https://kimdaeyoo.github.io/unity-client-architecture/)**

- **v1 (`Scripts/`)**: 이전에 설계한 아키텍처. Context 계층 아래 월드, 엔티티, UI, 리소스 컨테이너
- **v2 (`Packages/`)**: 현재 아키텍처. 장르와 상관없이 새 프로젝트의 뼈대로 쓰려고 만든 개인 UPM 패키지 발췌. v1의 한계(계층 규칙을 사람이 지켜야 함)를 어셈블리, 계약, 스코프로 막음
- **v2 (`Combat/`)**: v1 프로젝트를 v2 위로 옮기며 전투를 다시 설계. 시각은 액션툴 데이터, 값은 기획 테이블, 판정은 엔진 없는 코어

| 페이지 | 내용 |
|---|---|
| **1. v1 — Previous Architecture**<br>[문서 사이트](https://kimdaeyoo.github.io/unity-client-architecture/#v1), [저장소에서 보기](Scripts/README.md) | Key Architecture, Core Systems(Data, Entity/World, UI, Resource), 설계 결정과 한계 |
| **2. v2 — Current Architecture (Packages)**<br>[문서 사이트](https://kimdaeyoo.github.io/unity-client-architecture/#v2), [저장소에서 보기](Packages/README.md) | Packages(app, di, resource, data, ui 등 14개), Key Architecture, Core Systems(DI, Data, UI, Resource) |
| **3. v2 — Combat**<br>[문서 사이트](https://kimdaeyoo.github.io/unity-client-architecture/#combat), [저장소에서 보기](Combat/README.md) | Key Architecture, Core Systems(Tick, Action Data, Skill Effects & Stats, Enemy), 설계 결정과 한계 |

### What Changed

| | v1 (Previous) | v2 (Current) |
|---|---|---|
| 시작점 | `GameManager`가 Context를 순서대로 호출 | `CompositionRoot` + `ContextRunner`, 단계마다 전 Context를 끝까지 돌고 다음 단계 |
| Context 접근 | static 전역 프로퍼티 | 생성자로 받은 계약(인터페이스)만 사용, static 접근점 없음 |
| 계층 규칙 | 구두 규칙 | asmdef 참조와 패키지 의존 방향으로 강제 |
| 생명주기 호출 | 메서드 이름 문자열 + 리플렉션 | `IContext`, `IManager` 인터페이스 |
| 의존 연결 | 직접 참조 | DI 컨테이너, 수명 경계마다 스코프 |
| 리소스 수명 | 풀 컨트롤러, 해제는 호출하는 쪽이 챙김 | 스코프가 소유, 스코프를 닫으면 전부 해제 |
| 테이블 로드 | `[TableName]` 리플렉션, 라벨 일괄 로드 | 생성 코드 `TableSet`, 표 단위 작업 스레드 로드, 동시 수 제한 |
| UI | `UIContainer`가 열고 닫음, 씬 변경 시 전부 닫음 | `UIManager`가 UI마다 리소스 스코프와 DI 자식 스코프를 열고, 닫으면 둘 다 해제 |
| 로그 | `Debugger` | `KLog`, 릴리스 빌드에서 호출문째 제거 |
| 전투 (Combat) | 엔티티가 판정과 연출을 함께, 애니메이션 이벤트, 전역 `Time.timeScale` 히트스톱 | 엔진 없는 코어가 고정 틱으로 판정, 시각은 액션툴 데이터 |

### Technical Stack

| | v1 (`Scripts/`) | v2 (`Packages/`) |
|---|---|---|
| 외부 라이브러리 | Unity, C#, UniTask, UniRx, DOTween, Addressables, MessagePack | Unity, C#, UniTask, R3, ZString, ZLinq, LitMotion, MessagePack, Addressables |
| 직접 만든 것 | Context 계층과 생명주기 전달, 속성 기반 테이블 로더, 엔티티 구조와 월드 이벤트 흐름, 풀링 컨트롤러, UI 베이스 계층 | 앱 시작점과 단계 규칙, DI 컨테이너와 스코프, 리소스 스코프, 테이블 로더, UI 매니저, 로거 |

> v1은 2021년부터 실무 프로젝트에 적용하며 개선해 온 구조를 개인 프로젝트에서 재정립한 아키텍처입니다.<br>
> v2는 2026년 실무 설계와 같은 방향을 장르에 구애받지 않는 재사용 프레임워크로 고도화해, 개인 패키지로 구축했습니다.

## Projects

### Personal Projects

<table>
<tr>
<th width="50%">제일검키우기 (2020, 출시) — 방치형 RPG</th>
<th width="50%">Project Hero (2021) — 방치형 RPG</th>
</tr>
<tr>
<td><img src="Docs/Demo/sword-master.gif" alt="제일검키우기 플레이 장면(전투, 동료 뽑기, 파티 전투)"></td>
<td><img src="Docs/Demo/project-hero.gif" alt="Project Hero 플레이 장면"></td>
</tr>
<tr>
<td>전체 영상: <a href="https://www.youtube.com/watch?v=zciRuyDtBPw">YouTube 1</a>, <a href="https://www.youtube.com/watch?v=lxrE2L9R3Rc">YouTube 2</a></td>
<td>전체 영상: <a href="https://blog.naver.com/kimdaeyoo_/222407238323">블로그</a></td>
</tr>
<tr>
<th width="50%">v1: HH (2024) — 스토리 중심 액션 어드벤처 RPG</th>
<th width="50%">v2: BM (2026) — 야구 매니저</th>
</tr>
<tr>
<td><img src="Docs/Demo/hero-history.gif" alt="Hero History 플레이 장면(마을, 전투, 다리 밑 오리, 밤, 비)"></td>
<td><img src="Docs/Demo/bm.gif" alt="BM 아웃게임 UI 시안과 경기 뷰어(홈런, 2루타, 안타, 호수비, 병살타)"></td>
</tr>
<tr>
<td>전체 영상 (HD): <a href="https://raw.githubusercontent.com/Kimdaeyoo/unity-client-architecture/main/Docs/Demo/side-project-demo.mp4">GitHub에서 보기</a><br>백업: <a href="https://drive.google.com/file/d/1f7mFSnkm2mcs_3Hj11JcTgY3n8VxO91m/view?usp=sharing">Google Drive에서 보기</a></td>
<td>개발 중: 아웃게임 UI, 경기 뷰어</td>
</tr>
<tr>
<th width="50%">v2: HH (2026) — 스토리 중심 액션 어드벤처 RPG</th>
<th width="50%"></th>
</tr>
<tr>
<td><img src="Docs/Demo/hero-history-2026.gif" alt="HH v2 장면(v1 플레이, 액션툴 편집, 웜 보스 전투: 물기, 독 뿜기, 굴파기 습격, 대지 진동, 독 비, 죽음 연출)"></td>
<td></td>
</tr>
<tr>
<td>개발 중: 전투 코어, 액션툴, 웜 보스 AI(페이즈 전환, 스킬 7종), 상태이상</td>
<td></td>
</tr>
</table>

### Company Projects

| 프로젝트 | 장르 | 링크 |
|---|---|---|
| 쿠킹타워 솔리테어 | 솔리테어 카드 | [블로그 영상](https://blog.naver.com/kimdaeyoo_/221572734595) |
| 마이아이돌 | 꾸미기 | [블로그 영상](https://blog.naver.com/kimdaeyoo_/221572747276) |
| NEO SAGA | SLG | [APKPure](https://apkpure.com/kr/neo-saga-prologue-edition/com.mojitogames.neo) |
| 로한2 | MMO RPG | [Google Play](https://play.google.com/store/apps/details?id=com.playwith.rohan2.kr&hl=ko) |
| 키링키우기 | 방치형 | [Google Play](https://play.google.com/store/apps/details?id=com.ex2games.keyring&hl=ko) |

## Tech Blog

과거 기술 블로그: [blog.naver.com/kimdaeyoo_](https://blog.naver.com/kimdaeyoo_)
