using GridGame.Hexagons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Commands.PlayerMovementCommands.ManageCitizensCommands {
    public class SwitchPlayerRightCommand : ICommand {

        private HexagonMap hexagonMap;

        public SwitchPlayerRightCommand(HexagonMap hexagonMap) {
            this.hexagonMap = hexagonMap;
        }

        public void Execute() {
            hexagonMap.citizenManager.ChangeCitizenRight();
        }

    }
}
