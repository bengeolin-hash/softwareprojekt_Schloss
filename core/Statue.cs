using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Statue
{
    private Vector2 _position;
    private Texture2D _texture;
    public Rectangle Bbox;
    private int _scale = 2;
    private Random _random;
    private World _world;
    private ContentManager _content;
    
    // Fläche auf der die Statue vorkommen soll.
    private int _top;
    private int _bottom;
    private int _left;
    private int _right;
    
    // Specific Properties
    private bool _isBroken = false;
    private bool _isLoaded = false;     //Ob es einen Heiltrank enthält
    private float _spawn = 0.80f;       // Die Wahrscheinlichkeit des vorkommens im Spiel
    
    
    public Statue(ContentManager content, Vector2 position, World world)
    {
        _texture = _content.Load<Texture2D>("Statue");
        _content = content;
        _world = world;
        _position = position - _world.position;
        _random = new Random();
        
        // Hitbox
        Bbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width * _scale, _texture.Height * _scale);
    }

    public void LoadTexture()
    {
        switch (_isBroken)
        {
            case true:
                _texture = _content.Load<Texture2D>("Statue");
                break;
            case false:
                _texture = _content.Load<Texture2D>("StatueBroken");
                break;
        }
    }
    
    // Make sure this is initialized with the wall coordinates, before generating Statues.
    public void InitializeRange(int top, int bottom, int left, int right)
    {
        _top = top;
        _bottom = bottom;
        _left = left;
        _right = right;
    }
    
    public void RandomizePosition()
    {
        int x = _random.Next(_left, (_right - _left) - _texture.Width);
        int y = _random.Next(_top, (_bottom - _top) - _texture.Height);
        _position = new Vector2(x, y);
    }

    public void Generate()
    {
        
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, _position, Color.White);
    }

    public void Update(GameTime gameTime)
    {
        LoadTexture();
    }
}