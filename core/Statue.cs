using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class Statue: Collidable
{
    // Textures
    private Texture2D _solidTexture;
    private Texture2D _cracked1Texture;
    private Texture2D _cracked2Texture;
    private Texture2D _cracked3Texture;
    private Texture2D _brokenTexture;
    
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
    public bool _isBroken = false;
    private bool _isLoaded = false;     //Ob es einen Heiltrank enthält
    private bool _itemAlreadyDroped = false; // Ob bereits ein Trank ausgeworfen wurde.
    private float _probability = 0.4f;
    
    
    public Statue(ContentManager content, World world)
    {
        _content = content;
        _world = world;
        _random = new Random();

        _texture = _content.Load<Texture2D>("StatueSolid");
        _solidTexture = content.Load<Texture2D>("StatueSolid");
        _cracked1Texture = content.Load<Texture2D>("StatueCracked1");
        _cracked2Texture = content.Load<Texture2D>("StatueCracked2");
        _cracked3Texture = content.Load<Texture2D>("StatueCracked3");
        _brokenTexture = content.Load<Texture2D>("StatueBroken");
        
        // Hit-box
        CurrentBbox = new Rectangle((int)position.X, (int)position.Y, _texture.Width * _scale, _texture.Height * _scale);
        
        // Setzt den Wert von True/False je nachdem was die Wahrscheinlichkeit ist.
        _isLoaded = LoadStatue();
    }

    public void LoadTexture()
    {
        if (_isBroken)
        {
            _texture = _brokenTexture;
        }
        else if (lifePoints == 100)
        {
            _texture = _solidTexture;
        }
        else if (lifePoints >= 75)
        {
            _texture = _cracked1Texture;
        }
        else if (lifePoints >= 50)
        {
            _texture = _cracked2Texture;
        }
        else
        {
            _texture = _cracked3Texture;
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
            new Vector2(600, 150), //
            new Vector2(500, 400)
        };
        
        // randomly choose a statue location from the list.
        int index = _random.Next(locations.Count);
        position = locations[index] - _world.Position;
        
        CurrentBbox = new Rectangle((int)position.X, (int)position.Y, _texture.Width * _scale, _texture.Height * _scale);
    }

    private bool CheckRange()
    {
        if (InGameScene.IsEnemyInRange(60, CurrentBbox))
        {
            return true;
        } 
        return false;
    }
    
    public void AttackStatue()
    {
        if (lifePoints > 0)
        {
            var distanceToStatue = MathUtils.GetDistance(position, Globals.World.Position + Globals.Player.Position);
            if (distanceToStatue <= Globals.Inventory.CurrentWeapon.Range && Globals.Player.attacking)
            {
                lifePoints = lifePoints - 10;
                // Console.WriteLine($"Statue attacked: life points {lifePoints}");
                LoadTexture();
            }
        }

        else if (lifePoints <= 0)
        {
            _isBroken = true;
            LoadTexture();
            Globals.TileManager.Unregister(this);

            if (_isLoaded && !_itemAlreadyDroped)
            {
                var positionToSystemNumerics = MathUtils.ToSystemNumerics(position);
                var potion = new Potion(PotionType.Healing, positionToSystemNumerics, ItemType.Potion);
                Globals.Inventory.PickUpItem(potion: potion);
                _itemAlreadyDroped = true; // Das Item wurde ausgeworfen - kein neuer Trank wird erschaffen/ausgegeben.
            }
            
            // Console.WriteLine($"Statue broken");
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, position - _world.Position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
    }

    public void Update()
    {
        if (CheckRange())
        {
            AttackStatue();            
        }
        
    }
}