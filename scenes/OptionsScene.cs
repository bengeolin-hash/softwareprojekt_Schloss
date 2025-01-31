using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

using Vector2 = Microsoft.Xna.Framework.Vector2;


namespace Schloss;


public class OptionsScene
{
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;

    private Texture2D optionsBackground;
    private float _stretchBackgroundBy;

    private MouseState _prevMouseState;
    private readonly Texture2D _buttonTexture;
    private SpriteFont _font;
    
    private OptionsSceneTypes _currentView; 
    private GraphicOptionsScene _graphicOptionsScene;
    private AudioOptionsScene _audioScene;
    private ChangeControlsScene _changeControlsScene;
    
    public bool IsAllSoundMuted { get; set; }
    public bool IsMusicMuted { get; set; }
    
        
    private Button _resetOptionsButton;
    private Vector2 _resetOptionsButtonPosition;
    private SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";

    private Button graphicsTabButton;
    private Button audioTabButton;    
    private Button controlsTabButton;

    private Vector2 audioTabButtonPosition;
    private Vector2 graphicsTabButtonPosition;
    private Vector2 fontPositionGraphics;
    private Vector2 fontPositionAudio;
    private Vector2 fontPositionOptionsreseten;


    public OptionsScene()
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;
        
        _currentView = OptionsSceneTypes.Graphics;
        _audioScene = new AudioOptionsScene();
        _graphicOptionsScene = new GraphicOptionsScene();
        _changeControlsScene = new ChangeControlsScene();
        
        _buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");


        // Hintergrundbild über gesamtes Fenster strecken
        optionsBackground = Globals.Content.Load<Texture2D>("optionsBackground");


        
        UpdateButtons();
        _prevMouseState = Mouse.GetState();
        
    }
    public void UpdateButtons()
    {
        float scale = ScreenManager.scaleFactor;
        // Optionen Zurücksetzen
        graphicsTabButtonPosition = new Vector2(ScreenManager.Pos2.X, ScreenManager.Pos4.Y);
        
        graphicsTabButton = new Button("Grafik", _buttonTexture,graphicsTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f, () =>
            {
                _currentView = OptionsSceneTypes.Graphics;
            });
        
        audioTabButtonPosition = new Vector2(ScreenManager.Pos2.X, ScreenManager.Pos5.Y);;

        audioTabButton = new Button("Audio", _buttonTexture,audioTabButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f*scale, () =>
            {
                _currentView = OptionsSceneTypes.Audio;
            });
        
        controlsTabButton = new Button("Steuerung", _buttonTexture,new (audioTabButtonPosition.X, audioTabButtonPosition.Y + 70),
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) *0.8f*scale, () =>
            {
                _currentView = OptionsSceneTypes.Steuerung;
            });

        _resetOptionsButtonPosition = ScreenManager.Pos8;

        _resetOptionsButton = new Button("Optionen zurücksetzen", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f*scale, () =>
            {
                Globals.ResetOptionsData();
                Globals.LoadOptionsData();
            });
        /*VOLLBILSCHIRM AUCH ALS BUTTON
        
        _fullScreenButton = new Vector2(ScreenManager.Pos2.X, ScreenManager.Pos6.Y);;
        _fullScreenButton = new Button("Vollbildschirm", _buttonTexture,_resetOptionsButtonPosition,
            new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f, () =>
            {
                Globals.ResetOptionsData();
            });
            */
        ScreenManager.ScreenWasAdjusted();
        

    }
    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        graphicsTabButton.Update(mouseState, _prevMouseState);
        audioTabButton.Update(mouseState, _prevMouseState);
        controlsTabButton.Update(mouseState, _prevMouseState);
        
        switch (_currentView)
        {
            case OptionsSceneTypes.Steuerung: 
                _changeControlsScene.Update();
                break;
            case OptionsSceneTypes.Graphics:
                _graphicOptionsScene.Update(mouseState, _prevMouseState);
                break;
            case OptionsSceneTypes.Audio:
                _audioScene.Update(mouseState, _prevMouseState);
                break;
        }
        
        _resetOptionsButton.Update(mouseState, _prevMouseState);

        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }
        // make szene's screen fit the current screen
        if (_currentScreen != ScreenManager.currentScreen)
        {
            UpdateButtons();
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Hintergrund
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);
        
                
        // BACKGROUND
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Rectangle sourceRectangle = new Rectangle(0, 0, optionsBackground.Width, optionsBackground.Height);
        // Zeichne das Bild
        spriteBatch.Draw(optionsBackground, ScreenManager.currentScreen, sourceRectangle, Color.WhiteSmoke);
        //spriteBatch.Draw(optionsBackground, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        graphicsTabButton.Draw(spriteBatch);
        audioTabButton.Draw(spriteBatch);
        controlsTabButton.Draw(spriteBatch);
        
        
        switch (_currentView)
        {
            case OptionsSceneTypes.Steuerung:
                _changeControlsScene.Draw();
                break;
            case OptionsSceneTypes.Graphics:
                _graphicOptionsScene.Draw(spriteBatch);
                break;
            case OptionsSceneTypes.Audio:
                _audioScene.Draw(spriteBatch);
                break;
        }
        
        _resetOptionsButton.Draw(spriteBatch);
    }
}
