using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;ä

public class HUD
{
    private SpriteFont _font; // Schriftart für Texte
    private Texture2D _iconTexture; // Icon für aktuelle Waffe
    private Texture2D _healthBarTexture; // Textur für Lebensleiste
    private Texture2D _currentWeaponTexture; // Textur für aktuell ausgerüstete Waffe
    private Texture2D _currentDrinkTexture; // Textur für Heiltrank
    private Texture2D _emptySlotTexture; // Textur für leere Slots
    private List<Rectangle> _itemSlots; // List für Item-Slot

    private int _health; // Lebenspunkte
    private int _keys; // Anzahl Schlüssel
    private string _currentWeapon; // Aktuelle Waffe

    private Inventory _inventory; // Inventar, das Waffen und Tränke enthält

    public HUD(SpriteFont font, Texture2D emptySlotTexture, Texture2D healthTexture, Texture2D timeTexture, Texture2D itemTexture, Texture2D levelTexture)
    {
        _font = font;
        _emptySlotTexture = emptySlotTexture;
        _healthTexture = healthTexture;
        _timeTexture = timeTexture;
        _itemTexture = itemTexture;
        _levelTexture = levelTexture
        _itemSlots = new List<Rectangle>
        {
            // Position vom Rechteck (horizontale, vertikale, breite, höhe)
            new Rectangle(20, 20, 100, 50), // Slot Leben
            new Rectangle(75, 20, 100, 50), // Slot Zeit
            new Rectangle(130, 20, 50, 50), // Slot Items
            new Rectangle(185, 20, 50, 50), // Slot Level
            new Rectangle(20, 500, 50, 50), // Slot leer
            new Rectangle(75, 500, 50, 50), // Slot leer
            new Rectangle(130, 500, 50, 50), // Slot leer
            // Weitere Slots je nach Bedarf hinzufügen
        };
    }

    public void LoadContent(ContentManager content)
    {
        _font = content.Load<SpriteFont>("Font");
        _emptySlotTexture = content.Load<Texture2D>("emptySlotTexture");
        _healthTexture = content.Load<Texture2D>("healthTexture");
        _timeTexture = content.Load<Texture2D>("timeTexture");
        _itemTexture = content.Load<Texture2D>("itemTexture");
        _levelTexture = content.Load<Texture2D>("levelTexture");

        _hud = new HUD(_font, _emptySlotTexture, _healthTexture, _timeTexture, _itemTexture, _levelTexture);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        // Slot Leben
        spriteBatch.Draw(_healthTexture, _itemSlots[0], Color.White); // Lebenssymbol

        // Slot Zeit
        spriteBatch.Draw(_timeTexture, _itemSlots[1], Color.White); // Zeit-Symbol
        spriteBatch.DrawString(_font, "Zeit", new Vector2(_itemSlots[1].X + 5, _itemSlots[1].Y + 5), Color.White);

        // Slot Items
        spriteBatch.Draw(_itemTexture, _itemSlots[2], Color.White); // Symbol für Items
        spriteBatch.DrawString(_font, "Items", new Vector2(_itemSlots[2].X + 5, _itemSlots[2].Y + 5), Color.White);

        // Slot Level
        spriteBatch.Draw(_levelTexture, _itemSlots[3], Color.White); // Level-Symbol
        spriteBatch.DrawString(_font, "Level", new Vector2(_itemSlots[3].X + 5, _itemSlots[3].Y + 5), Color.White);
        spriteBatch.DrawString(_font, "01", new Vector2(_itemSlots[3].X + 5, _itemSlots[3].Y + 25), Color.White);

        // Leere Slots
        for (int i = 4; i < _itemSlots.Count; i++)
        {
            // Slot "Leer" Text
            spriteBatch.Draw(_emptySlotTexture, _itemSlots[i], Color.Gray); // Leerer Slot mit grauem Hintergrund
            spriteBatch.DrawString(_font, "Leer", new Vector2(_itemSlots[i].X + 5, _itemSlots[i].Y + 5), Color.White);
        }
    }
}