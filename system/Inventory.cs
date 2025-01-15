using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Numerics;
using System.Text.Json;
using Schloss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = Microsoft.Xna.Framework.Vector2;


namespace Schloss;

/*
 Dieses Inventar hält Informationen über die aktuell gehaltene Waffe, Trank und die Anzahl der gehaltenen Schlüssel.
 
 "Drink" soll Potion (Trank) heißen. Weil Potion so ähnlich zu Position ist, habe ich lieber "Drink" gewählt.
 
 Public Variablen:
    • public int countOfCurrentKeys => Aktuell getragene Schlüssel! Kann von außen manipuliert werden.
 
 Methoden:
    • EquipWeapon(int weaponNumber) => Packt die Waffe mit der entsprechenden Nummer in den Waffenslot
        (1 = Schwert, 2 = Axt, 3 = Dolch, 4 = Speer)
        
    • EquipDrink(int drinkNumber) => Packt den Trank mit der entsprechenden Nummer in den Trankslot
        (1 = Heiltrank)
        
    • RemoveWeapon() => entfernt die Waffe aus dem Waffenslot
    • RemoveDrink() => entfernt den Trank aus dem Inventar (falls vorhanden)
    
    • TextureOfCurrentWeapon() => Gibt Texture2D der aktuell getragenen Waffe zurück
    • TextureOfCurrentDrink() => Gibt Texture2D des aktuellen Trankes zurück
    
    • ValueOfCurrentWeapon() => Gibt die Zahl (integer/int) der aktuell angelegten Waffe zurück
    • ValueOfCurrentDrink() => Gibt die Zahl (integer/int) des aktuell getragenen Drinks zurück
 */

// TODO: Reicht diese Funktionalität? Welcher Programmteil kümmert sich darum, eine Waffe, die vor der Spielfigur liegt, in dieses Inventar zu laden?

public class Inventory
{
    // Von außen erreichbar:
    public int countOfCurrentKeys;
    public List<Weapon> WeaponsInTheInventory;
    public List <Cast> CastsInTheInventory;
    public List <Potion> PotionsInTheInventory;
    public Weapon CurrentWeapon;
    public Cast CurrentCast;
    public Potion CurrentPotion;
    public int _currentWeaponSlot;
    public int _currentCastSlot;
    public int _currentPotionSlot;

    
    // Intern:
    private Player _player;
    private int _weaponSlots = 1; // Man kann ingesamt 1 Waffen haben
    private int _castSlots = 1; // Man kann ingesamt 1 Casts haben
    private int _potionSlots = 2; // Man kann ingesamt 2 Potions haben
    private ContentManager _content;
    
    // Saving
    private SavedData _inventoryData;
    

    public Inventory(ContentManager content, Player player)
    {
        _content = content;
        _player = player;

        _inventoryData = LoadInventory();
        
        if (_inventoryData != null)
        {
            // Weapon
            CurrentWeapon = new Weapon(_inventoryData.CurrentWeapon, content, new(0, 0), ItemType.Weapon);
        
            // Casts
            CurrentCast = new Cast(_inventoryData.CurrentCast, content, new(0, 0), ItemType.Cast);
        
            // Potion
            CurrentPotion = new Potion(_inventoryData.CurrentPotion, content, new(0, 0), ItemType.Potion);
            
            countOfCurrentKeys = _inventoryData.KeyCount;

        }
        else
        {
            // Weapon
            CurrentWeapon = new Weapon(WeaponType.Sword, content, new(0, 0), ItemType.Weapon);
        
            // Casts
            CurrentCast = new Cast(CastType.None, content, new(0, 0), ItemType.Cast);
        
            // Potion
            CurrentPotion = new Potion(PotionType.None, content, new(0, 0), ItemType.Potion);

            countOfCurrentKeys = 0;
        }
        
        

        
        // TODO: The Anzahl der Schlüssel aus dem Speicher laden
    }

    public void Update()
    {
        // TODO: Switch current Weapon
        // TODO: Pick up Weapon
        // TODO: Remove Weapon from inventory
    }

    public void SwitchWeapon(int slot)
    {
        if (slot > _weaponSlots) return;
        _currentWeaponSlot = slot;
        CurrentWeapon = WeaponsInTheInventory[slot];
    }

    public void SwitchCast(int slot)
    {
        if (slot > _castSlots) return;
        _currentWeaponSlot = slot;
        CurrentCast = CastsInTheInventory[slot];
    }

    public void PickUpItem(Item item = null, Weapon weapon = null, Cast cast = null, Potion potion = null)
    {
        if (weapon != null)
        {
            CurrentWeapon = weapon;
        }
        if (cast != null)
        {
            CurrentCast = cast;
        }
        if (potion != null)
        {
            CurrentPotion = potion;
        }
    }

    public void RemovePotion()
    {
        // Entfernt die Potion aus _inventoryData und aus CurrentPotion:
        CurrentPotion = new Potion(PotionType.None, _content, System.Numerics.Vector2.Zero, ItemType.Potion);
    }
    
    SavedData LoadInventory()
    {
        if (File.Exists("savedData.json"))
        {
            var fileContents = File.ReadAllText("savedData.json");
            return JsonSerializer.Deserialize<SavedData>(fileContents);
        }
        else
        {
            Console.WriteLine($"No Save File: {"savedData.json"}");
            return null;
        }
    }
}