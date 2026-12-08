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

        public (int, int) Pos { get; protected set; }
        public FacingDirection Direction { get; protected set; }
        public Dictionary<(int, int), float> TargetTilesTiming { get; protected set; }
        public float cooldown { get; protected set; }
        public Dictionary<(int, int), float> IncomingAttacks { get; protected set; }

        public void Initialize() {
            TargetTilesTiming = new Dictionary<(int, int), float>();
            IncomingAttacks = new Dictionary<(int, int), float>();
        }

        public void BeginAttack() {
            if(IncomingAttacks.Count > 0) return;
            SetTargets();
            foreach(var Attack in TargetTilesTiming) {
                Debug.WriteLine("ATTACKING " + Attack.Key + " IN " + Attack.Value + "S");
                IncomingAttacks.Add(Attack.Key, Attack.Value);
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
                Debug.WriteLine("HITTING TILE " + tile.ToString());
                Attack(tile);
                IncomingAttacks.Remove(tile);
            }
        }

        public void Draw(SpriteBatch spriteBatch) {
            //
        }

        public abstract void Attack((int, int) Target);

        public abstract void SetTargetsUp();
        public abstract void SetTargetsUpRight();
        public abstract void SetTargetsDownRight();
        public abstract void SetTargetsDown();
        public abstract void SetTargetsDownLeft();
        public abstract void SetTargetsUpLeft();

    }
}
