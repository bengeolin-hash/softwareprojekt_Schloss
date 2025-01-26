using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Pillar: Collidable
{
    private readonly Texture2D _texture;
    public Vector2 _position;
    private Random _random;
    private World _world;
    
    protected GraphicsDeviceManager _graphics;
    private readonly int _scale = 4;
    
    // range parameters
    private int _top;
    private int _bottom;
    private int _left;
    private int _right;
    
    public Pillar(ContentManager content, Vector2 position, World world)
    {
        _texture = content.Load<Texture2D>("Pillar");
        _world = world;
        _position = position - _world.position;
        _random = new Random();
        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width * _scale, (_texture.Height * _scale / 2));
        /*currentBbox = new Rectangle(
            (int)_position.X,
            (int)(_position.Y - (_texture.Height * _scale)),
            _texture.Width * _scale,
            (_texture.Height * _scale)
        );*/
        
        //Testing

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

        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width * _scale, (_texture.Height * _scale / 2));
        /*currentBbox = new Rectangle(
            (int)_position.X,
            (int)(_position.Y - (_texture.Height * _scale)),
            _texture.Width * _scale,
            (_texture.Height * _scale)
        );*/
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, _position - _world.position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        
        // Testing
        // Create a 1x1 pixel texture 
        /*var dotTexture = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        dotTexture.SetData(new[] { Color.White });
        spriteBatch.Draw(dotTexture, _position-_world.position, Color.Red);*/
    }
    
    
}