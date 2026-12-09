using GridGame.Hexagons;
using GridGame.Hexagons.AttackLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Commands.PlayerCommands.MovementCommands {
    public class FaceUpRightCommand : ICommand {

        private HexagonMap hexagonMap;

        public FaceUpRightCommand(HexagonMap hexagonMap) {
            this.hexagonMap = hexagonMap;
        }

        public void Execute() {
            hexagonMap.citizenManager.CurrentPlayer.attack.SetFacingDirection(FacingDirection.UP_RIGHT);
        }
    }
}
