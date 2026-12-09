using GridGame.Commands.AttackCommands;
using GridGame.Commands.CameraCommands;
using GridGame.Commands.DebugCommands;
using GridGame.Commands.OptionsCommands;
using GridGame.Commands.PlayerCommands.MovementCommands;
using GridGame.Commands.TechTreeCommands;
using GridGame.Constants.Controller;
using GridGame.Constants.Controller.ConstantsClasses;
using GridGame.Constants.Controller.ConstantsEnums;
using GridGame.Constants.Interface;
using GridGame.GameManagers;
using GridGame.Hexagons;
using GridGame.TechTree;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Controllers.KeyboardClasses {
    public static class KeyboardBindings {

        public static void InitializeBindings(KeyboardController keyboardController, HexagonMap hexagonMap) {
            keyboardController.AddOnPressBinding(Keys.Q, new MoveUpLeftCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.W, new MoveUpCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.E, new MoveUpRightCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.A, new MoveDownLeftCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.S, new MoveDownCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.D, new MoveDownRightCommand(hexagonMap));

            keyboardController.AddOnPressBinding(Keys.Y, new FaceUpLeftCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.U, new FaceUpCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.I, new FaceUpRightCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.H, new FaceDownLeftCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.J, new FaceDownCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.K, new FaceDownRightCommand(hexagonMap));

            /*keyboardController.AddOnPressBinding(Keys.K, new SwitchPlayerRightCommand(hexagonMap));
            keyboardController.AddOnPressBinding(Keys.J, new SwitchPlayerLeftCommand(hexagonMap));

            keyboardController.AddOnPressBinding(Keys.T, new AddCitizenCommand(hexagonMap));*/

            keyboardController.AddHeldBinding(Keys.Left, new MoveCameraLeftCommand(hexagonMap));
            keyboardController.AddHeldBinding(Keys.Right, new MoveCameraRightCommand(hexagonMap));
            keyboardController.AddHeldBinding(Keys.Up, new MoveCameraUpCommand(hexagonMap));
            keyboardController.AddHeldBinding(Keys.Down, new MoveCameraDownCommand(hexagonMap));

            keyboardController.AddHeldBinding(Keys.P, new ZoomInCommand(hexagonMap));
            keyboardController.AddHeldBinding(Keys.O, new ZoomOutCommand(hexagonMap));

            keyboardController.AddOnPressBinding(Keys.Space, new CenterCameraCommand(hexagonMap));

            keyboardController.AddOnPressBinding(Keys.G, new AttackCommand(hexagonMap));
        }

        public static void InitializeMenuBindings(KeyboardController keyboardController, GameManager gameManager) {
            TechnologyController techController = gameManager.displayManager.technologyController;

            keyboardController.AddOnPressBinding(Keys.B, new PauseCommand(gameManager));
            keyboardController.AddOnPressBinding(Keys.N, new OpenDebugCommand(gameManager));
        }

        public static void InitializeDebugBindings(KeyboardController keyboardController, GameManager gameManager) {
            ConstantsInterfaceController interfaceController = gameManager.displayManager.interfaceController;
            ConstantsController Constants = gameManager.Constants;

            keyboardController.AddOnPressBinding(Keys.Right, new SwitchPageRightCommand(interfaceController));
            keyboardController.AddOnPressBinding(Keys.Left, new SwitchPageLeftCommand(interfaceController));

            keyboardController.AddHeldBinding(Keys.Up, new DebugScrollUpCommand(interfaceController, Constants));
            keyboardController.AddHeldBinding(Keys.Down, new DebugScrollDownCommand(interfaceController, Constants));
        }

        public static void InitializeTypingBindings(KeyboardController keyboardController, GameManager gameManager) {
            ConstantsInterfaceController interfaceController = gameManager.displayManager.interfaceController;

            keyboardController.AddOnPressBinding(Keys.A, new TypeCommand(interfaceController, 'A'));
            keyboardController.AddOnPressBinding(Keys.B, new TypeCommand(interfaceController, 'B'));
            keyboardController.AddOnPressBinding(Keys.C, new TypeCommand(interfaceController, 'C'));
            keyboardController.AddOnPressBinding(Keys.D, new TypeCommand(interfaceController, 'D'));
            keyboardController.AddOnPressBinding(Keys.E, new TypeCommand(interfaceController, 'E'));
            keyboardController.AddOnPressBinding(Keys.F, new TypeCommand(interfaceController, 'F'));
            keyboardController.AddOnPressBinding(Keys.G, new TypeCommand(interfaceController, 'G'));
            keyboardController.AddOnPressBinding(Keys.H, new TypeCommand(interfaceController, 'H'));
            keyboardController.AddOnPressBinding(Keys.I, new TypeCommand(interfaceController, 'I'));
            keyboardController.AddOnPressBinding(Keys.J, new TypeCommand(interfaceController, 'J'));
            keyboardController.AddOnPressBinding(Keys.K, new TypeCommand(interfaceController, 'K'));
            keyboardController.AddOnPressBinding(Keys.L, new TypeCommand(interfaceController, 'L'));
            keyboardController.AddOnPressBinding(Keys.M, new TypeCommand(interfaceController, 'M'));
            keyboardController.AddOnPressBinding(Keys.N, new TypeCommand(interfaceController, 'N'));
            keyboardController.AddOnPressBinding(Keys.O, new TypeCommand(interfaceController, 'O'));
            keyboardController.AddOnPressBinding(Keys.P, new TypeCommand(interfaceController, 'P'));
            keyboardController.AddOnPressBinding(Keys.Q, new TypeCommand(interfaceController, 'Q'));
            keyboardController.AddOnPressBinding(Keys.R, new TypeCommand(interfaceController, 'R'));
            keyboardController.AddOnPressBinding(Keys.S, new TypeCommand(interfaceController, 'S'));
            keyboardController.AddOnPressBinding(Keys.T, new TypeCommand(interfaceController, 'T'));
            keyboardController.AddOnPressBinding(Keys.U, new TypeCommand(interfaceController, 'U'));
            keyboardController.AddOnPressBinding(Keys.V, new TypeCommand(interfaceController, 'V'));
            keyboardController.AddOnPressBinding(Keys.W, new TypeCommand(interfaceController, 'W'));
            keyboardController.AddOnPressBinding(Keys.X, new TypeCommand(interfaceController, 'X'));
            keyboardController.AddOnPressBinding(Keys.Y, new TypeCommand(interfaceController, 'Y'));
            keyboardController.AddOnPressBinding(Keys.Z, new TypeCommand(interfaceController, 'Z'));

            keyboardController.AddOnPressBinding(Keys.D0, new TypeCommand(interfaceController, '0'));
            keyboardController.AddOnPressBinding(Keys.D1, new TypeCommand(interfaceController, '1'));
            keyboardController.AddOnPressBinding(Keys.D2, new TypeCommand(interfaceController, '2'));
            keyboardController.AddOnPressBinding(Keys.D3, new TypeCommand(interfaceController, '3'));
            keyboardController.AddOnPressBinding(Keys.D4, new TypeCommand(interfaceController, '4'));
            keyboardController.AddOnPressBinding(Keys.D5, new TypeCommand(interfaceController, '5'));
            keyboardController.AddOnPressBinding(Keys.D6, new TypeCommand(interfaceController, '6'));
            keyboardController.AddOnPressBinding(Keys.D7, new TypeCommand(interfaceController, '7'));
            keyboardController.AddOnPressBinding(Keys.D8, new TypeCommand(interfaceController, '8'));
            keyboardController.AddOnPressBinding(Keys.D9, new TypeCommand(interfaceController, '9'));

            keyboardController.AddOnPressBinding(Keys.OemSemicolon, new TypeCommand(interfaceController, ':'));
            keyboardController.AddOnPressBinding(Keys.OemComma, new TypeCommand(interfaceController, ','));
            keyboardController.AddOnPressBinding(Keys.OemPeriod, new TypeCommand(interfaceController, '.'));
            keyboardController.AddOnPressBinding(Keys.Space, new TypeCommand(interfaceController, ' '));
            keyboardController.AddOnPressBinding(Keys.OemOpenBrackets, new TypeCommand(interfaceController, '{'));
            keyboardController.AddOnPressBinding(Keys.OemCloseBrackets, new TypeCommand(interfaceController, '}'));

            keyboardController.AddOnPressBinding(Keys.Back, new DeleteLetterCommand(interfaceController));
            keyboardController.AddOnPressBinding(Keys.Enter, new StopTypingCommand(interfaceController));
        }

    }
}
