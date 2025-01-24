using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Statue: Collidable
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
    private int lifePoints = 100;
    private bool _isBroken = false;
    private bool _isLoaded = false;     //Ob es einen Heiltrank enthält
    private float _probability = 0.7f;
    
    
    public Statue(ContentManager content, World world)
    {
        _texture = _content.Load<Texture2D>("Statue");
        _content = content;
        _world = world;
        _random = new Random();
        
        // Hit-box
        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width * _scale, _texture.Height * _scale);
        
        // Setzt den Wert von True/False je nachdem was die Wahrscheinlichkeit ist.
        _isLoaded = LoadStatue();
    }

    public void LoadTexture()
    {
        if (lifePoints == 100)
        {
            _content.Load<Texture2D>("Statue");
        }
        else if (lifePoints >= 75 && lifePoints < 100)
        {
            _content.Load<Texture2D>("StatueCracked1");
        }
        else if (lifePoints >= 50 && lifePoints < 75)
        {
            _content.Load<Texture2D>("StatueCracked2");
        }
        else if (lifePoints < 50)
        {
            _content.Load<Texture2D>("StatueCracked3");
        }
        else if (_isBroken)
        {
            _content.Load<Texture2D>("StatueBroken");
        }
    }

    public bool LoadStatue()
    {
        if (_probability < 0.0f || _probability > 1.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(_probability), "Probability must be between 0.0 and 1.0.");
        }
        
        return _random.NextDouble() < _probability;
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
        // list of possible pillar locations
        var locations = new List<Vector2>
        {
            new Vector2(250, 250),
            new Vector2(600, 500),
            new Vector2(600, 150),
            new Vector2(850, 400)
        };
        
        // randomly choose a statue location from the list.
        int index = _random.Next(locations.Count);
        _position = locations[index];
        
        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width * _scale, _texture.Height * _scale);
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        LoadTexture();
        spriteBatch.Draw(_texture, _position, Color.White);
    }

    public void Update(GameTime gameTime)
    {
        //..
    }
}