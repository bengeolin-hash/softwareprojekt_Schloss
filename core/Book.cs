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
    private Texture2D _bookTexture;
    private Texture2D _bookEffectTexture;
    public Vector2 position;
    public static Rectangle Box;
    private int _scale = 1;
    private Random _random;
    private World _world;
    private ContentManager _content;

    // Fläche wo Buch spawnen kann
    private int _top;
    private int _bottom;
    private int _left;
    private int _right;
    
    // Specific Properties
    public bool IsCollected = false;
    private float _effectDuration = 10f; // Dauer des Effekts in Sekunden
    private float _effectTimer = 0f; // Zähler für den Effekt
    private bool _effectActive = false; // Zustand des Effekts
    private float _probability = 0.2f;
    
    
    public Book(ContentManager content, World world)
    {
        _content = content;
        _world = world;
        _random = new Random();

        _bookTexture = _content.Load<Texture2D>("book");
        if (_bookTexture == null)
        {
            throw new Exception("Texture für 'book' konnte nicht geladen werden. Überprüfe den Content-Pfad.");
        }
        _bookEffectTexture = content.Load<Texture2D>("bookEffect");
        RandomizeBook();
        IsCollected = SpawnBook();
    }

    /*public void bookPosition(Rectangle roomArea) 
    {
        // random x, y for book spawn
        Random rnd = new Random();
        if (roomArea == null)
        {
            throw new ArgumentNullException(nameof(roomArea), "Das roomArea-Rectangle wurde nicht initialisiert.");
        }
        roomArea.Width = Math.Max(0, roomArea.Width - _bookTexture.Width * _scale);
        roomArea.Height = Math.Max(0, roomArea.Height - _bookTexture.Height * _scale);
        int i = 0, x = 0, y = 0;
        while (i < 100)
        {
            x = rnd.Next(roomArea.X, roomArea.Width / 2);
            if (x > (roomArea.X + roomArea.Width) / 4) x += roomArea.Width / 2;
            y = rnd.Next(roomArea.Y, roomArea.Height);
            if (!Globals.TileManager.checkCollision(
                    new Rectangle(x, y, _bookTexture.Width * _scale, _bookTexture.Height * _scale), this))
                break;
            i++;
        }
        position = new Vector2(x, y);
        //System.Diagnostics.Debug.WriteLine("spawned at "+ x +", "+ y +" after "+ i +" attempts");
    }*/
    
    public bool SpawnBook()
    {
        if (_probability < 0.0f || _probability > 1.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(_probability), "Probability must be between 0.0 and 1.0.");
        }
        // QUICK FIX:
        // return _random.NextDouble() < _probability;
        return true;
    }
    
    public void InitializeRange(int top, int bottom, int left, int right)
    {
        _top = top;
        _bottom = bottom;
        _left = left;
        _right = right;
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
        position = locations[index] - _world.Position;
    }
    
    public void Update(GameTime gameTime)
    {
        // Hit-box
        CurrentBbox = new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width * 2, _bookTexture.Height * 2);
        // Console.WriteLine("Book BBox: " + CurrentBbox);
        // Console.WriteLine($"Player Pos: {Globals.Player.Position}, World Pos: {_world.Position}");

        // Spielerposition mit Buch vergleichen
        var playerBBox = Globals.Player.GetWorldBBox();
        // Console.WriteLine("Player BBox: " + playerBBox);
        var playerCenter = new Vector2(playerBBox.Center.X, playerBBox.Center.Y);
        var bookCenter = new Vector2(CurrentBbox.Center.X, CurrentBbox.Center.Y);
        // Console.WriteLine($"Player Center: {playerCenter}, Book Center: {bookCenter}");

        // Abstand berechnen
        float distance = Vector2.Distance(playerCenter, bookCenter);
        // Console.WriteLine($"Distance to Book: {distance}");
        
        if (distance <= 30)
        {
            // Console.WriteLine("Buch wird eingesammelt.");
            IsCollected = true;
            ActivateEffect();
        }
        void ActivateEffect() 
        {
            _effectActive = true;
            _effectTimer = _effectDuration; // Effektzeit zurücksetzen
            Globals.Player.MoveIfPossible(InGameScene._lmx * 10, InGameScene._lmy * 10);
        }
        void DeactivateEffect()
        {
            _effectActive = false;
            Globals.Player.MoveIfPossible(InGameScene._lmx * 1, InGameScene._lmy * 1);
        }
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        // Console.WriteLine($"IsCollected: {IsCollected}");
        spriteBatch.Draw(_bookTexture, position - _world.Position, new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width, _bookTexture.Height), Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 1f);
        // spriteBatch.Draw(_bookEffectTexture, position - _world.Position, new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width, _bookTexture.Height), Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 1f);
        if (IsCollected == false)
        {
            spriteBatch.Draw(_bookTexture, position - _world.Position, new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width, _bookTexture.Height), Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 1f);
            // spriteBatch.Draw(_bookTexture, position - _world.Position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        }
        else
        {
            spriteBatch.Draw(_bookEffectTexture, position - _world.Position, new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width, _bookTexture.Height), Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 1f);
        }
        //spriteBatch.Draw(_bookTexture, position - _world.Position, new Rectangle((int)position.X, (int)position.Y, _bookTexture.Width, _bookTexture.Height), Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
    }
}