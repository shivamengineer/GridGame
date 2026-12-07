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
            foreach(var Attack in TargetTilesTiming) {
                IncomingAttacks.Add(Attack.Key, Attack.Value);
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

    }
}
