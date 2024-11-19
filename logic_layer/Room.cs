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

public class Room
{
    Vector2 roomSize; // copy from LevelScene
    public List<Enemy> _enemies; // list of all enemy objects
    public Chest _chest;
    // public Vector2 _playerPosition oder World;

    public Room(int enemyCount)
    {
        _enemies = new List<Enemy>(enemyCount); // number of enemies
        // for (int i = 0; i < enemyCount; i++) { _enemies.Add(new Enemy(); }  // arguments for enemy: position, texture, type
        _chest = new Chest();   // position and loot of chest as arguments
        // PlayerPosition;
    }

    public void update() { }

    public void draw() { }
}

public class Enemy
{

}
