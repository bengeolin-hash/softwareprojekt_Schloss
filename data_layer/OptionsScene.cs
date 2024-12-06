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
using Schloss.visual_logic_layer;
using Rectangle = System.Drawing.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class OptionsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _OptionsMenuBackgroundTexture;
    private float _stretchBackgroundBy;
    
    private Button fullscreenButton;
    private Button muteSoundButton;
    
    private Texture2D buttonTexture;
    private SpriteFont font;
    
    MouseState prevMouseState;
    
    SavedOptionsData _optionsData;
    private const string PATH = "savedOptionsData.json";
    
    public bool isMuted;
    private bool isFullscreen;
    
    public OptionsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        font = content.Load<SpriteFont>("font");
        
        // Hintergrundbild über gesamtes Fenster strecken
        _OptionsMenuBackgroundTexture = content.Load<Texture2D>("OptionsMenu_Background");
        if (_OptionsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_OptionsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_OptionsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_OptionsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }


        buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");
        fullscreenButton = new Button("Vollbidschirm", buttonTexture, new Vector2(100, 100),
            new Vector2(buttonTexture.Width, buttonTexture.Height) * 0.23f, () =>
            {
                ChangeFullscreenState();
            });
        muteSoundButton = new Button("Sound stumm schalten", buttonTexture, new Vector2(100, 200),
            new Vector2(buttonTexture.Width, buttonTexture.Height) * 0.23f, () =>
            {
                MuteSound();
            });

        prevMouseState = Mouse.GetState();
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();
        
        fullscreenButton.Update(mouseState, prevMouseState);
        muteSoundButton.Update(mouseState, prevMouseState);
        
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != prevMouseState)
        {
            prevMouseState = mouseState;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_OptionsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        fullscreenButton.Draw(spriteBatch);
        spriteBatch.DrawString(font, $"Vollbildschirm: {_graphics.IsFullScreen}", new Vector2(110, 120), Color.White);
        
        muteSoundButton.Draw(spriteBatch);
        spriteBatch.DrawString(font, $"Sounds Stummschalten: {isMuted}", new Vector2(110, 220), Color.White);

    }
    
    private void ChangeFullscreenState()
    {
        _optionsData ??= new SavedOptionsData();

        _optionsData.fullScreen = _graphics.IsFullScreen switch
        {
            true => false,
            false => true
        };
        
        _graphics.IsFullScreen = _optionsData.fullScreen;
        _graphics.ApplyChanges();
            
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(PATH, serializedData); 
    }

    private void MuteSound()
    {
        _optionsData ??= new SavedOptionsData();
        
        _optionsData.muted = isMuted switch
        {
            true => false,
            false => true
        };
        
        isMuted = _optionsData.muted;
        
        
        Console.WriteLine("Optionsmenu, is muted: " + _optionsData.muted);

        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(PATH, serializedData); 
    }
}
