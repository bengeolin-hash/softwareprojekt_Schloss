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

        public void moveIfPossible(int dx, int dy, World world, TileManager tileManager)
        {
            Rectangle r = getBoundingBox();
            // transfer player rectangle from absolut to world Coordinates and move it by intended movement
            r.Offset(world.position.X, world.position.Y);
            Rectangle rNew = r; // value copy
            rNew.Offset(dx, dy);
            if (tileManager.checkCollision(rNew, this)) return;
            world.position.X += dx;
            world.position.Y += dy;
            if (dx != 0) goLeft = dx < 0;
            if (tileManager.NeedRegister(r, rNew) || (dx == 0 && dy == 0))
            {
                tileManager.Unregister(this);
                tileManager.Register(rNew, this);
            }
            currentBbox = rNew;
        }
    }
}
