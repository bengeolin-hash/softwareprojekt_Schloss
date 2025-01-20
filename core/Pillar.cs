using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Schloss;

public class Pillar: Collidable
{
    private Texture2D texture;
    private Vector2 position;
    private Random random;
    private int screenWidth;
    private int screenHeight;

    public Pillar(Texture2D texture, Vector2 position, int screenWidth, int screenHeight)
    {
        this.texture = texture;
        this.position = position;
        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
        random = new Random();
    }

    public void RandomizePosition()
    {
        int x = random.Next(0, screenWidth - texture.Width);
        int y = random.Next(0, screenHeight - texture.Height);
        position = new Vector2(x, y);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(texture, position, Color.White);
    }
    
}