# Unity Game Architecture (Portfolio)

Unity 기반 게임 클라이언트 **아키텍처 설계 포트폴리오**입니다.

Context / Container 구조와 Addressables, UniTask를 활용해 **확장성과 유지보수성**을 목표로 설계했습니다.

---

## Key Architecture

**Entry**

* `GameManager` : Unity Lifecycle 단일 진입점

**Context Layer**

* `SystemContext` : Addressables 래핑, 리소스 로딩/해제
* `RepositoryContext` : 테이블 데이터
* `LogicContext` : 게임 로직 허브 (Scene / Entity / UI / World)

---

## Core Systems

**Data / Repository**

* Attribute 기반 테이블 매핑
* Dictionary 캐싱

**Entity / World**

* Player / Enemy 분리 구조
* Move / Render / Sight 모듈화
* Object Pooling 적용

**UI**

* Panel / Popup / Widget 계층화
* Async UI 로딩
* Scene 변경 시 자동 정리

---

## Technical Stack

* Unity / C#
* UniTask (Async)
* Addressables
* Container & Data-Driven Pattern

---

## Demo

**사이드 프로젝트**

![사이드 프로젝트 데모](Docs/Demo/demo-preview.gif)

| | |
|---|---|
| **전체 영상 (HD)** | [GitHub에서 보기](https://raw.githubusercontent.com/Kimdaeyoo/unity-client-architecture/main/Docs/Demo/side-project-demo.mp4) |
| **백업** | [Google Drive에서 보기](https://drive.google.com/file/d/1f7mFSnkm2mcs_3Hj11JcTgY3n8VxO91m/view?usp=sharing) |

> GitHub README는 저장소 내 `<video>` 태그를 지원하지 않아, 미리보기는 GIF로 표시합니다.

---

## Tech Blog

[▶ 과거 기술 블로그 ] ▶️ [ https://blog.naver.com/kimdaeyoo_ ]

---

## Purpose

이 저장소는 단순 기능 구현이 아닌,

* **실서비스 확장을 고려한 구조 설계**
* **팀 단위 협업을 전제로 한 책임 분리**
* **장기 유지보수 가능한 Unity 아키텍처**

를 목표로 구성되었습니다.

> Unity 클라이언트 구조 설계 역량과 시스템 사고 방식을 보여주기 위한 포트폴리오입니다.

> UML 다이어그램은 `/Docs/UML` 경로에 포함되어 있습니다.
