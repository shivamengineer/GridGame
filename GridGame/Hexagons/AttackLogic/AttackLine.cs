using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Hexagons.AttackLogic {
    public class AttackLine : AbstractAttack {

        private Dictionary<(int, int), int> AttackDamages;
        private int range;
        private int damage;
        private float delay;

        public AttackLine(int range, int damage, float delay) {
            this.range = range;
            this.damage = damage;
            this.delay = delay;
            AttackDamages = new Dictionary<(int, int), int>();
            Initialize();
            SetTargets();
        } 

        public override void SetTargetsUp() {
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((0, -i), delay);
            }
        }

        public override void SetTargetsUpRight() {
            //(0, 0), (1, -1), (2, -2)
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((i, -i), delay);
            }
        }

        public override void SetTargetsDownRight() {
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((i, 0), delay);
            }
        }

        public override void SetTargetsDown() {
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((0, i), delay);
            }
        }

        public override void SetTargetsDownLeft() {
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((-i, i), delay);
            }
        }

        public override void SetTargetsUpLeft() {
            for(int i = 1; i < range + 1; i++) {
                TargetTilesTiming.Add((-i, 0), delay);
            }
        }

        public override void Attack((int, int) Target) {
            (int, int) TargetPos = (Pos.Item1 + Target.Item1, Pos.Item2 + Target.Item2);

        }

    }
}
