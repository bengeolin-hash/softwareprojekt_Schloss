using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// importiert um 'List'-Klasse nutzen zu können
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;


namespace Schloss;

public class Chest
{
    private Vector2 _chestposition;
    
    public List<Item> ItemsToDrop; // Hier sammeln wir die Items, die aus der Truhe kommen
    private Texture2D _chestTextureClosed;
    private Texture2D _chestTextureOpened;
    public bool ChestOpened;
    public Rectangle ChestRectangle;
    public bool PlayerWon = false;

    private ContentManager _content;

    public Chest(ContentManager content, Vector2 chestposition, Vector4 items, Inventory inventory, StatisticsScene statisticsScene)
    {
        _content = content;
        ItemsToDrop = new List<Item>(4);
        this._chestposition = chestposition;
        
        _chestTextureClosed = content.Load<Texture2D>("chestClosed");
        _chestTextureOpened = content.Load<Texture2D>("chestOpened");
        
        ChestOpened = false; 
        ChestRectangle = new Rectangle((int)this._chestposition.X, (int)this._chestposition.Y, _chestTextureClosed.Width, _chestTextureClosed.Height);
    }

    public void ResetChest()
    {
        ChestOpened = false;
    }

    public void OpenChest()
    {
        if (ChestOpened == true) return;
        
        ChestOpened = true;
        
        Globals.SoundManager.EnvironmentSoundEffects["levelup"].Play(); // Sound der Chest abspielen.
        
        // Schlüssel auswerfen, bzw. anrechnen
        List<int> killCount = Globals.InGameScene.ReturnKillCounterPlayerTrude();
        // Spielfigur hat mehr Schlüssel:
        if (killCount[0] > killCount[1])
        {
            PlayerWon = true;
            Globals.Inventory.CountOfCurrentKeys += 1;
            Globals.StatisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.KeysCollected); // Statistiken erhöhen
        }
        else
        {
            PlayerWon = false;
            Globals.Inventory.CountOfTrudesKeys += 1;
        }
        // Reset Kill-Counter:
        Globals.InGameScene.ResetKillCounterPlayerTrude();
            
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
        
        ItemsToDrop.Add(new Weapon(weaponTypeToDrop, new System.Numerics.Vector2(_chestposition.X + 64, _chestposition.Y), ItemType.Weapon, Globals.GetWeaponGrade()));

        // Potion
        randomNumber = random.Next(1, 1);

        var potionTypeToDrop = PotionType.None;
        
        switch (randomNumber)
        {
            case 1:
                potionTypeToDrop = PotionType.Healing;
                break;
        }
        
        ItemsToDrop.Add(new Potion(potionTypeToDrop,
            new System.Numerics.Vector2(_chestposition.X + 64, _chestposition.Y + 64), ItemType.Potion));
        
        // Cast
        randomNumber = random.Next(0, 3);
        
        CastType castTypeToDrop = CastType.None;

        switch (randomNumber)
        {
            case 0:
                castTypeToDrop = CastType.Ice;
                break;
            case 1:
                castTypeToDrop = CastType.Fire;
                break;
            case 2:
                castTypeToDrop = CastType.Bloodthirst;
                break;
        }

        ItemsToDrop.Add(new Cast(castTypeToDrop,
            new System.Numerics.Vector2(_chestposition.X, _chestposition.Y + 64), ItemType.Cast));
    }
    
    public void Draw(SpriteBatch spriteBatch, Vector2 worldposition)
    {
        if (ChestOpened)
        {
            spriteBatch.Draw(_chestTextureOpened, _chestposition - worldposition, null, Color.White, 45f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
        }
        else
        {
            spriteBatch.Draw(_chestTextureClosed, _chestposition - worldposition, null, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0f);
        }
    }
}