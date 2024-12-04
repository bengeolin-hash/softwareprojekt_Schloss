using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss.visual_logic_layer
{
    public class Trude : TrudeElternklasse
    {
        public bool attacking = false;
        public bool walking = false;
        public Trude(int frameColumns, int frameRows, ContentManager content, GraphicsDeviceManager graphics) : base(frameColumns,
            frameRows, content, graphics)
        {
            Type = EntityType.Trude;
            SpriteSheet = Content.Load<Texture2D>("trudeSprites");
            
            position = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2,
                _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2);
            
            Initialize();
        }
    }
}
