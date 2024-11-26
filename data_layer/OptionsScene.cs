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
using Rectangle = System.Drawing.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;


public class OptionsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _OptionsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    public void Update()
    {
        // ...
    }
    
    public OptionsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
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

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_OptionsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
    }
}