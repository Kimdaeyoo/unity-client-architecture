using System;

namespace HH.Combat
{
    //@brief 전투 하나의 코어 상태: 전투원 등록부, 시드 난수, 맵 질의, 데이터, 사건, 대상 찾기. 루트(클라, 서버)가 하나 만들고 전투원은 등록될 때 받는다.
    public sealed class BattleCore
    {
        public CombatantRegistry Registry { get; } = null;
        public BattleRandom Random { get; } = null;
        //@brief 피해 적용(체력, 생사를 바꾸는 유일한 곳).
        public DamageApplier Damage { get; } = null;
        //@brief 이번 틱에 난 사건. 루트가 틱 끝에 화면에 넘기고 비운다.
        public BattleEvents Events { get; } = null;
        //@brief 대상 찾기(Hit 판정, 노리기). 전투원 모두가 같이 쓴다.
        //@note 화면 알림을 틱 끝으로, 노리기를 맞은 전투원의 자기 틱으로 미뤄, 한 찾기의 결과를 쓰는 동안 다른 찾기가 끼어들지 않는다.
        public HitTargetFinder TargetFinder { get; } = null;
        //@brief 액션 데이터, 기획 테이블. 없으면(시험 일부) 처리기가 액션을 시작하지 못한다.
        public IBattleData Data { get; } = null;
        //@brief 맵 질의. 없으면(시험) 장애물이 없는 것으로 본다.
        public IBattleNavigation Navigation { get; private set; } = null;

        public BattleCore(BattleRandom InRandom, IBattleNavigation InNavigation, IBattleData InData = null)
        {
            Random = InRandom ?? throw new ArgumentNullException(nameof(InRandom));
            Navigation = InNavigation;
            Data = InData;
            Events = new BattleEvents();
            TargetFinder = new HitTargetFinder();
            Registry = new CombatantRegistry(this);
            Damage = new DamageApplier(Registry, Events);
        }

        //@brief 맵 질의를 바꾼다(맵이 정해진 뒤).
        public void SetNavigation(IBattleNavigation InNavigation)
        {
            Navigation = InNavigation;
        }
    }
}