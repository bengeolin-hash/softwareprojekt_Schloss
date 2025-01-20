using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input; // Für Mausabfrage
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;

public class Controls
{
    private GraphicsDeviceManager _graphics;
    private readonly GraphicsDevice _graphicsDevice;
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;
    public GameOverOptions SelectedGameOverOption;

    // Background Variablen:
    private Texture2D _ControlsBackgroundTexture;
    private float _stretchBackgroundBy;

    // Hauptmenü-Button erstellen:
    private Button _MainmenuButton;
    private Vector2 _MainmenuButtonPosition;
    private Texture2D _MainmenuTexture;
    private MouseState _prevMouseState;

    private SpriteFont _font;
    private int _spaceBetweenTextLines;

    // Für Hintergrund hinter dem Tet:
    private Texture2D _whitePixel;

    private Vector2
        _positionOfStatisticsDrawBox =
            new Vector2(100, 140); // Position der oberen linken Ecke der Box in der der Text steht.

    private int _paddingInside = 15; // Versatz des Textes in die Mitte der Box.

    public Controls(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _graphicsDevice = graphics.GraphicsDevice; // Zugriff auf GraphicsDevice
        _font = content.Load<SpriteFont>("font");
        _spaceBetweenTextLines = 10;

        _MainmenuTexture = content.Load<Texture2D>("Hauptmenu");
        _ControlsBackgroundTexture = content.Load<Texture2D>("Controls_Background");
        if (_ControlsBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_ControlsBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        }
        else if (_ControlsBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_ControlsBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        // Weißes Pixel erstellen für den Hintergrund hinter den Statistiken:
        _whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        
        // Hauptmenü Button
        _MainmenuButtonPosition = new Vector2(_graphics.PreferredBackBufferWidth - 200, _graphics.PreferredBackBufferHeight / 2f);
        _MainmenuButton = new Button("Hauptmenu", _MainmenuTexture, _MainmenuButtonPosition,
            new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f, () =>
            {
                ReturnToMainMenu();
            });

        _prevMouseState = Mouse.GetState();
    }
    
    public void Update()
    {
        var mouseState = Mouse.GetState();
        _MainmenuButton.Update(mouseState, _prevMouseState);
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }
    }
    private void ReturnToMainMenu()
    {
        SelectedGameOverOption = GameOverOptions.ReturnToMainMenu;
    }

    public void Draw(SpriteBatch spriteBatch)
        {
            // Hintergrundbild malen:
            _graphicsDevice.Clear(Color.Black);
                
            // BACKGROUND
            // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
            Microsoft.Xna.Framework.Rectangle destinationRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _graphicsDevice.Viewport.Width, _graphicsDevice.Viewport.Height);
            Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _ControlsBackgroundTexture.Width, _ControlsBackgroundTexture.Height);
            // Zeichne das Bild
            spriteBatch.Draw(_ControlsBackgroundTexture, destinationRectangle, sourceRectangle, Color.White);

            // Hintergrund hinter dem Text malen:
            Rectangle textBackground = new Rectangle((int)_positionOfStatisticsDrawBox.X, (int)_positionOfStatisticsDrawBox.Y, _graphics.PreferredBackBufferWidth / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
            spriteBatch.Draw(_whitePixel, textBackground, Color.White);
            
            spriteBatch.DrawString(_font, "Steuerung", new Vector2(_graphics.PreferredBackBufferWidth - 400, 40), Color.Black, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            
            spriteBatch.DrawString(_font, "Tasten", new Vector2(120,160), Color.Black, 0f, Vector2.Zero, 1.2f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Funktion", new Vector2(270,160), Color.Black, 0f, Vector2.Zero, 1.2f, SpriteEffects.None, 0f);
            
            spriteBatch.DrawString(_font, "W, A, S, D", new Vector2(120,190), Color.Black);
            spriteBatch.DrawString(_font, "Laufen", new Vector2(270,190), Color.Black);
            
            spriteBatch.DrawString(_font, "F", new Vector2(120,210), Color.Black);
            spriteBatch.DrawString(_font, "Items aufheben", new Vector2(270,210), Color.Black);
            
            spriteBatch.DrawString(_font, "H", new Vector2(120,230), Color.Black);
            spriteBatch.DrawString(_font, "Heiltrank nutzen", new Vector2(270,230), Color.Black);
            
            spriteBatch.DrawString(_font, "ESC", new Vector2(120,250), Color.Black);
            spriteBatch.DrawString(_font, "Hauptmenü öffnen", new Vector2(270,250), Color.Black);
            
            spriteBatch.DrawString(_font, "M", new Vector2(120,270), Color.Black);
            spriteBatch.DrawString(_font, "Speichern", new Vector2(270,270), Color.Black);
            
            spriteBatch.DrawString(_font, "P", new Vector2(120,290), Color.Black);
            spriteBatch.DrawString(_font, "Pause", new Vector2(270,290), Color.Black);
            
            spriteBatch.DrawString(_font, "Linke Maustaste", new Vector2(120,310), Color.Black);
            spriteBatch.DrawString(_font, "Schlagen", new Vector2(270,310), Color.Black);
            
            spriteBatch.DrawString(_font, "Test-Tasten:", new Vector2(120,325), Color.Black, 0f, Vector2.Zero, 1.2f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "O", new Vector2(120,350), Color.Black);
            spriteBatch.DrawString(_font, "Truhe öffnen", new Vector2(270,350), Color.Black);
            
            spriteBatch.DrawString(_font, "7", new Vector2(120,370), Color.Black);
            spriteBatch.DrawString(_font, "Geister spawnen", new Vector2(270,370), Color.Black);
            
            spriteBatch.DrawString(_font, "6", new Vector2(120,390), Color.Black);
            spriteBatch.DrawString(_font, "Alle Geister auswählen", new Vector2(270,390), Color.Black);
            
            spriteBatch.DrawString(_font, "R", new Vector2(120,410), Color.Black);
            spriteBatch.DrawString(_font, "Rätsel öffnen", new Vector2(270,410), Color.Black);
            
            //spriteBatch.Draw(_MainmenuTexture, new Vector2(_graphics.PreferredBackBufferWidth - 280, _graphics.PreferredBackBufferHeight / 2f), Color.White);
        }
    }
