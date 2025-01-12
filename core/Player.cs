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
        public Player(ContentManager content, GraphicsDeviceManager graphics)
            : base(4, 1, content, graphics, 0.1f)
        {
            Type = EntityType.Player;
            SpriteSheet = Content.Load<Texture2D>("playerSprites");

            // Set the player's initial position to the center of the screen
            position = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2,
                _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2);

            Initialize();
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
        {
            int columns = SpriteSheet.Width / frameWidth;
            int row = currentFrame / columns;
            int column = currentFrame % columns;
            drawDebugBox(worldPosition, spriteBatch);
            // bereich f�r aktuellen Frame berechnen
            Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
            spriteBatch.Draw(SpriteSheet, position, sourceRectangle, Color.White, 0f, Vector2.Zero,
                             scale, goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        }

        public override void moveBy(int dx, int dy, World world)
        {
            world.position.X += dx;
            world.position.Y += dy;
            if (dx != 0) goLeft = dx < 0;
            currentBbox = getWorldBBox(world);
        }

        public override Rectangle getWorldBBox(World world)
        {
            Rectangle r = new Rectangle((int)(position.X + world.position.X), (int)(position.Y + world.position.Y), frameWidth * scale, frameHeight * scale);
            r.Y += 6 * scale; // Helmfeder weg
            r.Height -= 7 * scale;
            return r;
        }
    }
}
