using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Pillar: Collidable
{
    private readonly Texture2D _texture;
    private Rectangle _textureRect;
    public Vector2 _position;
    private Random _random;
    
    private readonly int _scale = 4;
    
    // range parameters
    private int _top;
    private int _bottom;
    private int _left;
    private int _right;
    
    protected readonly Texture2D Pixel;

    
    public Pillar(ContentManager content, Vector2 position, World world)
    {
        _texture = content.Load<Texture2D>("allSprites");
        _textureRect = new Rectangle(81, 84, 14, 32);
        _random = new Random();
        Pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        Pixel.SetData([Color.White]);
        CurrentBbox = new Rectangle((int)(_position.X), (int)(_position.Y), _textureRect.Width * _scale, _textureRect.Height * _scale);
    }

    private void DrawDebugBox()
    {
        if (false)
        {
            Rectangle r2 = CurrentBbox;
            r2.Offset(-Globals.World.Position);
            Globals.SpriteBatch.Draw(Pixel, r2, new Color(255, 0, 0, 128));
        }
    }

    public void InitializeRange(int top, int bottom, int left, int right)
    {
        _top = top;
        _bottom = bottom;
        _left = left;
        _right = right;
    }

    public void RandomizePosition()
    {
        // list of possible pillar locations
        var locations = new List<Vector2>
        {
            new Vector2(200, 150),
            new Vector2(450, 400),
            new Vector2(450, 150),
            new Vector2(700, 400)
        };

        // randomly choose a pillar location from the list.
        int index = _random.Next(locations.Count);
        _position = locations[index];

        CurrentBbox = new Rectangle((int)(_position.X), (int)(_position.Y), _textureRect.Width * _scale, _textureRect.Height * _scale);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, _position - Globals.World.Position, _textureRect, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        int hitboxSize = _textureRect.Width * _scale;
        CurrentBbox = new Rectangle((int)(_position.X), (int)(_position.Y + (_textureRect.Height * _scale) - 30), hitboxSize, hitboxSize - 90);
        DrawDebugBox();
        
        // Testing
        // Create a 1x1 pixel texture 
        /*var dotTexture = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        dotTexture.SetData(new[] { Color.White });
        spriteBatch.Draw(dotTexture, _position-_world.position, Color.Red);*/
    }
    
    
}