using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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
    private Texture2D _rectangleTexture; // Texture of the Spielfigur
    private Vector2 _rectanglePosition; // The middle of the screen where the Spielfigur is drawn

    private const int RectangleSize = 50; // Used for the size yellow rectangle Spielfigur

    private World world; // This class holds the relative position of all World Objects
    private Floor floor; // This class holds information about the floor and it's tiles
    private Texture2D _tutorialOverlay; //variable für Overlay-Bild
    private Texture2D _projectileTexture; // Variable für das Projektil-Bild
    private List<Projectile> _projectiles; // Liste, um alle abgeschossenen Projektile zu speichern
    private Vector2 _playerPosition; // Position des Spielers (festgelegt als Startpunkt der Projektile)
    
    
    // Zum Speichern und Laden
    private SavedData _savedData;
    private const string PATH = "savedData.json";
    
    private bool keyPress = false; // Bool um zu gucken, dass ein Button nur einmal als gedrückt zählt, auch wenn man drauf gedrückt hält
    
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
        _rectanglePosition = new Vector2(_graphics.PreferredBackBufferWidth / 2 - RectangleSize / 2, _graphics.PreferredBackBufferHeight / 2 - RectangleSize / 2); // Startposition der Spielfigur

        _projectiles = new List<Projectile>();
        // Initialisiert die Liste der Projektile
        _playerPosition = new Vector2(400, 240);
        // Festlegen Startposition des Spielers (zentriert auf Bildschirm)

        base.Initialize();

        // Lade alle Daten von der Speicher datei, beim initialisieren des Spiels
        _savedData = Load();
        // Gegebenenfalls, wird es mehr Daten geben, die gespeichert werden müssen, aber für das Beispiel reicht auch,
        // wenn die Position des Spielers gespeichert wird
        world.position = new Vector2(_savedData.X_position, _savedData.Y_position);
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // DONE: use this.Content to load your game content here
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _backgroundTexture = Content.Load<Texture2D>("background");
        
        floor = new Floor(10, Content.Load<Texture2D>("background")); // Floor Class initialization -> used for the Floor Tile Calculation
        
        _rectangleTexture = new Texture2D(GraphicsDevice, RectangleSize, RectangleSize);

        // Create a yellow rectangle > Spielfigur
        Color[] data = new Color[RectangleSize * RectangleSize];
        for (int i = 0; i < data.Length; ++i) data[i] = Color.Yellow;
        _rectangleTexture.SetData(data);

        _tutorialOverlay = Content.Load<Texture2D>("Tutorial");
        // Overlay-Bild laden
        _projectileTexture = Content.Load<Texture2D>("Projektil");
        // Projektil-Bildes laden
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // DONE: Add your update logic here
        
        var keyboardState = Keyboard.GetState();

        // Move the position of the world (instead of moving the player)
        if (keyboardState.IsKeyDown(Keys.W)) world.position.Y -= 2f;
        if (keyboardState.IsKeyDown(Keys.S)) world.position.Y += 2f;
        if (keyboardState.IsKeyDown(Keys.A)) world.position.X -= 2f;
        if (keyboardState.IsKeyDown(Keys.D)) world.position.X += 2f;
        
        // Zum Speichern X drücken
        if (keyboardState.IsKeyDown(Keys.X) && keyPress == false)
        {
            Save();
            keyPress = true;
        }

        if (keyboardState.IsKeyUp(Keys.X)) keyPress = false;

    // Steuerung von Projektilen
        if (Mouse.GetState().RightButton == ButtonState.Pressed)
        // Prüfen, ob die rechte Maustaste gedrückt wurde
        {
            Vector2 mousePosition = Mouse.GetState().Position.ToVector2();
            // Mausposition im Spiel-Fenster ermitteln
            Vector2 direction = mousePosition - _playerPosition;
            // Richtung berechnen: von Spielerposition zur Mausposition
            direction.Normalize();
            // Normalisiert Vektor, sodass er Länge 1 hat
            var projectile = new Projectile(_projectileTexture, _playerPosition, direction);
            _projectiles.Add(projectile);
            // Neues Projektil erstellen und der Liste hinzufügen
        }

        // Liste Projektile durchgehen und jedes aktualisieren
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            _projectiles[i].Update(gameTime);
            // Wenn Projektil inaktiv ist (Maximale Distanz erreicht), aus der Liste entfernen
            if (!_projectiles[i].IsActive)
            {
                _projectiles.RemoveAt(i);
            }
        

        base.Update(gameTime);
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
                Vector2 tilePosition = new Vector2(x * floor.tileSize - world.position.X, y * floor.tileSize - world.position.Y);
                _spriteBatch.Draw(floor.tile, tilePosition, Color.Green);
            }
        }
        
        // Draw grey floor the size of the initial screen size (this is not endless):
        for (int x = 0; x < _graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
        {
            for (int y = 0; y < _graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
            {
                _spriteBatch.Draw(_backgroundTexture, new Vector2(x - world.position.X, y - world.position.Y), Color.White);
            }
        }
        
        // Single red floor tile for demonstration:
        _spriteBatch.Draw(_backgroundTexture, new Vector2(143 - world.position.X, 234 - world.position.Y), Color.Red);
        
        // Draw Spielfigur-Rechteck
        _spriteBatch.Draw(_rectangleTexture, _rectanglePosition, Color.White);

        _spriteBatch.Draw(_tutorialOverlay, new Vector2(0, 0), Color.White);
            // Zeichnet Overlay-Bild oben links in der Ecke
            // Alle aktiven Projektile zeichnen
            foreach (var projectile in _projectiles)
            {
            projectile.Draw(_spriteBatch);
            }
        
        _spriteBatch.End();        

        base.Draw(gameTime);
    }
    
    /////////// SAVE AND LOAD ////////////
    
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
        // Klasse für Projektile //
    public class Projectile
    {
        public Vector2 Position;
        // Aktuelle Position Projektils
        public Vector2 Velocity;
        // Geschwindigkeit und Richtung Projektils
        public Texture2D Texture;
        // Bild des Projektils
        public bool IsActive;
        // Status des Projektils (aktiv oder inaktiv)

        private float MaxDistance = 500f;
        // Maximale Distanz, die Projektil fliegen kann
        private float DistanceTraveled = 0f;
        // Bereits zurückgelegte Distanz

        // Konstruktor der Klasse
        public Projectile(Texture2D texture, Vector2 startPosition, Vector2 direction)
        {
            Texture = texture;
            Position = startPosition;
            Velocity = direction * 5f;
            // Geschwindigkeit des Projektils
            IsActive = true;
            // Projektil zu Beginn aktiv
        }

        // Methode zum Aktualisieren der Projektilposition
        public void Update(GameTime gameTime)
        {
            if (IsActive)
            {
                // Position des Projektils basierend auf Geschwindigkeit aktualisieren
                Position += Velocity;
                
                // Zurückgelegte Distanz berechnen
                DistanceTraveled += Velocity.Length();

                // Wenn maximale Distanz erreicht, Projektil deaktivieren
                if (DistanceTraveled >= MaxDistance)
                {
                    IsActive = false;
                }
            }
        }

        // Methode zum Zeichnen des Projektils
        public void Draw(SpriteBatch spriteBatch)
        {
            if (IsActive)
            {
                // Zeichnet Projektil an aktuellen Position
                spriteBatch.Draw(Texture, Position, Color.White);
            }
        }
    }
}