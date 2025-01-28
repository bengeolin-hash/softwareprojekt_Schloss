using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss
{
    public class Player : Entity
    {
        public bool attacking = false;
        public bool walking = false;

        private Vector2 _originChange;
        private Rectangle sourceRectangle;
        public float Speed { get; set; } = 1f;
        
        public Player()
            : base(4, 1, 0.1f)
        {
            Type = EntityType.Player;
            SpriteSheet = Globals.Content.Load<Texture2D>("playerSprites");
            
            // TODO: Hier kann die Origin verschoben werden:
            // _originChange = new Vector2(SpriteSheet.Height / 2f, SpriteSheet.Height / 2f);
            _originChange = new Vector2(0, 0); // Erstmal noch nicht übernommen.

            position = new Vector2(Globals.Graphics.PreferredBackBufferWidth / 2f - RectangleSize / 2f,
                Globals.Graphics.PreferredBackBufferHeight / 2f - RectangleSize / 2f);

            healthBar = new StatusBar(100, 20);
        }

        public void PlayerInitialize()
        {
            Initialize();
            currentBbox = getWorldBBox();
            Globals.TileManager.Register(this);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int columns = SpriteSheet.Width / frameWidth;
            int row = currentFrame / columns;
            int column = currentFrame % columns;
            drawDebugBox();
            healthBar.Draw(lifePoints, maxLifePoints, Color.LawnGreen, new (30, 20));
            
            // bereich f�r aktuellen Frame berechnen
            sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
            _originChange = new (sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);
            // Set the player's initial position to the center of the screen
            position = new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width / 2f, Globals.Graphics.GraphicsDevice.Viewport.Height / 2f);

            spriteBatch.Draw(SpriteSheet, position, sourceRectangle, Color.White, 0f, _originChange,
                             scale, goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        public override void moveBy(int dx, int dy)
        {
            Globals.World.position.X += dx;
            Globals.World.position.Y += dy;
            if (dx != 0) goLeft = dx < 0;
            currentBbox = getWorldBBox();
        }

        public override Rectangle getWorldBBox()
        {
            Rectangle r = new Rectangle((int)(position.X + Globals.World.position.X - frameWidth * scale / 2), (int)(position.Y + Globals.World.position.Y - frameHeight * scale / 2), frameWidth * scale, frameHeight * scale);
            r.Y += 6 * scale; // Helmfeder weg
            r.Height -= 7 * scale;
            return r;
        }
    }
}
