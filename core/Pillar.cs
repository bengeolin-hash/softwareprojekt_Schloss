using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Pillar: Collidable
{
    private readonly Texture2D _texture;
    private readonly Rectangle _textureRect;
    public Vector2 Position;
    private readonly Random _random;

    private const int Scale = 4;


    public Pillar(ContentManager content)
    {
        _texture = content.Load<Texture2D>("allSprites");
        _textureRect = new Rectangle(81, 84, 14, 32);
        _random = new Random();
        CurrentBbox = new Rectangle((int)(Position.X), (int)(Position.Y), _textureRect.Width * Scale, _textureRect.Height * Scale);
    }
    
   public void RandomizePosition()
    {
        // list of possible pillar locations
        var locations = new List<Vector2>
        {
            new Vector2(200, 150),
            new Vector2(800, 500),
            new Vector2(1350, 150),
            new Vector2(1350, 1000),
            new Vector2(200, 1000)
        };

        // randomly choose a pillar location from the list.
        int index = _random.Next(locations.Count);
        Position = locations[index];

        CurrentBbox = new Rectangle((int)(Position.X), (int)(Position.Y), _textureRect.Width * Scale, _textureRect.Height * Scale);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, Position - Globals.World.Position, _textureRect, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
        CurrentBbox = new Rectangle((int)(Position.X), (int)(Position.Y) + (_textureRect.Height * Scale / 2), _textureRect.Width * Scale, _textureRect.Height * Scale / 2);
        Globals.DrawDebugBox(CurrentBbox);
    }
}