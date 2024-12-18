using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss
{
    public class Player : Entity
    {
        public bool attacking = false;
        public float lastAttack = 0f;
        public float lastSpell = 0f;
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
    }
}
