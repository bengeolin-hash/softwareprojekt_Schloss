using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Statue: Collidable
{
    // Textures
    private Texture2D _solidTexture;
    private Texture2D _cracked1Texture;
    private Texture2D _cracked2Texture;
    private Texture2D _cracked3Texture;
    private Texture2D _brokenTexture;
    
    public Vector2 Position;
    private Texture2D _texture;
    public Rectangle Bbox;
    private int _scale = 2;
    private Random _random;
    
    // Specific Properties
    public int LifePoints = 100;
    public bool IsBroken = false;
    private bool _isLoaded = false;     //Ob es einen Heiltrank enthält
    private bool _itemAlreadyDroped = false; // Ob bereits ein Trank ausgeworfen wurde.
    private float _probability = 0.4f;
    
    
    public Statue(ContentManager content, World world)
    {
        _random = new Random();

        _texture = Globals.Content.Load<Texture2D>("StatueSolid");
        _solidTexture = content.Load<Texture2D>("StatueSolid");
        _cracked1Texture = content.Load<Texture2D>("StatueCracked1");
        _cracked2Texture = content.Load<Texture2D>("StatueCracked2");
        _cracked3Texture = content.Load<Texture2D>("StatueCracked3");
        _brokenTexture = content.Load<Texture2D>("StatueBroken");
        
        // Hit-box
        CurrentBbox = new Rectangle((int)Position.X, (int)Position.Y, _texture.Width * _scale, _texture.Height * _scale);
        
        // Setzt den Wert von True/False je nachdem was die Wahrscheinlichkeit ist.
        _isLoaded = LoadStatue();
    }

    public void LoadTexture()
    {
        if (IsBroken)
        {
            _texture = _brokenTexture;
        }
        else if (LifePoints == 100)
        {
            _texture = _solidTexture;
        }
        else if (LifePoints >= 75)
        {
            _texture = _cracked1Texture;
        }
        else if (LifePoints >= 50)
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
    
    public void RandomizePosition()
    {
        // list of possible pillar locations
        var locations = new List<Vector2>
        {
            new Vector2(250, 250),
            new Vector2(600, 500),
            new Vector2(600, 150),
            new Vector2(500, 400)
        };
        
        // randomly choose a statue location from the list.
        int index = _random.Next(locations.Count);
        Position = locations[index];
        
        CurrentBbox = new Rectangle((int)Position.X, (int)Position.Y, _texture.Width * _scale, _texture.Height * _scale);
    }

    private void AttackStatue()
    {
        if (LifePoints > 0)
        {
            if (InGameScene.IsEnemyInRange(Globals.Inventory.CurrentWeapon.Range, CurrentBbox) && Globals.Player.attacking)
            {
                LifePoints -= 10;
                LoadTexture();
            }
        }

        else if (LifePoints <= 0)
        {
            IsBroken = true;
            Globals.SoundManager.EnvironmentSoundEffects["enemydead"].Play();
            LoadTexture();
            Globals.TileManager.Unregister(this);

            if (_isLoaded && !_itemAlreadyDroped)
            {
                var positionToSystemNumerics = MathUtils.ToSystemNumerics(Position);
                var potion = new Potion(PotionType.Healing, positionToSystemNumerics, ItemType.Potion);
                Globals.Inventory.PickUpItem(potion: potion);
                _itemAlreadyDroped = true; // Das Item wurde ausgeworfen - kein neuer Trank wird erschaffen/ausgegeben.
            }
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (!IsBroken)
        {
            Globals.DrawDebugBox(CurrentBbox);
            spriteBatch.Draw(_texture, Position - Globals.World.Position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        }
    }

    public void Update()
    {
        if (!IsBroken)
            AttackStatue();            
    }
}