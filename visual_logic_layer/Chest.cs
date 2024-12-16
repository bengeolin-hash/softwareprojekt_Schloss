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
    public List<Item> _itemsToDrop; // Hier sammeln wir die Items, die aus der Truhe kommen
    private Texture2D _chestTextureClosed;
    private Texture2D _chestTextureOpened;
    private bool _chestOpened;
    public bool ChestOpened;

    private ContentManager _content;

    public Chest(ContentManager content, Vector2 chestposition, Vector4 items, Inventory inventory)
    {
        _chestOpened = false;
        
        _content = content;
        _inventory = inventory;
        _itemsToDrop = new List<Item>(4);
        this.chestposition = chestposition;
        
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

    public void OpenChest()
    {
        if (ChestOpened == true) return;
        
        _chestOpened = true;
        
        // Schlüssel auswerfen, bzw. anrechnen
        _inventory.countOfCurrentKeys += 1;
        
        // Waffe
        Random random = new Random();
        var randomNumber = random.Next(1, 5); // Generates a random number between 1 (inclusive) and 5 (exclusive)
        
        WeaponType weaponTypeToDrop = WeaponType.None;
        
        switch (randomNumber)
        {
            case 1:
                weaponTypeToDrop = WeaponType.Sword;
                break;
            case 2:
                weaponTypeToDrop = WeaponType.Axe;
                break;
            case 3:
                weaponTypeToDrop = WeaponType.Dagger;
                break;
            case 4:
                weaponTypeToDrop = WeaponType.Speer;
                break;
        }
        
        _itemsToDrop.Add(new Weapon(weaponTypeToDrop, _content, chestposition.ToNumerics(), ItemType.Weapon));

        // Potion
        randomNumber = random.Next(1, 2);

        var potionTypeToDrop = PotionType.None;

        
        switch (randomNumber)
        {
            case 1:
                potionTypeToDrop = PotionType.Healing;
                break;
        }
        
        _itemsToDrop.Add(new Potion(potionTypeToDrop, _content,
            new System.Numerics.Vector2(chestposition.X + 10, chestposition.Y + 100), ItemType.Potion));
        
        // Cast
        randomNumber = random.Next(1, 3);
        
        CastType castTypeToDrop = CastType.None;

        switch (randomNumber)
        {
            case 1:
                castTypeToDrop = CastType.Ghost;
                break;
            case 2:
                castTypeToDrop = CastType.Fire;
                break;
            case 3:
                castTypeToDrop = CastType.Ice;
                break;
        }
        
        _itemsToDrop.Add(new Cast(castTypeToDrop, _content,
            new System.Numerics.Vector2(chestposition.X + 10, chestposition.Y + 100), ItemType.Cast));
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
}