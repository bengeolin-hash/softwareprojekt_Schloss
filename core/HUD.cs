using System.Data;
using System.Net.Mime;
using System.Numerics;
using Schloss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Schloss.system;


namespace Schloss;

/*
 Beschreibung der Funktionen folgen...
 */

public class HUD
{
    public int time;
    
    // Intern:
    private int _health;
    private int _keys;
    private ContentManager _content;
    private Texture2D _currentWeapon;
    private Texture2D _currentDrink;
    private SpriteBatch _spriteBatch;
    
    public HUD(ContentManager content, SpriteBatch spriteBatch, Inventory inventory)
    {
        // TODO: Hier müssen die Daten aus dem Json Speicher geladen werden
        _currentWeapon = inventory.CurrentWeapon.ItemTexture;
        // _currentDrink = inventory.TextureOfCurrentDrink();
        _keys = inventory.countOfCurrentKeys;
        _health = 100;
        _content = content;
        _spriteBatch = spriteBatch;
    }

    public void DrawHUD()
    {
        // _spriteBatch.Draw(_currentWeapon, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
    }
    
}