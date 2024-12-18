using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;
/*
     * Door ist eine kleine Klasse f�r die LevelScene und die RoomScene und representiert eine T�r.
     * Wenn sich der Player in der N�he einer T�r befindet, kann mit 'space' von level zu room und zur�ck gewechselt werden.
     * Alle Koordinaten sind im World-Koordinatenraum.
     */

public class Door
{
    
    public Vector2 position;
    private Texture2D _doorTexture;
    private const int _scale = 5;

    // rooms differ in these
    public List<int> army;
    public Vector2 chestPosition;
    public Vector4 chestLoot;
<<<<<<< HEAD
    public int level;
=======
    
    // säulen in diesem raum
    private Random _random = new Random();
    // bilder
    private Texture2D _columnPicture;
    // position of the cols, scalable not used rigth now
    private List<Vector2> _columnPositionsScalable = new List<Vector2>
    {
        new Vector2(0.1f, 0.1f),
        new Vector2(0.1f, 0.9f),
        new Vector2(0.9f, 0.1f),
        new Vector2(0.9f, 0.9f)
    };  

    private List<Vector2> _columnPositions = new List<Vector2>
    {
        new Vector2(120, 140),
        new Vector2(750, 450),
        new Vector2(750, 140),
        new Vector2(120, 450)
    };
>>>>>>> 433520dddacb244bb232fb14d8daef9e23c2b73d

    public Door(ContentManager content, Vector2 pos)
    {
        _doorTexture = content.Load<Texture2D>("door");
        position = pos;
        InitializeColumn();
        _columnPicture = content.Load<Texture2D>("chestOpened");
    }

    // return position and size of Door as Rectancle 
    public Rectangle getBoundingBox()
    {
        return new Rectangle((int)position.X, (int)position.Y, _doorTexture.Width * _scale, _doorTexture.Height * _scale);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        spriteBatch.Draw(_doorTexture,
                position - worldPosition,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                _scale,
                SpriteEffects.None,
                0f);
    }
    private void InitializeColumn()
    {
        for (int i = 0; i < _columnPositions.Count; i++)
        {
            if (_random.Next(0, 2) == 0) // 50% probability
            {
                _columnPositions[i] = Vector2.Zero; // Assign Vector2.Zero with 50% perc
            }

            Console.WriteLine(_columnPositions[i]);
        }

    }

    public void DrawColumns(SpriteBatch spriteBatch, Vector2 _worldPosition)
    {
        foreach (var column in _columnPositions)
        {
            if (column != Vector2.Zero)
            {
                //scalable, not used rigth now:
                //Vector2 position = new Vector2(
                //    (float)(column.X * _background.Width * _scale),
                //    (float)(column.Y * _background.Height * _scale)
                //);
                spriteBatch.Draw(_columnPicture, column - _worldPosition, null, Color.White, 0f, Vector2.Zero,
                    4f, SpriteEffects.None, 0f);
            }
        }
    }
}