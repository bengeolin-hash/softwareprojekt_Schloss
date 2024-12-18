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


public class AchievementsScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _AchievementsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    public void Update()
    {
        // ...
    }
    
    public AchievementsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        // Hintergrundbild über gesamtes Fenster strecken
        _AchievementsMenuBackgroundTexture = content.Load<Texture2D>("AchievementsMenu_Background");
        
        // Calculate the scaling factor to stretch or shrink the background texture
        if (_AchievementsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            //Scale down if the texture is wider than the scree.
            _stretchBackgroundBy = (float)_AchievementsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_AchievementsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            // Scale up if the texture is narrower than the screen
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_AchievementsMenuBackgroundTexture.Width;
        }
        else
        {
            // No scaling needed if the texture matches the screen width
            _stretchBackgroundBy = 1;
        }

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_AchievementsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
    }
}