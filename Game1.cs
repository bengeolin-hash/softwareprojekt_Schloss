using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using Vector2 = Microsoft.Xna.Framework.Vector2;
// Package hinzugefügt, um mit Json Dateien arbeiten zu können
using System;
using System.Text.Json;
using System.IO;


namespace Schloss;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _backgroundTexture; // Holds the floor tile texture
    private Player _player;     // player animation object
    private Texture2D _playerSpriteSheet;
    private Vector2 _playerPosition; // The middle of the screen where the Spielfigur is drawn

    private const int RectangleSize = 50; // Used for the size yellow rectangle Spielfigur

    private World world; // This class holds the relative position of all World Objects
    private Floor floor; // This class holds information about the floor and it's tiles
    private Texture2D _tutorialOverlay; //variable für Overlay-Bild
    private Texture2D _projectileTexture; // Variable für das Projektil-Bild
    private List<Projectile> _projectiles; // Liste, um alle abgeschossenen Projektile zu speichern

    private Song swordHit;
    private Song gunShot;
    private Song collision;
    // Zum Speichern und Laden
   
    private SavedData _savedData;
    private const string PATH = "savedData.json";

    private bool
        keyPressM = false; // Bool um zu gucken, dass ein Button nur einmal als gedrückt zählt, auch wenn man drauf gedrückt hält

    private bool keyPressRigthMouse = false;
    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        world = new(Vector2.Zero);
    }

    protected override void Initialize()
    {
        // DONE: Add your initialization logic here
        _playerPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2,
            _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2); // Startposition der Spielfigur

        _projectiles = new List<Projectile>(); // Initialisiert die Liste der Projektile

        base.Initialize();

        // Lade alle Daten von der Speicher datei, beim initialisieren des Spiels
        _savedData = Load();
        
        // Gegebenenfalls, wird es mehr Daten geben, die gespeichert werden müssen, aber für das Beispiel reicht auch, wenn die Position des Spielers gespeichert wird
        world.position = new Vector2(_savedData.X_position, _savedData.Y_position);
        
        //TEST Projectile to test collsion between Projectiles, this one doesnt move and is added only once 
        var projectile = new Projectile(_projectileTexture, new Vector2(_playerPosition.X - _projectileTexture.Width * 0.3f / 2, _playerPosition.Y - _projectileTexture.Height * 0.3f / 2),
            new Vector2(0,0));
        _projectiles.Add(projectile); // Neues Projektil erstellen und der Liste hinzufügen
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // DONE: use this.Content to load your game content here
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _backgroundTexture = Content.Load<Texture2D>("background");

        floor = new Floor(10,
            Content.Load<Texture2D>("background")); // Floor Class initialization -> used for the Floor Tile Calculation

        // load player sprite sheet
        _playerSpriteSheet = Content.Load<Texture2D>("playerSprites");
        // Create Spielfigur
        _player = new Player(_playerSpriteSheet, 4, 1);

        _tutorialOverlay = Content.Load<Texture2D>("Tutorial"); // Overlay-Bild laden
        _projectileTexture = Content.Load<Texture2D>("Projektil"); // Projektil-Bildes laden
        swordHit = Content.Load<Song>("sword");
        gunShot = Content.Load<Song>("shot1");
        collision = Content.Load<Song>("collision2");

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // player update
        _player.Update(gameTime);

        Input(gameTime);
        
        // Liste Projektile durchgehen und jedes aktualisieren
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            _projectiles[i].Update(gameTime);
            
            // Wenn Projektil inaktiv ist (Maximale Distanz erreicht), aus der Liste entfernen
            if (!_projectiles[i].IsActive)
            {
                _projectiles[i].IsActive = false;
            }
            // will be deleted later, since walls will be game objects itself, noww its just to check collsion
            if(_projectiles[i].CheckCollisionWithWall(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight))
            {
                _projectiles[i].IsActive = false;
                MediaPlayer.Play(collision);

            }

            if (i != 0)
            {
                for (int k = _projectiles.Count - 1; k >= 0; k--)
                {
                    //going through all existing projectiles
                    if (i!=k &&_projectiles[i].CheckCollisionWithProjectile(_projectiles[k]))
                    {
                        _projectiles[i].IsActive = false;
                        MediaPlayer.Play(collision);
                    }

                }
            }

            if (!_projectiles[i].IsActive)
            {
                _projectiles.RemoveAt(i);
            }

            base.Update(gameTime);
        }
    }
    
    
    // Input
    private void Input(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();
        var mouseState = Mouse.GetState();

        // Move the position of the world (instead of moving the player)
        if (keyboardState.IsKeyDown(Keys.W)) world.position.Y -= 2f;
        if (keyboardState.IsKeyDown(Keys.S)) world.position.Y += 2f;
        if (keyboardState.IsKeyDown(Keys.A)) world.position.X -= 2f;
        if (keyboardState.IsKeyDown(Keys.D)) world.position.X += 2f;
        
        // move TEST projectile (will be removed after test) 
        if (keyboardState.IsKeyDown(Keys.W)) _projectiles[0].Position.Y -= 2f;
        if (keyboardState.IsKeyDown(Keys.S)) _projectiles[0].Position.Y += 2f;
        if (keyboardState.IsKeyDown(Keys.A))_projectiles[0].Position.X -= 2f;
        if (keyboardState.IsKeyDown(Keys.D)) _projectiles[0].Position.X += 2f;
        

        // Zum Speichern M drücken
        if (keyboardState.IsKeyDown(Keys.M) && keyPressM == false)
        {
            Save();
            keyPressM = true;
        }

        if (keyboardState.IsKeyUp(Keys.X)) keyPressM = false;

        
        // Steuerung von Projektilen
        
        // Prüfen, ob die rechte Maustaste gedrückt wurde
        if (mouseState.RightButton == ButtonState.Pressed && keyPressRigthMouse == false)
        {
            keyPressRigthMouse = true;
            
            Vector2 mousePosition = Mouse.GetState().Position.ToVector2(); // Mausposition im Spiel-Fenster ermitteln

            Vector2 direction = (mousePosition - world.position) - (_playerPosition - world.position); // Richtung berechnen: von Spielerposition zur Mausposition
            
            direction.Normalize(); // Normalisiert Vektor, sodass er Länge 1 hat

            var projectile = new Projectile(_projectileTexture, new Vector2(_playerPosition.X - _projectileTexture.Width * 0.3f / 2, _playerPosition.Y - _projectileTexture.Height * 0.3f / 2), direction);
            
            _projectiles.Add(projectile); // Neues Projektil erstellen und der Liste hinzufügen
            
            MediaPlayer.Play(gunShot); //sound effect

        }
        if (mouseState.RightButton == ButtonState.Released) keyPressRigthMouse = false;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // DONE: Add your drawing code here
        _spriteBatch.Begin();

        // Calculate the viewable tiles:
        int startX = (int)(world.position.X / floor.tileSize) - floor.viewDistance;
        int endX = (int)(world.position.X / floor.tileSize) + floor.viewDistance;
        int startY = (int)(world.position.Y / floor.tileSize) - floor.viewDistance;
        int endY = (int)(world.position.Y / floor.tileSize) + floor.viewDistance;
        // Only draw tiles that in range:
        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                Vector2 tilePosition = new Vector2(x * floor.tileSize - world.position.X,
                    y * floor.tileSize - world.position.Y);
                _spriteBatch.Draw(floor.tile, tilePosition, Color.Green);
            }
        }

        // Draw grey floor the size of the initial screen size (this is not endless):
        for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
        {
            for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
            {
                _spriteBatch.Draw(_backgroundTexture, new Vector2(x - world.position.X, y - world.position.Y),
                    Color.White);
            }
        }

        // Single red floor tile for demonstration:
        _spriteBatch.Draw(_backgroundTexture, new Vector2(143 - world.position.X, 234 - world.position.Y), Color.Red);

        
        
        // Zeichnet Overlay-Bild oben links in der Ecke
        _spriteBatch.Draw(_tutorialOverlay, new Vector2(0, 0), Color.White);
        
        
        // Alle aktiven Projektile zeichnen
        foreach (var projectile in _projectiles)
        {
            projectile.Draw(_spriteBatch);
        }

        _spriteBatch.End();

        // Draw Spielfigur
        _player.Draw(_spriteBatch, _playerPosition);

        base.Draw(gameTime);
    }

    /////////// SAVE AND LOAD /////////// 

    // Eine Funktion zum Speichern von Daten in einer .json Datei
    private void Save()
    {
        _savedData.X_position = world.position.X;
        _savedData.Y_position = world.position.Y;
        var serializedData = JsonSerializer.Serialize(_savedData);
        File.WriteAllText(PATH, serializedData);

        Console.WriteLine("Saved: " + _savedData.X_position + "; " + _savedData.Y_position);
    }

    // Eine Funktion um Daten aus einer .json Datei zu laden
    private SavedData Load()
    {
        try
        {
            var fileContents = File.ReadAllText(PATH);
            return JsonSerializer.Deserialize<SavedData>(fileContents);
        }
        // Wenn es keine Speicherdatei gibt, dann erstell eine neue Speicherdatei mit ein paar placeholder Stats
        catch (Exception)
        {
            _savedData = new SavedData();
            Save();
            return _savedData;
        }
    }
}
