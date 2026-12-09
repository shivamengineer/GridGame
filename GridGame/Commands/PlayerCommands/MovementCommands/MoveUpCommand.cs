using GridGame.Hexagons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Commands.PlayerCommands.MovementCommands {
    public class MoveUpCommand : ICommand {

        private HexagonMap hexagonMap;

        public MoveUpCommand(HexagonMap hexagonMap) {
            this.hexagonMap = hexagonMap;
        }

        public void Execute() {
            hexagonMap.citizenManager.CurrentPlayer.movement.MoveUp();
        }

    }
}
