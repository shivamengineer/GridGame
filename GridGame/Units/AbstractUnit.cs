using GridGame.Constants;
using GridGame.Constants.Resources;
using GridGame.GameManagers;
using GridGame.Hexagons;
using GridGame.Hexagons.AttackLogic;
using GridGame.TextureLoading;
using GridGame.TextureLoading.TextureEnums;
using GridGame.Tiles.Terrain;
using GridGame.Units.UnitComponents;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Units {
    public abstract class AbstractUnit : IUnit {

        public Texture2D texture;
        public Texture2D infectedTexture;

        public Transform transform;
        public Movement movement;
        public Builder builder;

        public IAttack attack;

        public Vector2 origin;
        public HexagonMap hexagonMap;

        public (int, int) GetCoords() {
            return transform.Coords;
        }

        public void SetTexture(ContentLoader Content) {
            texture = Content.GetTexture(TextureNames.BLANK_RECTANGLE);
            Texture2D BorderTexture = Content.GetTexture(TextureNames.BLANK_HEXAGON_BORDER);
            origin = new Vector2(BorderTexture.Width, BorderTexture.Height);
            transform.SetOrigin(origin);
            attack.SetTexture(Content);
        }

        public void SetActive(bool active) {
            transform.active = active;
        }

        public abstract void Attack();

        public abstract void Update(GameTime gameTime);

        public abstract void Draw(SpriteBatch spriteBatch, HexagonMath hexMath); 

    }
}
