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
    public Weapon weapon; // Die Waffe, die erstellt wird, wenn sich die Truhe öffnet
    public Item cast; // Der Zauber, der erstellt wird, wenn sich die Truhe öffnet
    public Item potion; // Der Zaubertrank, der sich öffnet, wenn sich die Truhe öffnet
    
    private bool _onceOpened;
    private bool _returnedItemsAlready = false;
    private Inventory _inventory;
    private List<Item> _allItems; // Hier sammeln wir die Items, die aus der Truhe kommen
    private Texture2D _chestTextureClosed;
    private Texture2D _chestTextureOpened;
    private bool _chestOpened;
    public bool ChestOpened
    {
        get { return _chestOpened; }
        set { _chestOpened = value; }
    }

    private Vector4
        _items; // 4D Vector für Items ((float) Anzahl Schlüssel, (float) welche Nahkampfwaffe, (float) welcher Zauber, (float) welcher Trank)

    private ContentManager _content;

    public Chest(ContentManager content, Vector2 chestposition, Vector4 items, Inventory inventory)
    {
        _content = content;
        _inventory = inventory;
        _allItems = new List<Item>(4);
        this.chestposition = chestposition;
        _items = items;
        Console.WriteLine($"Items in Chest: {_items.X}, {_items.Y}, {_items.W}, {_items.Z}");
        _chestTextureClosed = content.Load<Texture2D>("chestClosed");
        _chestTextureOpened = content.Load<Texture2D>("chestOpened");
        ChestOpened = false;
        _onceOpened = false;
        weapon = null;
        cast = null;
        potion = null;
    }

    public void ResetChest()
    {
        ChestOpened = false;
    }
    public void Update(Vector2 worldposition)
    {
        // Check for enemys. No enemys = loot drop.
        if (ChestOpened && _onceOpened is false)
        {
            /*
            Loot auswerfen:
            _items = (X, Y, W, Z)
            _items = ( (float) Anzahl Schlüssel, (float) welche Nahkampfwaffe, (float) welcher Zauber, (float) welcher Trank )
             */
            
            // Waffe auswerfen
            if (_items.Y >= 0 && _items.Y <= 4)
            {
                switch (_items.Y)
                {
                    case 1:
                        // Waffe 1 "Schwert" auswerfen
                        weapon = new Weapon(WeaponType.Sword, _content,
                            new System.Numerics.Vector2(chestposition.X + 50, chestposition.Y + 50), ItemType.Weapon);
                        break;
                    case 2:
                        // Waffe 2 "Dolch" auswerfen
                        weapon = new Weapon(WeaponType.Dagger, _content,
                            new System.Numerics.Vector2(chestposition.X + 50, chestposition.Y + 50), ItemType.Weapon);
                        break;
                    case 3:
                        // Waffe 3 "Axt" auswerfen
                        weapon = new Weapon(WeaponType.Axe, _content,
                            new System.Numerics.Vector2(chestposition.X + 50, chestposition.Y + 50), ItemType.Weapon);
                        break;
                    case 4:
                        // Waffe 4 "Speer" auswerfen
                        weapon = new Weapon(WeaponType.Speer, _content,
                            new System.Numerics.Vector2(chestposition.X + 50, chestposition.Y + 50), ItemType.Weapon);
                        break;
                }
                _allItems.Add(weapon); // Waffe der Liste hinzufügen
                Console.WriteLine($"Weapon created: {weapon.WeaponType}");
            }
            // Schlüssel auswerfen, bzw. anrechnen
            _inventory.countOfCurrentKeys += (int)_items.X;
            // Zauber auswerfen
            if (_items.W >= 0 && _items.W <= 3)
            {
                switch (_items.W)
                {
                    case 1:
                        // Zauber 1 "Feuerzauber" auswerfen
                        cast = new Cast(CastType.Fire, _content,
                            new System.Numerics.Vector2(chestposition.X + 100, chestposition.Y + 25), ItemType.Cast);
                        break;
                    case 2:
                        // Zauber 2 "Eiszauber" auswerfen 
                        cast = new Cast(CastType.Ice, _content,
                            new System.Numerics.Vector2(chestposition.X + 100, chestposition.Y + 25), ItemType.Cast);
                        break;
                    case 3:
                        // Zauber 3 "Fluch der Geister" auswerfen
                        cast = new Cast(CastType.Ghost, _content,
                            new System.Numerics.Vector2(chestposition.X + 100, chestposition.Y + 25), ItemType.Cast);
                        break;
                }
            _allItems.Add(cast); // Zauver der Liste hinzufügen
            Console.WriteLine($"Cast created: {cast.ItemType}");
            }
            // Trank auswerfen
            if (_items.Z >= 0 && _items.Z <= 1)
            {
                switch (_items.Z)
                {
                    case 1:
                        // Trank 1 "Heiltrank" auswerfen
                        potion = new Potion(PotionType.Healing, _content,
                            new System.Numerics.Vector2(chestposition.X + 10, chestposition.Y + 100), ItemType.Potion);
                        break;
                }
            _allItems.Add(potion); // Zaubertrank der Liste hinzufügen
            Console.WriteLine($"Potion created: {potion.ItemType}");
            }
            _onceOpened = true; // Das alles braucht nur einmal gemacht zu werden.
        }
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldposition)
    {
        if (ChestOpened && _returnedItemsAlready is false) // Truhe geöffnet UND Items noch nicht über 'ReturnListOfItemsDropped()' an Room übergeben
        {
            spriteBatch.Draw(_chestTextureOpened, chestposition - worldposition, null, Color.White, 45f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
            if (weapon != null)
            {
                spriteBatch.Draw(weapon.ItemTexture, weapon.ItemPosition - worldposition, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            }
            if (cast != null)
            {
                spriteBatch.Draw(cast.ItemTexture, cast.ItemPosition - worldposition, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            }
            if (potion != null)
            {
                spriteBatch.Draw(potion.ItemTexture, potion.ItemPosition - worldposition, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            }
        } else if (ChestOpened is false && _returnedItemsAlready is false) // Truhe geschlossen UND Items noch nicht über 'ReturnListOfItemsDropped()' an Room übergeben
        {
            spriteBatch.Draw(_chestTextureClosed, chestposition - worldposition, null, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
        } else if
            (ChestOpened &&
             _returnedItemsAlready) // Truhe geöffnet UND Items mit 'ReturnListOfItemsDropped()' an Room übergeben
        {
            spriteBatch.Draw(_chestTextureOpened, chestposition - worldposition, null, Color.White, 45f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
        }
    }
    
    public List<Item> ReturnListOfItemsDropped()
    {
        if (_returnedItemsAlready is false && _allItems.Count > 0)
        {
            _returnedItemsAlready = true;
            return _allItems;
        } else
        {
            return [];
        }
    }
}