using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Vector2 = System.Numerics.Vector2;

namespace Schloss.visual_logic_layer;

public class GraphicOptionsScene
{
    private readonly Button _fullscreenButton;
    private readonly Vector2 _fullscreenButtonPosition;

    private readonly SpriteFont _font;


    private SavedOptionsData _optionsData;
    private const string Path = "savedOptionsData.json";

    private readonly GraphicsDeviceManager _graphics;

    public GraphicOptionsScene(GraphicsDeviceManager graphics, ContentManager content)
    {
        _graphics = graphics;
        
        _font = content.Load<SpriteFont>("font");

        var buttonTexture = content.Load<Texture2D>("temp_ButtonTexture");


        // Vollbildschirm aktivieren
        _fullscreenButtonPosition = new Vector2(100, 100);
        _fullscreenButton = new Button("Vollbidschirm", buttonTexture, _fullscreenButtonPosition,
            new Vector2(buttonTexture.Width, buttonTexture.Height) * 0.1f, () => { ChangeFullscreenState(); });
    }

    public void Update(MouseState mouseState, MouseState prevMouseState)
    {
        _fullscreenButton.Update(mouseState, prevMouseState);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _fullscreenButton.Draw(spriteBatch);
        spriteBatch.DrawString(_font, $"Vollbildschirm: {_graphics.IsFullScreen}", _fullscreenButtonPosition, Color.White);
    }
    
    private void ChangeFullscreenState()
    {
        _optionsData ??= new SavedOptionsData();

        _optionsData.FullScreen = _graphics.IsFullScreen switch
        {
            true => false,
            false => true
        };
        
        _graphics.IsFullScreen = _optionsData.FullScreen;
        _graphics.ApplyChanges();
            
        var serializedData = JsonSerializer.Serialize(_optionsData);
        File.WriteAllText(Path, serializedData); 
    }

}