using GridGame.Constants;
using GridGame.Constants.Colors;
using GridGame.Constants.Controller;
using GridGame.Constants.Resources;
using GridGame.Hexagons;
using GridGame.Hexagons.AttackLogic;
using GridGame.Units.UnitComponents;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.Direct3D9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Units.UnitClasses {
    public class Citizen : AbstractUnit {

        private UnitColor unitColor;

        public Citizen((int, int) pos, HexagonMap hexagonMap, ConstantsController Constants) {
            this.hexagonMap = hexagonMap;

            unitColor = new UnitColor(Constants);
            transform = new Transform(pos, Constants);
            movement = new Movement(hexagonMap, transform, Constants);
            builder = new Builder(hexagonMap, transform, Constants);

            attack = new AttackLine(4, 10, 3f, Constants, this);
        }

        public override void Attack() {
            attack.BeginAttack();
        }

        public override void Update(GameTime gameTime) {
            if(transform.moving) {
                movement.UpdatePos(gameTime);
            } else {
                builder.WorkAtBuilding(gameTime);
            }
            attack.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch, HexagonMath hexMath) {
            if(transform.moving) DrawMoving(spriteBatch, hexMath);
            else DrawStationary(spriteBatch, hexMath);

            attack.Draw(spriteBatch, hexMath);
        }

        private void DrawMoving(SpriteBatch spriteBatch, HexagonMath hexMath) {
            Vector2 posBefore = hexMath.HexToPixel(transform.Coords);
            Vector2 targetPos = hexMath.HexToPixel(transform.TargetCoords);

            Vector2 position = Vector2.Lerp(posBefore, targetPos, movement.progress);
            transform.SetDestRectDimensions(position, hexMath);

            DrawCitizen(spriteBatch);
        }

        private void DrawStationary(SpriteBatch spriteBatch, HexagonMath hexMath) {
            Vector2 position = hexMath.HexToPixel(transform.Coords);
            transform.SetDestRectDimensions(position, hexMath);

            DrawCitizen(spriteBatch);
        }

        private void DrawCitizen(SpriteBatch spriteBatch) {
            DrawCitizenBase(spriteBatch);
        }

        private void DrawCitizenBase(SpriteBatch spriteBatch) {
            if(transform.active) spriteBatch.Draw(texture, transform.destRect, unitColor.Active);
            else spriteBatch.Draw(texture, transform.destRect, unitColor.Inactive);
        }

    }
}
