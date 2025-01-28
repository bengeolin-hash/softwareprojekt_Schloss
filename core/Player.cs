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
        
        public Player()
            : base(4, 1, 0.1f)
        {
            Type = EntityType.Player;
            SpriteSheet = Globals.Content.Load<Texture2D>("playerSprites");
            
            // TODO: Hier kann die Origin verschoben werden:
            // _originChange = new Vector2(SpriteSheet.Height / 2f, SpriteSheet.Height / 2f);
            _originChange = new Vector2(0, 0); // Erstmal noch nicht übernommen.

            Position = new Vector2(Globals.Graphics.PreferredBackBufferWidth / 2f - RectangleSize / 2f,
                Globals.Graphics.PreferredBackBufferHeight / 2f - RectangleSize / 2f);

            HealthBar = new StatusBar(100, 20);
        }

        public void PlayerInitialize()
        {
            Initialize();
            currentBbox = GetWorldBBox();
            Globals.TileManager.Register(this);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int columns = SpriteSheet.Width / FrameWidth;
            int row = CurrentFrame / columns;
            int column = CurrentFrame % columns;
            drawDebugBox();
            HealthBar.Draw(LifePoints, MaxLifePoints, Color.LawnGreen, new (30, 20));
            
            // bereich f�r aktuellen Frame berechnen
            sourceRectangle = new Rectangle(column * FrameWidth, row * FrameHeight, FrameWidth, FrameHeight);
            _originChange = new (sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);
            // Set the player's initial position to the center of the screen
            Position = new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width / 2f, Globals.Graphics.GraphicsDevice.Viewport.Height / 2f);

            spriteBatch.Draw(SpriteSheet, Position, sourceRectangle, Color.White, 0f, _originChange,
                             Scale, GoLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        public override void MoveBy(int dx, int dy)
        {
            Globals.World.position.X += dx;
            Globals.World.position.Y += dy;
            if (dx != 0) GoLeft = dx < 0;
            currentBbox = GetWorldBBox();
        }

        public override Rectangle GetWorldBBox()
        {
            Rectangle r = new Rectangle((int)(Position.X + Globals.World.position.X - FrameWidth * Scale / 2), (int)(Position.Y + Globals.World.position.Y - FrameHeight * Scale / 2), FrameWidth * Scale, FrameHeight * Scale);
            r.Y += 6 * Scale; // Helmfeder weg
            r.Height -= 7 * Scale;
            return r;
        }
    }
}
