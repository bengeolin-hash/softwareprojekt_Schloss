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


public class StatisticsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _StatisticsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    public void Update()
    {
        // ...
    }
    
    public StatisticsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        // Hintergrundbild über gesamtes Fenster strecken
        _StatisticsMenuBackgroundTexture = content.Load<Texture2D>("StatisticsMenu_Background");
        if (_StatisticsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_StatisticsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_StatisticsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_StatisticsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_StatisticsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
    }
}