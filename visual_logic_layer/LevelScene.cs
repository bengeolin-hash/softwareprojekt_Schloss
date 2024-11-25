using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;

public class LevelScene
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    private Texture2D _backgroundTexture; // Holds the floor tile texture
    private Player _player;     // player animation object
    private Texture2D _playerSpriteSheet;
    private Texture2D _enemySpriteSheet;
    private Texture2D _keysTexture;
    private Vector2 _playerPosition; // The middle of the screen where the Spielfigur is drawn

    private const int RectangleSize = 50; // Used for the size yellow rectangle Spielfigur

    private World world; // This class holds the relative position of all World Objects
    private Floor floor; // This class holds information about the floor and it's tiles
    private Room _room; // current sub-room if not null (== main-room)
    private HUD _hud;
    private ContentManager _content; // needed for room-constructor
    private Inventory _inventory;
    private Texture2D _tutorialOverlay; //variable für Overlay-Bild
    private Texture2D _projectileTexture; // Variable für das Projektil-Bild
    private List<Projectile> _projectiles; // Liste, um alle abgeschossenen Projektile zu speichern

    private Song swordHit;
    private Song gunShot;
    private Song collision;

    public bool loaded = false;
    
    private SavedData _savedData;
    
    private bool
        keyPressM = false; // Bool um zu gucken, dass ein Button nur einmal als gedrückt zählt, auch wenn man drauf gedrückt hält

    private bool keyPressRigthMouse = false;
    
    // SAVING AND LOADING
    private const string PATH = "savedData.json";

    public LevelScene(ContentManager content, SpriteBatch spriteBatch, GraphicsDeviceManager graphics)
    {
        loaded = true;

        // DONE: use this.Content to load your game content here
        _spriteBatch = spriteBatch;
        _graphics = graphics;
        _backgroundTexture = content.Load<Texture2D>("background");
        
        // Lade alle Daten von der Speicher datei, beim Initialisieren des Spiels
        _savedData = Load();  

        floor = new Floor(10,
            content.Load<Texture2D>("background")); // Floor Class initialization -> used for the Floor Tile Calculation

        _keysTexture = content.Load<Texture2D>("keys");

        _inventory = new Inventory(1, 0, 0, content);

        _hud = new HUD(content, _spriteBatch, _inventory);

        // load player sprite sheet
        _playerSpriteSheet = content.Load<Texture2D>("playerSprites");
        // Create Spielfigur
        _player = new Player(_playerSpriteSheet, 4, 1);

        // load and create enemy sprite sheet
        _enemySpriteSheet = content.Load<Texture2D>("enemySprites");
        _tutorialOverlay = content.Load<Texture2D>("Tutorial"); // Overlay-Bild laden
        _projectileTexture = content.Load<Texture2D>("Projektil"); // Projektil-Bildes laden
        swordHit = content.Load<Song>("sword");
        gunShot = content.Load<Song>("shot1");
        collision = content.Load<Song>("collision2");

        world = new World(Vector2.Zero);

        _playerPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2,
            _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2); // Startposition der Spielfigur

        _projectiles = new List<Projectile>(); // Initialisiert die Liste der Projektile

        // check if we already set some data
        if (_savedData != null)
        {
            world.position = new Vector2(_savedData.X_position, _savedData.Y_position);
        }

        _content = content;
    }
    
    
    public void Update(GameTime gameTime)
    {
        _player.Update(gameTime);
        Input(gameTime);

        if (_room != null) { _room.Update(gameTime); }
        
        // Liste Projektile durchgehen und jedes aktualisieren
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            _projectiles[i].Update(gameTime);
            
            // Wenn Projektil inaktiv ist (Maximale Distanz erreicht), aus der Liste entfernen
            if (!_projectiles[i].IsActive)
            {
                // _projectiles.RemoveAt(i);
            }
            if(_projectiles[i].CheckCollisionWithWall(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight))
            {
                // removing projectile and playing sound effect
                _projectiles.RemoveAt(i);
                MediaPlayer.Play(collision);
            }
            this.Update(gameTime);
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Calculate the viewable tiles:
        int startX = (int)(world.position.X / floor.tileSize) - floor.viewDistance;
        int endX = (int)(world.position.X / floor.tileSize) + floor.viewDistance;
        int startY = (int)(world.position.Y / floor.tileSize) - floor.viewDistance;
        int endY = (int)(world.position.Y / floor.tileSize) + floor.viewDistance;

        // Color-vars for floortiles
        Color green = Color.Green;
        Color white = Color.White;

        if (_room != null)
        {
            green = Color.Blue;
            white = Color.Blue;
        }
        
        // Only draw tiles that in range:
        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                Vector2 tilePosition = new Vector2(x * floor.tileSize - world.position.X,
                    y * floor.tileSize - world.position.Y);
                spriteBatch.Draw(floor.tile, tilePosition, green);
            }
        }
        
        // Draw grey floor the size of the initial screen size (this is not endless):
        for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
        {
            for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
            {
                spriteBatch.Draw(_backgroundTexture, new Vector2(x - world.position.X, y - world.position.Y),
                    white);
            }
        }
        
        // Zeichnet Overlay-Bild oben links in der Ecke
        // TODO: Das Bild mit der Tastaturbelegung durch das HUD ersetzen.
        spriteBatch.Draw(_tutorialOverlay, new Vector2(0, 0), Color.White);
        
        // Alle aktiven Projektile zeichnen
        foreach (var projectile in _projectiles)
        {
            projectile.Draw(spriteBatch);
        }

        // Draw sub-room if any
        if (_room != null) _room.Draw(spriteBatch, _playerPosition, world.position);

        // Draw Spielfigur
        _player.Draw(spriteBatch, _playerPosition);

        // Die aktuell im "Inventory" ausgerüstete Waffe auf der Spielfigur malen
        if (_inventory.TextureOfCurrentWeapon() != null)
        {
            spriteBatch.Draw(_inventory.TextureOfCurrentWeapon(),
                new Vector2(_playerPosition.X + 48f, _playerPosition.Y + 32f), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
        }
        // den aktuell im "Inventory" ausgerüsteten Drink auf der Spielfigur malen
        if (_inventory.TextureOfCurrentDrink() != null)
        {
            spriteBatch.Draw(_inventory.TextureOfCurrentDrink(),
                new Vector2(_playerPosition.X + -48f, _playerPosition.Y + 32f), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
        }
        
        // HUD malen:
        //_hud.DrawHUD();
        spriteBatch.Draw(_inventory.TextureOfCurrentWeapon(),
            new Vector2(_graphics.PreferredBackBufferWidth - 64, _graphics.PreferredBackBufferHeight - 64), null, Color.White, 0f, Vector2.Zero,
            new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
        spriteBatch.Draw(_inventory.TextureOfCurrentDrink(),
            new Vector2(0, _graphics.PreferredBackBufferHeight - 64), null, Color.White, 0f, Vector2.Zero,
            new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
        spriteBatch.Draw(_keysTexture,
            new Vector2(_graphics.PreferredBackBufferWidth - 64, 0), null, Color.White, 0f, Vector2.Zero,
            new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
    }
    
    private void Input(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();
        var mouseState = Mouse.GetState();

        // if player enters sub-room (simulate with F)
        if (keyboardState.IsKeyDown(Keys.F))
        {
            if (_room == null)
            {
                _room = new Room(3, _enemySpriteSheet);
                world.position = new Vector2(0, 0);
            };
        }

        // Move the position of the world (instead of moving the player)
        if (keyboardState.IsKeyDown(Keys.W)) world.position.Y -= 2f;
        if (keyboardState.IsKeyDown(Keys.S)) world.position.Y += 2f;
        if (keyboardState.IsKeyDown(Keys.A)) world.position.X -= 2f;
        if (keyboardState.IsKeyDown(Keys.D)) world.position.X += 2f;
        
        // Waffen ausrüsten mit Tastatur
        // TODO: Nach dem Testen diese Belegungen wieder löschen. (Waffen sollen nur durch Truhen erhalten werden.)
        if (keyboardState.IsKeyDown(Keys.D0)) _inventory.RemoveWeapon();
        if (keyboardState.IsKeyDown(Keys.D1)) _inventory.EquipWeapon(1);
        if (keyboardState.IsKeyDown(Keys.D2)) _inventory.EquipWeapon(2);
        if (keyboardState.IsKeyDown(Keys.D3)) _inventory.EquipWeapon(3);
        if (keyboardState.IsKeyDown(Keys.D4)) _inventory.EquipWeapon(4);
        if (keyboardState.IsKeyDown(Keys.D5)) _inventory.EquipDrink(1);
        if (keyboardState.IsKeyDown(Keys.D6)) _inventory.RemoveDrink();

        // Zum Speichern M drücken
        if (keyboardState.IsKeyDown(Keys.M) && keyPressM == false)
        {
            Save();
            keyPressM = true;
        }

        if (keyboardState.IsKeyUp(Keys.M)) keyPressM = false;

        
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
    
    // Eine Funktion zum Speichern von Daten in einer .json Datei
    void Save()
    
    {
        // only save if we already set some data for the world (otherwise we get Exeptions)
        if (world != null)
        {
     
            SavedData testSavedData = _savedData;
            if (testSavedData == null)
            {
                Console.WriteLine("SavedData is null");
            }
            _savedData.X_position = 0f;
            _savedData.X_position = world.position.X;
            _savedData.Y_position = world.position.Y;
            var serializedData = JsonSerializer.Serialize(_savedData);
            File.WriteAllText(PATH, serializedData);

            Console.WriteLine("Saved: " + _savedData.X_position + "; " + _savedData.Y_position);
        }
    }

    // Eine Funktion um Daten aus einer .json Datei zu laden
    SavedData Load()
    {
        try
        {
            var fileContents = File.ReadAllText(PATH);
            return JsonSerializer.Deserialize<SavedData>(fileContents);
        }
        // Wenn es keine Speicherdatei gibt, dann erstell eine neue Speicherdatei mit ein paar placeholder Stats
        catch (Exception)
        {
            Save();
            return _savedData;
        }
    }
}
