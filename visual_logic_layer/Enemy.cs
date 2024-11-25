using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Enemy : Entity
{
    public Vector2 _enemyPosition;
    public Texture2D _enemySpriteSheet;
    // int _enemyType;

    public Enemy(int frameColumns, int frameRows, ContentManager content,  GraphicsDeviceManager graphics):
        base( frameColumns, frameRows, content,graphics)
    {
        Type = EntityType.Enemy;
        SpriteSheet = Content.Load<Texture2D>("enemySprites");

        
        Random rnd = new Random();
        int x = rnd.Next(-150, 300);
        if (x < 0) x -= 50; else x += 50;
        int y = rnd.Next(-120, 240);
        if (y < 0) y -= 50; else y += 50;
        position = new Vector2(x, y);
        
        Initialize();
    }
}