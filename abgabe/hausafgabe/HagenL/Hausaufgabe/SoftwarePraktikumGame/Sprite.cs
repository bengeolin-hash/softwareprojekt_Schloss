// Sprite hinzufügen

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SoftwarePraktikumGame
{
    internal class Sprite
    {
        public Texture2D texture;
        public Vector2 position;
        public Rectangle rectangle;
        public int width;
        public int height;

        public Sprite(Texture2D texture, Vector2 position, Rectangle rectangle, int width, int height)
        {
            this.texture = texture;
            this.position = position;
            this.rectangle = rectangle;
            this.width = width;
            this.height = height;
        }
    }
}

