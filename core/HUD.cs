using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

/*
 Beschreibung der Funktionen folgen...
 */

public class HUD
{
    public int Time;
    
    // Intern:
    private int _health;
    private int _keys;
    private ContentManager _content;
    private Texture2D _currentWeapon;
    private SpriteBatch _spriteBatch;
    
    public HUD(ContentManager content, SpriteBatch spriteBatch, Inventory inventory)
    {
        // TODO: Hier müssen die Daten aus dem Json Speicher geladen werden
        _currentWeapon = inventory.CurrentWeapon.ItemTexture;
        // _currentDrink = inventory.TextureOfCurrentDrink();
        _keys = inventory.CountOfCurrentKeys;
        _health = 100;
        _content = content;
        _spriteBatch = spriteBatch;
    }
}