using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Hexagons.AttackLogic {
    public class AttackLine : AbstractAttack {

        private Dictionary<(int, int), int> AttackDamages;

        public AttackLine(int start, int range) {
            Initialize();
            AttackDamages = new Dictionary<(int, int), int>();
        } 
        
        public override void Attack((int, int) Target) {
            (int, int) TargetPos = (Pos.Item1 + Target.Item1, Pos.Item2 + Target.Item2);

        }

    }
}
