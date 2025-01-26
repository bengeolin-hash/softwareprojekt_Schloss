using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace Schloss;

public class Statue: Collidable
{
    public Vector2 position;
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
    public int lifePoints = 100;
    private bool _isBroken = false;
    private bool _isLoaded = false;     //Ob es einen Heiltrank enthält
    private float _probability = 0.7f;
    
    
    public Statue(ContentManager content, World world)
    {
        _content = content;
        _texture = _content.Load<Texture2D>("StatueCracked1");
        _world = world;
        _random = new Random();
        
        // Hit-box
        currentBbox = new Rectangle((int)position.X, (int)position.Y, _texture.Width * _scale, _texture.Height * _scale);
        
        // Setzt den Wert von True/False je nachdem was die Wahrscheinlichkeit ist.
        _isLoaded = LoadStatue();
    }

    public void LoadTexture()
    {
        if (_isBroken)
        {
            _content.Load<Texture2D>("StatueBroken");
        }
        else if (lifePoints == 100)
        {
            _content.Load<Texture2D>("StatueSolid");
        }
        else if (lifePoints >= 75)
        {
            _content.Load<Texture2D>("StatueCracked1");
        }
        else if (lifePoints >= 50)
        {
            _content.Load<Texture2D>("StatueCracked2");
        }
        else
        {
            _content.Load<Texture2D>("StatueCracked3");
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
        position = locations[index] - _world.position;
        
        currentBbox = new Rectangle((int)position.X, (int)position.Y, _texture.Width * _scale, _texture.Height * _scale);
    }

    public bool CheckRange()
    {
        var distanceToStatue = MathUtils.GetDistance(position, Globals.World.position + Globals.Player.position);
        if (distanceToStatue <= Globals.Inventory.CurrentWeapon.Range)
        {
            return true;
        } 
        
        return false;
    }
    public void AttackStatue()
    {
        if (lifePoints > 0)
        {
            var distanceToStatue = MathUtils.GetDistance(position, Globals.World.position + Globals.Player.position);
            if (distanceToStatue <= Globals.Inventory.CurrentWeapon.Range && Globals.Player.attacking)
            {
                lifePoints = lifePoints - 10;
                Console.WriteLine($"Statue attacked: life points {lifePoints}");
            }
        }

        else if (lifePoints <= 0)
        {
            _isBroken = true;
            // Console.WriteLine($"Statue broken");
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, position - _world.position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
    }

    public void Update(GameTime gameTime)
    {
        if (CheckRange())
        {
            AttackStatue();            
        }
        LoadTexture();
    }
}