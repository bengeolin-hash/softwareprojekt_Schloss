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


public class MainMenuScene
{
    private GraphicsDeviceManager _graphics;
    private Texture2D startButtonPlaceholder;
    public bool sceneChanged;
    private Rectangle buttonHitbox;
    private Vector2 _buttonPosition;

    public MainMenuScene(ContentManager content, GraphicsDeviceManager graphics)
    {
        _graphics = graphics;
        startButtonPlaceholder = content.Load<Texture2D>("Start_Button_Placeholder");
        sceneChanged = false;
        _buttonPosition.X = _graphics.PreferredBackBufferWidth;
        _buttonPosition.Y = _graphics.PreferredBackBufferHeight;
        buttonHitbox = new Rectangle((int)_buttonPosition.X - startButtonPlaceholder.Width / 2, (int)_buttonPosition.Y - startButtonPlaceholder.Height / 2, (int)(startButtonPlaceholder.Width * 0.3f), (int)(startButtonPlaceholder.Height * 0.3f));


    }
    
    public void Update()
    {
        Input();
    }

    private void Input()
    {
        MouseState mouse = Mouse.GetState();
        Point mousePosition = mouse.Position;
        
        if (Mouse.GetState().LeftButton == ButtonState.Pressed)
        {
            if (buttonHitbox.Contains(mousePosition.X, mousePosition.Y))
                sceneChanged = true;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(startButtonPlaceholder, new Vector2((int)_buttonPosition.X - startButtonPlaceholder.Width / 2, (int)_buttonPosition.Y - startButtonPlaceholder.Height / 2), null, Color.White, 0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0f);
    }
}