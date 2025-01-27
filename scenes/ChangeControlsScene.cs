using System.Data;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class ChangeControlsScene
{
    private readonly SpriteFont _font;
    
    public ChangeControlsScene()
    {
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

    }

    public void Update()
    {
        
    }

    public void Draw()
    {
        int y = 100;
        foreach (var binding in InputHandler.KeyBindings)
        {
            Globals.SpriteBatch.DrawString(
                _font, 
                $"{binding.Key}: {binding.Value}", 
                new Vector2(100, y), 
                Color.White
            );
            y += 30; // Adjust vertical spacing
        }
    }
}