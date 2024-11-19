using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;

public class Enemy : Player
{
    private Vector2 _enemyPosition;
    // int _enemyType;

    public Enemy(Texture2D spriteSheet, int frameColumns, int frameRows):
        base(spriteSheet, frameColumns, frameRows)
    {
        Random rnd = new Random();
        int x = rnd.Next(-150, 300);
        if (x < 0) x -= 50; else x += 50;
        int y = rnd.Next(-120, 240);
        if (y < 0) y -= 50; else y += 50;
        _enemyPosition = new Vector2(x, y);
    }

    public void DrawE(SpriteBatch spriteBatch, Vector2 position) {
        Draw(spriteBatch, position + _enemyPosition);
    }
}

public class Chest
{

}

public class Room
{
    //Vector2 roomSize; // copy from LevelScene
    private  List<Enemy> _enemies; // list of all enemy objects
    private Chest _chest;
    // public Vector2 _playerPosition oder World;

    public Room(int enemyCount, Texture2D enemySpriteSheet)
    {
        _enemies = new List<Enemy>(enemyCount); // number of enemies
        for (int i = 0; i < enemyCount; i++) { _enemies.Add(new Enemy(enemySpriteSheet, 4, 1)); }  // arguments for enemy: position, texture, type
        _chest = new Chest();   // position and loot of chest as arguments
                                // PlayerPosition;

        System.Diagnostics.Debug.WriteLine(enemySpriteSheet);

    }

    public void Update(GameTime gameTime) {
        for (int i = 0; i < _enemies.Count; i++) { 
            _enemies[i].Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position, Vector2 world) {
        for (int i = 0; i < _enemies.Count; i++) {
            _enemies[i].DrawE(spriteBatch, position - world);
        }

    }
}
