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
    
    // Diese Variablen geben nach außen, was gedrückt wurde
    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;
    
    private Texture2D _AchievementsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

    public void Update()
    {
        // ...
    }
    
    public AchievementsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        _activeScene = activeScene;
        
        // Hintergrundbild über gesamtes Fenster strecken
        _AchievementsMenuBackgroundTexture = content.Load<Texture2D>("AchievementsMenu_Background");
        if (_AchievementsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_AchievementsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_AchievementsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_AchievementsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_AchievementsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
    }
}