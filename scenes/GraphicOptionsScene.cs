using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class GraphicOptionsScene
{
    private readonly Button _fullscreenButton;
    private readonly Vector2 _fullscreenButtonPosition;

    private readonly SpriteFont _font;
    public GraphicOptionsScene()
    {
        
        _font = Globals.Content.Load<SpriteFont>("font");

        var buttonTexture = Globals.Content.Load<Texture2D>("audioBanner");


        // Vollbildschirm aktivieren
        _fullscreenButtonPosition = new Vector2(100, 100);
        _fullscreenButton = new Button("", buttonTexture, _fullscreenButtonPosition,
            new Vector2(buttonTexture.Width, buttonTexture.Height) * 0.9f, () => { ChangeFullscreenState(); });
    }

    public void Update(MouseState mouseState, MouseState prevMouseState)
    {
        _fullscreenButton.Update(mouseState, prevMouseState);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _fullscreenButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Vollbildschirm: {Globals.IsFullScreen}", new Vector2(130, 130), Color.White);
    }
    
    private void ChangeFullscreenState()
    {  
        Globals.IsFullScreen = !Globals.IsFullScreen;
        Globals.Graphics.IsFullScreen = Globals.IsFullScreen;
        Globals.SaveOptionData();
        Globals.Graphics.ApplyChanges();
    }

}