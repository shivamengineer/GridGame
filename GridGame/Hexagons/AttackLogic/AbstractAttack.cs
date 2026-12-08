using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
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
            SetTargets();
            foreach(var Attack in TargetTilesTiming) {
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
            List<(int, int)> FinishedAttackTiles = new List<(int, int)>();
            foreach(var tile in IncomingAttacks.Keys) {
                IncomingAttacks[tile] -= timeElapsed;
                if(IncomingAttacks[tile] <= 0) FinishedAttackTiles.Add(tile);
            }
            foreach(var tile in FinishedAttackTiles) {
                Attack(tile);
                FinishedAttackTiles.Remove(tile);
            }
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
