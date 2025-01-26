using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class SpeechBubble
{
    private String _text;
    private Vector2 _position;
    private SpriteFont _font;
    private Texture2D _speechBubbleTexture;
    
    public bool AlreadyShown = false;
    
    public SpeechBubble(String text, Vector2 position)
    {
        _text = text;
        _position = position;
        
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
        _speechBubbleTexture = Globals.Content.Load<Texture2D>("speechBubble");
    }

    public void Draw()
    {
        Globals.SpriteBatch.Draw(_speechBubbleTexture, _position, null, Color.White, 0f, new (_speechBubbleTexture.Width / 2f, _speechBubbleTexture.Height / 2f), 0.6f, SpriteEffects.None, 0f);
        
        // Berechne die Größe des Textes
        Vector2 textSize = _font.MeasureString(_text).ToNumerics();

        // Berechne die neue Position, um den Text zu zentrieren
        Vector2 origin = textSize / 2; // Mitte des Textes als Ursprung nehmen

        // Zeichne den Text zentriert
        Globals.SpriteBatch.DrawString(_font, _text, _position, Color.White, 0f, origin, 1, SpriteEffects.None, 0f);    
    }
}