using System;
using System.Collections.Generic;

namespace HH.Combat
{
    //@brief 전투원 목록과 틱 순서, 명령 대기열, 대상 찾기. 루트(클라, 서버)가 하나씩 가지고 같은 규칙으로 돈다.
    //@note 틱 순서 = 등록 순서. 같은 틱의 명령은 넣은 순서대로, 전투원 틱보다 먼저 들어간다.
    //@note 틱 도중 빠진 전투원은 자리를 비워 두고 틱이 끝난 뒤 정리한다(목록 순서가 틱 중에 바뀌지 않게).
    public sealed class CombatantRegistry
    {
        private readonly BattleCore _core = null;
        private readonly List<ICombatant> _combatants = new List<ICombatant>();
        private readonly List<CombatantModel> _models = new List<CombatantModel>();
        private readonly List<IEntityView> _views = new List<IEntityView>();
        private readonly List<BattleCommand> _commands = new List<BattleCommand>();
        private readonly List<BattleCommand> _dueCommands = new List<BattleCommand>();
        private int _nextId = 1;
        private bool _isTicking = false;
        private bool _hasRemoved = false;

        //@brief 지금까지 돈 틱 수. 다음 틱은 TickNumber + 1 이다.
        public long TickNumber { get; private set; } = 0;
        //@brief 전투원을 등록하고 모델을 만들어 넘긴다. 이미 있으면 그 모델을 돌려준다.
        public CombatantModel Register(ICombatant InCombatant, ECombatTeam InTeam, IEntityView InView)
        {
            var index = _combatants.IndexOf(InCombatant);
            if (index >= 0)
                return _models[index];

            var model = new CombatantModel(_nextId, InTeam);
            ++_nextId;
            _combatants.Add(InCombatant);
            _models.Add(model);
            _views.Add(InView);
            InCombatant.OnRegistered(model, _core);
            return model;
        }

        //@brief 명령을 넣는다. 다음 틱(TickNumber + 1)에 처리된다.
        public void Enqueue(in BattleCommand InCommand)
        {
            _commands.Add(InCommand.WithTick(TickNumber + 1));
        }

        //@brief 고정 틱 하나: 이번 틱 명령을 넣은 순서대로 전하고, 등록 순서대로 전투원 틱을 돈다.
        public void Tick()
        {
            ++TickNumber;
            _isTicking = true;

            DeliverCommands();

            // 틱 도중 새로 들어온 전투원은 다음 틱부터 돈다.
            for (int i = 0, count = _combatants.Count; i < count; ++i)
                _combatants[i]?.TickBattle();

            _isTicking = false;
            if (_hasRemoved == true)
                RemoveEmptySlots();
        }

        //@brief 번호로 화면을 찾는다. 화면 없이 등록했으면 false.
        public bool TryGetView(int InId, out IEntityView OutView)
        {
            var index = IndexOf(InId);
            OutView = index >= 0 ? _views[index] : null;
            return OutView != null;
        }

        private void DeliverCommands()
        {
            if (_commands.Count == 0)
                return;

            _dueCommands.Clear();
            for (int i = _commands.Count - 1; i >= 0; --i)
            {
                if (_commands[i].Tick > TickNumber)
                    continue;

                _dueCommands.Add(_commands[i]);
                _commands.RemoveAt(i);
            }

            // 뒤에서부터 모았으므로 넣은 순서로 되돌려 전한다.
            for (int i = _dueCommands.Count - 1; i >= 0; --i)
            {
                var command = _dueCommands[i];
                var index = IndexOf(command.CombatantId);
                if (index >= 0)
                    _combatants[index].HandleCommand(command);
            }
        }
    }
}
