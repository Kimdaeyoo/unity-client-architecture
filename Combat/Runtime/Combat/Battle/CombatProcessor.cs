using System;
using System.Collections.Generic;
using FixedMathSharp;
using HH.Combat.Actions;

namespace HH.Combat
{
    //@brief 전투원 하나의 전투 처리(편 구분 없음): 명령(평타, 스킬, 대시), 스스로 공격(노리기, 공격 시작), 지금 액션 재생, Hit 판정과 피해, 능력치, 버프, 쿨타임.
    //@note 엔진을 모른다. 클라와 서버가 같은 처리기를 같은 데이터, 같은 시드로 돌린다. 화면에는 사건(BattleEvents)으로만 알린다.
    //@note 플레이어와 적은 설정(CombatantSpec)만 다르다: 명령을 받는가, 스스로 공격하는가, 넉백, 피해 흔들림.
    //@note 틱 순서: 이동 판단(쫓아가기, 돌아가기, 도착) → 맞은 뒤 반응(노리기) → 시간(콤보 선입력, 버프, 쿨타임) → 이번 틱 명령 → 액션 한 틱(판정, 이동 효과) → 무적 → 스스로 공격.
    public sealed partial class CombatProcessor : ICombatant, IActionHitResolver
    {
        public void TickBattle()
        {
            if (_spec == null || _model == null)
                return;

            TickMovement();
            HandleHitTaken();
            if (_model.IsAlive == false)
            {
                _commands.Clear();
                return;
            }

            TickTimers();
            HandleCommands();
            TickAction();
            //@note 이 틱의 무적(스킬 무적 구간, 돌아가기)을 모델에 넣는다. 같은 틱에 뒤에 도는 판정이 이 값을 본다.
            _model.SetInvincible(IsSkillInvincible() == true || _model.IsReturning == true);
            TickAutoAttack();
        }

        public void OnHitTaken(in DamageEvent InHit)
        {
            if (_spec == null)
                return;

            if (_spec.CanBeKnockedBack == true && InHit.Knockback.IsZero() == false)
                _core.Events.Add(BattleEvent.Knockback(Id, InHit.Knockback));

            if (_model.IsAlive == false)
            {
                Die();
                return;
            }

            //@note 노리기는 자기 틱에 한다(지금은 공격자의 판정 도중이다).
            _isHitTaken = true;
            _lastAttackerId = InHit.AttackerId;
        }
        //@brief 체력 0. 하던 일과 쌓인 명령을 버린다.
        private void Die()
        {
            StopAction();
            _combo?.Cancel();
            _commands.Clear();
            State = ECombatState.Dead;
        }
    }
}