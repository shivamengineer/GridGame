using GridGame.TextureLoading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridGame.Hexagons.AttackLogic {
    public interface IAttack {

        public void SetTexture(ContentLoader Content);
        public void SetFacingDirection(FacingDirection direction);
        public void BeginAttack();
        public void Update(GameTime gameTime);
        public void Draw(SpriteBatch spriteBatch, HexagonMath hexMath);

    }
}
