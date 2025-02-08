using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss
{
    public class Player : Entity
    {
        public bool attacking = false;
        public bool walking = false;

        private Vector2 _originChange;
        private Rectangle _sourceRectangle;
        private readonly Texture2D _lifelineTexture;

        public readonly int OriginalSpeed = 3;
        public int Speed;
        
        public Player()
            : base(4, 1, 0.1f)
        {
            Type = EntityType.Player;
            SpriteSheet = Globals.Content.Load<Texture2D>("playerSprites");
            _lifelineTexture = Globals.Content.Load<Texture2D>("LifelineBackground");
            Speed = OriginalSpeed;
            
            // TODO: Hier kann die Origin verschoben werden:
            // _originChange = new Vector2(SpriteSheet.Height / 2f, SpriteSheet.Height / 2f);
            _originChange = new Vector2(0, 0); // Erstmal noch nicht übernommen.

            Position = new Vector2(Globals.Graphics.PreferredBackBufferWidth / 2f - RectangleSize / 2f,
                Globals.Graphics.PreferredBackBufferHeight / 2f - RectangleSize / 2f);

            MaxLifePoints = 100 + Globals.Level * 25;
            LifePoints = MaxLifePoints;
            HealthBar = new StatusBar(200, 20);
        }

        public void PlayerInitialize()
        {
            Initialize();
            CurrentBbox = GetWorldBBox();
            Globals.TileManager.Register(this);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int columns = SpriteSheet.Width / FrameWidth;
            int row = CurrentFrame / columns;
            int column = CurrentFrame % columns;
            Globals.DrawDebugBox(CurrentBbox);
            // Hintergrund Leben
            Vector2 lifelinePosition = new Vector2(10, 10); // Position des Banners
            spriteBatch.Draw(_lifelineTexture, lifelinePosition, null, Color.White, 0, Vector2.Zero, 1, 0, 0.1f);

            HealthBar.Draw(LifePoints, MaxLifePoints, Color.LawnGreen, new (35, 50));
            
            // bereich f�r aktuellen Frame berechnen
            _sourceRectangle = new Rectangle(column * FrameWidth, row * FrameHeight, FrameWidth, FrameHeight);
            _originChange = new (_sourceRectangle.Width / 2f, _sourceRectangle.Height / 2f);
            // Set the player's initial position to the center of the screen
            Position = new Vector2(Globals.Graphics.GraphicsDevice.Viewport.Width / 2f, Globals.Graphics.GraphicsDevice.Viewport.Height / 2f);

            spriteBatch.Draw(SpriteSheet, Position, _sourceRectangle, Color.White, 0f, _originChange,
                             Scale, IsFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        public override void MoveBy(int dx, int dy)
        {
            Globals.World.Position.X += dx;
            Globals.World.Position.Y += dy;
            if (dx != 0) IsFacingLeft = dx < 0;
            CurrentBbox = GetWorldBBox();
        }

        public override Rectangle GetWorldBBox()
        {
            Rectangle r = new Rectangle((int)(Position.X + Globals.World.Position.X - FrameWidth * Scale / 2), (int)(Position.Y + Globals.World.Position.Y - FrameHeight * Scale / 2), FrameWidth * Scale, FrameHeight * Scale);
            r.Y += 6 * Scale; // Helmfeder weg
            r.Height -= 7 * Scale;
            return r;
        }
    }
}
