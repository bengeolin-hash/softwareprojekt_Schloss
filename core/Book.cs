using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class Book : Collidable
{
    private readonly Texture2D _bookTexture;
    private Texture2D _bookEffectTexture;
    private Vector2 _position;
    private const int Scale = 2;
    private readonly Random _random;
    
    // Specific Properties
    private bool _isCollected = false;

    private readonly float _effectDuration;
    private float _effectTimer;
    private bool _hasEffect;

    
    public Book()
    {
        _random = new Random();

        _bookTexture = Globals.Content.Load<Texture2D>("book");
        _bookEffectTexture = Globals.Content.Load<Texture2D>("bookEffect");

        RandomizeBook();
        _effectDuration = 5;
        _effectTimer = _effectDuration;
        _hasEffect = false;
    }

    public void RandomizeBook()
    {
        // list of possible pillar locations
        var locations = new List<Vector2>
        {
            new Vector2(150, 200),
            new Vector2(200, 350),
            new Vector2(250, 250),
            new Vector2(150, 150),
            new Vector2(350, 350)
        };

        // randomly choose a statue location from the list.
        int index = _random.Next(locations.Count);
        _position = locations[index];
    }
    
    public void Update()
    {
        if (_hasEffect)
        {
            _effectTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            
            if (_effectTimer <= 0)
            {
                // Geschwindigkeit zurücksetzen
                Globals.Player.Speed = Globals.Player.OriginalSpeed;
                _hasEffect = false;
            }
        }
        
        if (_isCollected) return;
        
        // Hit-box
        CurrentBbox = new Rectangle((int)_position.X, (int)_position.Y, _bookTexture.Width * Scale, _bookTexture.Height * Scale);

        if (InGameScene.IsEnemyInRange(10, CurrentBbox) && !_isCollected)
        {
            _isCollected = true;
            ApplyEffect();
        }
    }

    public void ApplyEffect()
    {
        if (!_hasEffect)
        {
            // Originalgeschwindigkeit speichern
            Globals.Player.Speed = Globals.Player.OriginalSpeed * 2;
            _effectTimer = _effectDuration; // 5 Sekunden
            _hasEffect = true;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_isCollected) return;
        Globals.DrawDebugBox(CurrentBbox);
        spriteBatch.Draw(_bookTexture, _position - Globals.World.Position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 1f);
    }
}