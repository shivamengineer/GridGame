using GridGame.Hexagons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Commands.AttackCommands {
    public class AttackCommand : ICommand {

        private HexagonMap hexagonMap;

        public AttackCommand(HexagonMap hexagonMap) {
            this.hexagonMap = hexagonMap;
        }

        public void Execute() {
            hexagonMap.citizenManager.Attack();
        }

    }
}
