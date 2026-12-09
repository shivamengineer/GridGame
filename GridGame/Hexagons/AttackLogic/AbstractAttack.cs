using GridGame.Constants.Controller;
using GridGame.Constants.Controller.ConstantsEnums;
using GridGame.TextureLoading;
using GridGame.TextureLoading.TextureEnums;
using GridGame.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Hexagons.AttackLogic {
    public abstract class AbstractAttack : IAttack {

        public IUnit Player;
        public FacingDirection Direction;
        public Dictionary<(int, int), float> TargetTilesTiming;
        public float cooldown;
        public Dictionary<(int, int), float> IncomingAttacks;
        public Dictionary<(int, int), float> IncomingAttackTotalTime;

        public ConstantsController Constants;
        private Dictionary<ConstUserInterface, int> UIInts;
        public Rectangle attackRect;
        public Vector2 Origin;

        public Texture2D texture;

        public void Initialize() {
            TargetTilesTiming = new Dictionary<(int, int), float>();
            IncomingAttacks = new Dictionary<(int, int), float>();
            IncomingAttackTotalTime = new Dictionary<(int, int), float>();
        }

        public void SetTexture(ContentLoader Content) {
            texture = Content.GetTexture(TextureNames.BLANK_CIRCLE);
            Texture2D BorderTexture = Content.GetTexture(TextureNames.BLANK_CIRCLE_BORDER);
            Origin = new Vector2(BorderTexture.Width, BorderTexture.Height);
        }

        public void SetFacingDirection(FacingDirection direction) {
            Direction = direction;
        }

        public void SetContent(ConstantsController Constants) {
            this.Constants = Constants;
            UIInts = Constants.GetUIInts();
            attackRect = new Rectangle(0, 0, UIInts[ConstUserInterface.AttackRectWidth], UIInts[ConstUserInterface.AttackRectHeight]);
        }

        public void BeginAttack() {
            if(IncomingAttacks.Count > 0) return;
            SetTargets();
            (int, int) Pos = Player.GetCoords();
            foreach(var Attack in TargetTilesTiming) {
                (int, int) Target = (Attack.Key.Item1 + Pos.Item1, Attack.Key.Item2 + Pos.Item2);
                IncomingAttacks.Add(Target, Attack.Value);
                IncomingAttackTotalTime.Add(Target, Attack.Value);
            }
        }

        public void SetTargets() {
            TargetTilesTiming.Clear();
            switch(Direction) {
                case FacingDirection.UP:
                    SetTargetsUp();
                    break;
                case FacingDirection.UP_RIGHT:
                    SetTargetsUpRight();
                    break;
                case FacingDirection.DOWN_RIGHT:
                    SetTargetsDownRight();
                    break;
                case FacingDirection.DOWN:
                    SetTargetsDown();
                    break;
                case FacingDirection.DOWN_LEFT:
                    SetTargetsDownLeft();
                    break;
                case FacingDirection.UP_LEFT:
                    SetTargetsUpLeft();
                    break;
                default:
                    break;
            }
        }

        public void Update(GameTime gameTime) {
            float timeElapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Stack<(int, int)> FinishedAttackTiles = new Stack<(int, int)>();
            foreach(var tile in IncomingAttacks.Keys) {
                IncomingAttacks[tile] -= timeElapsed;
                if(IncomingAttacks[tile] <= 0) FinishedAttackTiles.Push(tile);
            }
            while(FinishedAttackTiles.Count > 0) {
                (int, int) tile = FinishedAttackTiles.Pop();
                Attack(tile);
                IncomingAttacks.Remove(tile);
                IncomingAttackTotalTime.Remove(tile);
            }
        }

        public void Draw(SpriteBatch spriteBatch, HexagonMath hexMath) {
            foreach(var Attack in IncomingAttacks) {
                Vector2 position = hexMath.HexToPixel(Attack.Key);
                float time = IncomingAttackTotalTime[Attack.Key];

                float scale = (time - Attack.Value) / time;
                Rectangle destRect = GetAttackRect(position, hexMath, scale);
                spriteBatch.Draw(texture, destRect, Color.Red);
            }
        }

        public abstract void Attack((int, int) Target);

        public abstract void SetTargetsUp();
        public abstract void SetTargetsUpRight();
        public abstract void SetTargetsDownRight();
        public abstract void SetTargetsDown();
        public abstract void SetTargetsDownLeft();
        public abstract void SetTargetsUpLeft();

        private Rectangle GetAttackRect(Vector2 pos, HexagonMath hexMath, float attackScale) {
            float scale = hexMath.GetScale();

            int width = (int)(UIInts[ConstUserInterface.AttackRectWidth] * scale * attackScale);
            int height = (int)(UIInts[ConstUserInterface.AttackRectHeight] * scale * attackScale);

            float centerX = ((Origin.X * scale) / 2f) - (attackRect.Width / 2);
            float centerY = ((Origin.Y * scale) / 2f) - (attackRect.Height / 2);

            int x = (int)(pos.X + centerX);
            int y = (int)(pos.Y + centerY);

            return new Rectangle(x, y, width, height);
        }

    }
}
