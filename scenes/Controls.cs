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


        // Weißes Pixel erstellen für den Hintergrund hinter den Statistiken:
        _whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });

        UpdateButtons();

        _prevMouseState = Mouse.GetState();
    }

    public void UpdateButtons()
    {
        Vector2 lowerRightCorner = new Vector2(ScreenManager.currentScreen.X+ ScreenManager.currentScreen.Width, ScreenManager.currentScreen.Y + ScreenManager.currentScreen.Height);

        // Hauptmenü Button
        _MainmenuButtonPosition = new Vector2( lowerRightCorner.X - (int)( 1.5*ScreenManager.buttonSize.X) , lowerRightCorner.Y -(int)(1.5*ScreenManager.buttonSize.Y ));
        _MainmenuButton = new Button("Hauptmenu", _MainmenuTexture, _MainmenuButtonPosition,
            new Vector2(_MainmenuTexture.Width, _MainmenuTexture.Height) * 1f, () =>
            {
                ReturnToMainMenu();
            });
        ScreenManager.ScreenWasAdjusted();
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
        
        if (ScreenManager.currentScreen != ScreenManager.prevScreen)
        {
            UpdateButtons();
        }
    }
    private void ReturnToMainMenu()
    {
        Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
        Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
    }

    public void Draw(SpriteBatch spriteBatch)
        {
            // Hintergrundbild malen:
            _graphicsDevice.Clear(Color.Black);
                
            // BACKGROUND
            // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
            Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _ControlsBackgroundTexture.Width, _ControlsBackgroundTexture.Height);
            // Zeichne das Bild
            spriteBatch.Draw(_ControlsBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.White);

            _MainmenuButton.Draw(spriteBatch);
            // Hintergrund hinter dem Text malen:
            Rectangle textBackground = new Rectangle((int)_positionOfStatisticsDrawBox.X, (int)_positionOfStatisticsDrawBox.Y, _graphics.PreferredBackBufferWidth / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
            //spriteBatch.Draw(_whitePixel, textBackground, Color.White);
            string text =
                "\n" +
                "W, A, S, D    Laufen                 \n" +
                "    F         Items aufheben         \n" +
                "    H         Heiltrank nutzen       \n" +
                "   ESC        Hauptmenü öffnen       \n" +
                "    M         Speichern              \n" +
                "    P         Pause                  \n" +
                "linke Maus    Schlagen               \n" +
                "                                     \n" +
                "Test-Tasten:                         \n" +
                "    O         Truhe öffnen           \n" +
                "    7         Geister spawnen        \n" +
                "    6         Alle Geister auswählen \n" +
                "    R         Rätsel öffnen          ";
            
            //spriteBatch.DrawString(_font, "Steuerung", new Vector2(_graphics.PreferredBackBufferWidth - 400, 40), Color.Black, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            Vector2 position = new Vector2(ScreenManager.currentScreen.X+ (int)(ScreenManager.Pos1.X), ScreenManager.currentScreen.Y + (int)(ScreenManager.Pos4.Y));
            spriteBatch.DrawString(_font, text, position, Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
            
            //spriteBatch.Draw(_MainmenuTexture, new Vector2(_graphics.PreferredBackBufferWidth - 280, _graphics.PreferredBackBufferHeight / 2f), Color.White);
        }
    }
