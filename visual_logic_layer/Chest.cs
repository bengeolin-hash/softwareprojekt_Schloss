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

public class Chest
{
    public Vector2 chestposition;
    
    private Texture2D _chestTexture;
    private Vector4 _items; // 4D Vector für Items ((int) Anzahl Schlüssel, (int) welche Nahkampfwaffe, (int) welcher Zauber, (int) welcher Trank)

    public Chest(ContentManager content, Vector2 chestposition, Vector4 items)
    {
        this.chestposition = chestposition;
        _items = items;
        _chestTexture = content.Load<Texture2D>("chestClosed");
    }
    public void Update(Vector2 worldposition)
    {
        // Check for enemys. No enemys = loot drop.
        
        // Loot auswerfen
        // _items = (X, Y, W, Z)
        // _items = ( (int) Anzahl Schlüssel, (int) welche Nahkampfwaffe, (int) welcher Zauber, (int) welcher Trank )
        if (_items.Y >= 0 && _items.Y <= 4)
        {
            switch (_items.X)
            {
                case 1:
                    // Item 1 "Schwert" auswerfen
                    break;
                case 2:
                    // Item 2 "Dolch" auswerfen 
                    break;
                case 3:
                    // Item 3 "Axt" auswerfen
                    break;
                case 4:
                    // Item 4 "Speer" auswerfen
                    break;
            }
        }
        // Schlüssel anrechnen
        
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldposition)
    {
        spriteBatch.Draw(_chestTexture, chestposition - worldposition, null, Color.White, 0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0f);
    }
}