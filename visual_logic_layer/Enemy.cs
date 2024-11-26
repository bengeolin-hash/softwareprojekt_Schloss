using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

/* all Coordinates are absolute Coordinates not World
 */

public class Enemy : Entity
{
    public Texture2D _enemySpriteSheet;
    // int _enemyType;
    private int framesPerX = 0;
    private int framesPerY = 0;

    public int lifePoints = 100;
    
    public bool dead = false;

    public Enemy(int frameColumns, int frameRows, ContentManager content,  GraphicsDeviceManager graphics, Rectangle roomArea):
        base( frameColumns, frameRows, content,graphics)
    {
        Type = EntityType.Enemy;
        SpriteSheet = content.Load<Texture2D>("enemySprites");

        // random x, y for enemy spawn
        Random rnd = new Random();
        int x = rnd.Next(roomArea.X, roomArea.Width / 2);
        if (x > (roomArea.X + roomArea.Width) / 4) x += roomArea.Width / 2;
        int y = rnd.Next(roomArea.Y, roomArea.Height);
        position = new Vector2(x, y);
        
        Initialize();
    }

    public void Update(GameTime gameTime, World world)
    {
        base.Update(gameTime);
        if (framesPerX-- < 0) {
            if (position.X < 375 + world.position.X) position.X += 1; else position.X -= 1;
            framesPerX = 2;
        }
        if (framesPerY-- < 0) {
            if (position.Y < 215 + world.position.Y) position.Y += 1; else position.Y -= 1;
            framesPerY = 2;
        }
    }
}