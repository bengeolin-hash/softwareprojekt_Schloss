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

    // Positionierung und Größe der Buttons
    private Vector2 _buttonSize;
    
    private Texture2D optionsBackground;
    private float _stretchBackgroundBy;

    private MouseState _prevMouseState;
    private readonly Texture2D _buttonTexture;
    private SpriteFont _font;
    
    private OptionsSceneTypes _currentView; 
    //private GraphicOptionsScene _graphicOptionsScene;
    //private AudioOptionsScene _audioScene;
    private ChangeControlsScene _changeControlsScene;
    
    public bool IsAllSoundMuted { get; set; }
    public bool IsMusicMuted { get; set; }
    
        
    private Button _resetOptionsButton;
    private Vector2 _resetOptionsButtonPosition;
    private SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";

    private Button _graphicsTabButton;
    private Button _audioTabButton;    
    private Button _controlsTabButton;
    private Button _fullScreenButton;

    private Vector2 _audioTabButtonPosition;
    private Vector2 _graphicsTabButtonPosition;
    private Vector2 fontPositionGraphics;
    private Vector2 fontPositionAudio;
    private Vector2 fontPositionOptionsreseten;
    private Vector2 _controlsTabButtonPosition;
    private Vector2 _fullScreenButtonPosition;

    private Rectangle _buttonHitboxGraphics;
    private Rectangle _buttonHitboxAudio;
    private Rectangle _buttonHitboxControls;
    private Rectangle _buttonHitboxResetOptions;
    private Rectangle _buttonHitboxFullScreen;
    
    // SLIDERS
    private SliderView _brightnessSlider;
    private Vector2 _brightnessSliderPosition;
    private Vector2 _brightnessSliderButtonPosition;
    private Vector2 _brightnessSliderTextPosition;
    
    private SliderView _volumeSlider;
    private Vector2 _volumeSliderButtonPosition;
    private Vector2 _volumeSliderTextPosition;
    private Vector2 _volumeSliderPosition;
    
    private SliderView _musicSlider;
    private Vector2 _musicSliderButtonPosition;
    private Vector2 _musicSliderTextPosition;
    private Vector2 _musicSliderPosition;
    
    public OptionsScene()
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;
        
        _currentView = OptionsSceneTypes.Graphics;
        //_audioScene = new AudioOptionsScene();
        //_graphicOptionsScene = new GraphicOptionsScene();
        _changeControlsScene = new ChangeControlsScene();
        
        _buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");


        // Hintergrundbild über gesamtes Fenster strecken
        optionsBackground = Globals.Content.Load<Texture2D>("optionsBackground");
        
        // Slider 
        _buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");
        _brightnessSlider = new SliderView(_brightnessSliderPosition, (int)(Globals.ScreenBrightness * 100))
        {
            SliderValue = Globals.SavedOptionsData.MusicVolume
        };
        _volumeSlider = new SliderView(_volumeSliderPosition, (int)(Globals.ScreenBrightness * 100))
        {
            SliderValue = Globals.SavedOptionsData.InGamevolume
        
        };
        _musicSlider = new SliderView(_musicSliderPosition, (int)(Globals.ScreenBrightness * 100))
        {
            SliderValue = Globals.SavedOptionsData.MusicVolume
        };
        UpdateButtons();
        
        // slider auf start setzen
        _brightnessSlider.SetSliderTo(Globals.ScreenBrightness * 100);
        _volumeSlider.SetSliderTo(Globals.MusicVolume);
        _musicSlider.SetSliderTo(Globals.InGameSoundVolume);
        _prevMouseState = Mouse.GetState();
        
    }
    
    private void ChangeFullscreenState()
    {  
        Globals.IsFullScreen = !Globals.IsFullScreen;
        Globals.Graphics.IsFullScreen = Globals.IsFullScreen;
        Globals.SaveOptionData();
        Globals.Graphics.ApplyChanges();
    }
public void UpdateButtons()
{
    Console.WriteLine("Positioning buttons");
    _currentScreen = ScreenManager.currentScreen;
    
    // Positionierung der Buttons
    float scale = ScreenManager.scaleFactor;
    _buttonSize = ScreenManager.buttonSize;
    
    _buttonHitboxGraphics = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos4.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxAudio = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos5.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxControls = new Rectangle((int)(ScreenManager.Pos2.X), (int)(ScreenManager.Pos6.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxResetOptions = new Rectangle((int)(ScreenManager.Pos8.X), (int)(ScreenManager.Pos8.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    _buttonHitboxFullScreen = new Rectangle((int)(ScreenManager.Pos3.X), (int)(ScreenManager.Pos4.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
    
    _graphicsTabButtonPosition = new Vector2(_buttonHitboxGraphics.X, _buttonHitboxGraphics.Y);
    _graphicsTabButton = new Button("Grafik", _buttonTexture, _graphicsTabButtonPosition,
        new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f * scale, () =>
        {
            _currentView = OptionsSceneTypes.Graphics;
        });
    
    _audioTabButtonPosition = new Vector2(_buttonHitboxAudio.X, _buttonHitboxAudio.Y);
    _audioTabButton = new Button("Audio", _buttonTexture, _audioTabButtonPosition,
        new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f * scale, () =>
        {
            _currentView = OptionsSceneTypes.Audio;
        });
    
    _controlsTabButtonPosition = new Vector2(_buttonHitboxControls.X, _buttonHitboxControls.Y);
    _controlsTabButton = new Button("Steuerung", _buttonTexture, _controlsTabButtonPosition,
        new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f * scale, () =>
        {
            _currentView = OptionsSceneTypes.Steuerung;
        });
    
    _resetOptionsButtonPosition = new Vector2(_buttonHitboxResetOptions.X, _buttonHitboxResetOptions.Y);
    _resetOptionsButton = new Button("zurücksetzen", _buttonTexture, _resetOptionsButtonPosition,
        new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f * scale, () =>
        {
            Globals.ResetOptionsData();
            Globals.LoadOptionsData();
            _brightnessSlider.SetSliderTo(Globals.ScreenBrightness * 100);
            _volumeSlider.SetSliderTo(Globals.MusicVolume);
            _musicSlider.SetSliderTo(Globals.InGameSoundVolume);
        });
    
    _fullScreenButtonPosition = new Vector2(_buttonHitboxFullScreen.X, _buttonHitboxFullScreen.Y);
    _fullScreenButton = new Button("Vollbildschirm", _buttonTexture, _fullScreenButtonPosition,
        new Vector2(_buttonTexture.Width, _buttonTexture.Height) * 0.8f * scale,ChangeFullscreenState);
    
    // SLIDERS
    // Helligkeit anpassen
    _brightnessSliderButtonPosition = new Vector2(ScreenManager.Pos1.X, ScreenManager.Pos4.Y);
    _brightnessSliderTextPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos4.Y + _buttonSize.Y/4);
    _brightnessSliderPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos4.Y +(int)(_buttonSize.Y/1.5));
_brightnessSlider.ScaleSlider(_brightnessSliderPosition);
    // lautstärke anpassen
    _volumeSliderButtonPosition = new Vector2(ScreenManager.Pos1.X, ScreenManager.Pos5.Y);
    _volumeSliderTextPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos5.Y+ _buttonSize.Y/4);
    _volumeSliderPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos5.Y +(int)(_buttonSize.Y/1.5));
_volumeSlider.ScaleSlider(_volumeSliderPosition);
    // hintergrunggeräusche anpassen
    _musicSliderButtonPosition = new Vector2(ScreenManager.Pos1.X, ScreenManager.Pos7.Y);
    _musicSliderTextPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos7.Y + _buttonSize.Y/4);
    _musicSliderPosition = new Vector2(ScreenManager.Pos1.X + _buttonSize.X/8, ScreenManager.Pos7.Y +(int)(_buttonSize.Y/1.5));
_musicSlider.ScaleSlider(_musicSliderPosition);

    
    ScreenManager.ScreenWasAdjusted();
}


public void UpdateAudio(MouseState mouseState, MouseState _prevMouseState)
{
        
    _volumeSlider.Update(mouseState);
    _musicSlider.Update(mouseState);

    if (_volumeSlider.IsDragging)
    {
        Globals.InGameSoundVolume = (int)_volumeSlider.SliderValue;
        Globals.SaveOptionData();
    }
    if (_musicSlider.IsDragging)
    {
        Globals.MusicVolume = (int)_musicSlider.SliderValue;
        Globals.SaveOptionData();
    }
}

public void UpdateGrphics(MouseState mouseState, MouseState _prevMouseState)
{
    _brightnessSlider.Update(mouseState);
    _fullScreenButton.Update(mouseState, _prevMouseState);
        
    if (_brightnessSlider.IsDragging)
    {
        Globals.ScreenBrightness = _brightnessSlider.SliderValue / 100f;
        if (Globals.ScreenBrightness < 0.1)
        {
            Globals.ScreenBrightness = 0.1f;
        }
        Globals.SaveOptionData();
    } 
}


    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        _graphicsTabButton.Update(mouseState, _prevMouseState);
        _audioTabButton.Update(mouseState, _prevMouseState);
        _controlsTabButton.Update(mouseState, _prevMouseState);
        
        switch (_currentView)
        {
            case OptionsSceneTypes.Steuerung: 
                _changeControlsScene.Update();
                break;
            case OptionsSceneTypes.Graphics:
                UpdateGrphics(mouseState, _prevMouseState);
                break;
            case OptionsSceneTypes.Audio:
                UpdateAudio(mouseState, _prevMouseState);                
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
        
        _graphicsTabButton.Draw(spriteBatch);
        _audioTabButton.Draw(spriteBatch);
        _controlsTabButton.Draw(spriteBatch);
        _resetOptionsButton.Draw(spriteBatch);

        
        switch (_currentView)
        {
            case OptionsSceneTypes.Steuerung:
                _changeControlsScene.Draw();
                break;
            case OptionsSceneTypes.Graphics:
                spriteBatch.Draw(_buttonTexture, _brightnessSliderButtonPosition, null, Color.White, 0f, Vector2.Zero, 1f*ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                spriteBatch.DrawString(_font, $"Bildschirm Helligkeit: {(int)(Globals.ScreenBrightness*100)}",_brightnessSliderTextPosition , Color.Black);
                _brightnessSlider.Draw(spriteBatch);                
                _fullScreenButton.Draw(spriteBatch);
                break;
            case OptionsSceneTypes.Audio:
                spriteBatch.Draw(_buttonTexture, _volumeSliderButtonPosition, null, Color.White, 0f, Vector2.Zero, 1f*ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                _volumeSlider.Draw(spriteBatch);
                spriteBatch.DrawString(_font, $"In Game Audio Lautstärke: {Globals.InGameSoundVolume}", _volumeSliderTextPosition, Color.Black);
        
                spriteBatch.Draw(_buttonTexture, _musicSliderButtonPosition, null, Color.White, 0f, Vector2.Zero, 1f*ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                _musicSlider.Draw(spriteBatch);           
                spriteBatch.DrawString(_font, $"Musik Audio Lautstärke: {Globals.MusicVolume}", _musicSliderTextPosition, Color.Black);
                break;
        }
        
    }
}
