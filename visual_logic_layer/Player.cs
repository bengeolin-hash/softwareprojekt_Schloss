using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Schloss.logic_layer;

namespace Schloss
{
    public class Player : Entity
    {
        public bool attacking = false;
        public bool walking = false;
        public Player(int frameColumns, int frameRows, ContentManager content, GraphicsDeviceManager graphics) : base(frameColumns,
            frameRows, content, graphics, 0.1f)
        {
            Type = EntityType.Player;
            SpriteSheet = Content.Load<Texture2D>("playerSprites");

            // Set the player's initial position to the center of the screen
            position = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2,
                _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2);

            Initialize();
        }

        public override void moveBy(int dx, int dy, World world)
        {
            world.position.X += dx;
            world.position.Y += dy;
            if (dx != 0) goLeft = dx < 0;
        }

        public override Rectangle getWorldBBox(World world)
        {
            return new Rectangle((int)(position.X + world.position.X), (int)(position.Y + world.position.Y), frameWidth * scale, frameHeight * scale);
        }
    }
}
