using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

// importiert um 'List'-Klasse nutzen zu können
using Microsoft.Xna.Framework.Content;
using Schloss;
using Vector2 = Microsoft.Xna.Framework.Vector2;

// Creates a "Game Over" Menu that pops up when player lifepoints < 0.
// Shows two Buttons: New Game and End Game 

namespace Schloss;


public class ExplanationScene
{
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;
    
    // für Button Positionierung
    private Vector2 _buttonSize;

    // vars for the instances of the needed classes
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;
    private GraphicsDeviceManager _graphics;
    private bool _closeExplanation = false;
    
    private Texture2D _ExplanationBackgroundTexture;
    private readonly Texture2D _ExplanationTexture;
    private float _stretchBackgroundBy;

    private Button _closeButton;
    private Vector2 _closeButtonPosition;
    private readonly Texture2D _closeTexture;
    private Rectangle _buttonHitboxClose;
  
    private readonly string _explanationText;
    private readonly Vector2 _textPosition;
    
    private readonly SpriteFont _font;

    private MouseState _prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string Path = "savedData.json";

    public GameOverOptions SelectedGameOverOption;
    private readonly GraphicsDevice _graphicsDevice;

    public ExplanationScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;
        
        _graphics = graphics;
        _activeScene = activeScene;
        _textPosition = new Vector2(100, 100);
        _font = content.Load<SpriteFont>("JerseyRegularFont");
        _ExplanationTexture = content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        _graphicsDevice = graphics.GraphicsDevice; // Zugriff auf GraphicsDevice
        
        // Hintergrundbild über gesamtes Fenster strecken
        _ExplanationBackgroundTexture = content.Load<Texture2D>("GameOverMenu_Background");


        _closeTexture = content.Load<Texture2D>("MainMenuButton_NeuesSpiel");


        UpdateButtons();
        
        _prevMouseState = Mouse.GetState();
        SelectedGameOverOption = GameOverOptions.NothingSelected;

        _explanationText = "Schnell! Dein Bruder wurde entführt und befindet sich ganz oben in diesem Schloss! \n " +
                           "Befreie ihn!\n" +
                           "In jeder Etage musst du in den Räumen Schlüssel sammeln, um durch die große Tür \n " +
                           "in die nächste Etage zu gelangen. Läuft die Zeit in den Räumen ab, kann die Tür \n" +
                           "jeweils einmal per Mini-Rätsel erneut öffnen. Löst du das Rätsel in der Zeit nicht \n" +
                           "erfolgreich, ist das Spiel zu ende. Um in die Räume zu kommen musst du erst an der \n" +
                           "Hüterin des Schlosses vorbei: Trude Sie hat deinen Bruder entführt und versucht die \n" +
                           "Befreiung zu sabotieren. Sollte sie in einem Raum mehr Gegener als du töten erhält \n" +
                           "sie den Schlüssel und du musst erst sie wieder besiegen und ihre Schlüssel abnehmen, \n" +
                           "bevor du in die nächste Etage kommst.";
    }

    private void UpdateButtons()
    {
        Console.WriteLine("Positioning buttons");
        _currentScreen = ScreenManager.currentScreen;
    
        // Positionierung der Buttons
        float scale = ScreenManager.scaleFactor;
        _buttonSize = ScreenManager.buttonSize;
        
        // close Explanation Button
        _buttonHitboxClose = new Rectangle((int)(ScreenManager.Pos9.X), (int)(ScreenManager.Pos9.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));


        _closeButtonPosition = new Vector2(_buttonHitboxClose.X, _buttonHitboxClose.Y);
        _closeButton = new Button("zurück", _closeTexture, _closeButtonPosition,
            new Vector2(_closeTexture.Width, _closeTexture.Height) * 1f* scale, () =>
            {
                _closeExplanation = true;
            });
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _closeButton.Update(mouseState, _prevMouseState);
        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            if (_closeExplanation) Close();
        }
        // make szene's screen fit the current screen
        if (_currentScreen != ScreenManager.currentScreen)
        {
            UpdateButtons();
        }
    }

    private void Close()
    {
        _closeExplanation = false;
        _activeScene.activeScene = Scenes.PAUSE;

    }
    // Drawing background and buttons
    public void Draw(SpriteBatch spriteBatch)
    {
        _graphicsDevice.Clear(Color.Black);
        
        spriteBatch.Draw(_ExplanationBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1.2f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        //spriteBatch.Draw(_ExplanationTexture, new Vector2(300, 20), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.2f);
               
        _closeButton.Draw(spriteBatch);
        //string gameover = "ANLEITUNG";
        // Find the center of the string
        //Vector2 fontOrigin = _font.MeasureString(gameover) / 2;
        // Draw the string
       // spriteBatch.DrawString(_font, gameover, new Vector2(410, 55), Color.Black, 0, fontOrigin, 1.5f*ScreenManager.scaleFactor, SpriteEffects.None, 0.5f);
        
      
        spriteBatch.DrawString(_font, _explanationText, _textPosition, Color.White,  0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);

    }
    
    
}
