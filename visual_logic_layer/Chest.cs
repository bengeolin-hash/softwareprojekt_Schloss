using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
<<<<<<< HEAD
=======
using Schloss.data_layer;
>>>>>>> master
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;

public class Chest
{
    public Vector2 chestposition;
    
    private Inventory _inventory;
<<<<<<< HEAD
=======
    private StatisticsScene _statistics;
>>>>>>> master
    public List<Item> _itemsToDrop; // Hier sammeln wir die Items, die aus der Truhe kommen
    private Texture2D _chestTextureClosed;
    private Texture2D _chestTextureOpened;
    public bool ChestOpened;

    private ContentManager _content;

    public Chest(ContentManager content, Vector2 chestposition, Vector4 items, Inventory inventory, StatisticsScene statisticsScene)
    {
        _content = content;
        _inventory = inventory;
<<<<<<< HEAD
=======
        _statistics = statisticsScene;
>>>>>>> master
        _itemsToDrop = new List<Item>(4);
        this.chestposition = chestposition;
        
        _chestTextureClosed = content.Load<Texture2D>("chestClosed");
        _chestTextureOpened = content.Load<Texture2D>("chestOpened");
        
        ChestOpened = false; 
    }

    public void ResetChest()
    {
        ChestOpened = false;
    }

    public void OpenChest()
    {
        if (ChestOpened == true) return;
        
        ChestOpened = true;
        
        // Schlüssel auswerfen, bzw. anrechnen
        _inventory.countOfCurrentKeys += 1;
<<<<<<< HEAD
        
=======
        _statistics.RaiseStatistic(1, StatisticsScene.StatisticType.KeysCollected); // Statistiken erhöhen
            
>>>>>>> master
        // Waffe
        Random random = new Random();
        var randomNumber = random.Next(1, 4); // Generates a random number between 1 (inclusive) and 5 (exclusive)
        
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
        
        _itemsToDrop.Add(new Weapon(weaponTypeToDrop, _content, new System.Numerics.Vector2(chestposition.X + 64, chestposition.Y), ItemType.Weapon));

        // Potion
        randomNumber = random.Next(1, 1);

        var potionTypeToDrop = PotionType.None;
        
        switch (randomNumber)
        {
            case 1:
                potionTypeToDrop = PotionType.Healing;
                break;
        }
        
        _itemsToDrop.Add(new Potion(potionTypeToDrop, _content,
            new System.Numerics.Vector2(chestposition.X + 64, chestposition.Y + 64), ItemType.Potion));
        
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
            new System.Numerics.Vector2(chestposition.X, chestposition.Y + 64), ItemType.Cast));
    }
    
    public void Draw(SpriteBatch spriteBatch, Vector2 worldposition)
    {
        if (ChestOpened)
        {
            spriteBatch.Draw(_chestTextureOpened, chestposition - worldposition, null, Color.White, 45f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
        }
        else
        {
            spriteBatch.Draw(_chestTextureClosed, chestposition - worldposition, null, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0f);

        }
    }
}