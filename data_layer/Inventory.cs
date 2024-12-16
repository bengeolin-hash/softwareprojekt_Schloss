using System;
using System.Collections.Generic;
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
    public List<Weapon> EquippedWeapons;
    public List <Cast> EquippedCasts;
    public Weapon CurrentWeapon;
    public Cast CurrentCast;
    public Potion CurrentPotion;
    public int _currentSlot;
    
    // Intern:
    private Player _player;
    private int inventorySlots = 1;
    private ContentManager _content;
    

    public Inventory(ContentManager content, Player player)
    {
        _content = content;
        _player = player;
        
        // TODO: Lade die Waffen aus dem Speicher
        List<Weapon> emptyInventory = [new (WeaponType.None, content, new(0, 0), ItemType.Weapon), new Weapon(WeaponType.Sword, content, new(0,0), ItemType.Weapon)];
        for (int i = 1; i < inventorySlots; i++)
        {
            emptyInventory.Add(
                new Weapon(WeaponType.None, content, new(0,0), ItemType.Weapon)
            );
        }

        EquippedWeapons = emptyInventory;
        
        // TODO: The Anzahl der Schlüssel aus dem Speicher laden
        countOfCurrentKeys = 0;

        _currentSlot = 1;
        CurrentWeapon = EquippedWeapons[_currentSlot];
        // Aktuell gehaltenen Zauber mit Platzhaltern füllen
        CurrentCast = new Cast(CastType.None, content, new System.Numerics.Vector2(0, 0), ItemType.Cast);
        CurrentPotion = new Potion(PotionType.None, content, new System.Numerics.Vector2(0, 0), ItemType.Potion);
    }

    public void Update()
    {
        // TODO: Switch current Weapon
        // TODO: Pick up Weapon
        // TODO: Remove Weapon from inventory
    }

    public void SwitchWeapon(int slot)
    {
        if (slot > inventorySlots) return;
        _currentSlot = slot;
        CurrentWeapon = EquippedWeapons[slot];
        Console.WriteLine("Current Weapon: " + CurrentWeapon.WeaponType);
    }

    public void SwitchCast(int slot)
    {
        if (slot > inventorySlots) return;
        _currentSlot = slot;
        CurrentCast = EquippedCasts[slot];
        Console.WriteLine("Current Cast: " + CurrentCast.CastType);
    }

    public void PickUpItem(Item item = null, Weapon weapon = null, Cast cast = null, Potion potion = null)
    {
/*
        if (item?.ItemType == ItemType.Weapon)
        {
            if (_currentSlot != 0)
            {
                Weapon ThrowWeapon = new Weapon(weapon.WeaponType, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
                EquippedWeapons[_currentSlot] = weapon;
                SwitchWeapon(_currentSlot);
                Console.WriteLine($"All Items in the inventory: {EquippedWeapons}");
            }
        }
        /*
            if (weapon != null)
            {
            }
            if (cast != null)
            {
                CurrentCast = cast;
            }
            if (potion != null)
            {
                CurrentPotion = potion;
            }
            */
    }

    public Weapon PickUpWeapon(Weapon weapon)
    {
        /*
         Gibt die Waffe zurück, die bereits ausgerüstet war.
         */
        
        // Aktuell getragene Waffe zwischenspeichern
        Weapon throwitem = new Weapon(CurrentWeapon.WeaponType, _content,
            new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
        
        if (weapon != null)
        {
            if (_currentSlot != 0)
            {
                EquippedWeapons[_currentSlot] = weapon;
                SwitchWeapon(_currentSlot);
            }
        }
        return throwitem;
    }
    
    public Cast PickUpCast(Cast cast)
    {
        /*
         Gibt den Cast zurück, der bereits ausgerüsttet war.
         */
        
        // Aktuell ausgerüsteten Zauber zwischenspeichern
        Cast throwitem = new Cast(CurrentCast.CastType, _content,
            new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Cast);
        
        if (cast != null && CurrentCast != null)
        {
            CurrentCast = cast;
        }
        return throwitem;
    }
    
    public Potion PickUpPotion(Potion potion)
    {
        /*
         Gibt den Trank zurück, der bereits ausgerüsttet war.
         */
        
        // Aktuell ausgerüsteten Trank zwischenspeichern
        Potion throwitem = new Potion(CurrentPotion.PotionType, _content,
            new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Potion);
        
        if (potion != null && CurrentPotion != null)
        {
            CurrentPotion = potion;
        }
        return throwitem;
    }
}