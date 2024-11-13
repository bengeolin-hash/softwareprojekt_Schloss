using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
// Importiert für die Verwendung der `List<T>`-Klasse

namespace GameProjekt;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _tutorialOverlay;
    //variable für Overlay-Bild
    private Texture2D _projectileTexture;
    // Variable für das Projektil-Bild
    private List<Projectile> _projectiles;
    // Liste, um alle abgeschossenen Projektile zu speichern
    private Vector2 _playerPosition;
    // Position des Spielers (festgelegt als Startpunkt der Projektile)

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _projectiles = new List<Projectile>();
        // Initialisiert die Liste der Projektile
        _playerPosition = new Vector2(400, 240);
        // Festlegen Startposition des Spielers (zentriert auf Bildschirm)

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _tutorialOverlay = Content.Load<Texture2D>("Tutorial");
        // Overlay-Bild laden
        _projectileTexture = Content.Load<Texture2D>("Projektil");
        // Projektil-Bildes laden
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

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
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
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
}

// Klasse für Projektile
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