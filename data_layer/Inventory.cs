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
    
    // Intern:
    private int _currentWeapon;
    private int _currentDrink;
    private ContentManager _content;
    private Texture2D _weaponSwordTexture;
    private Texture2D _weaponDaggerTexture;
    private Texture2D _weaponAxeTexture;
    private Texture2D _weaponSpeerTexture;
    private Texture2D _drinkHealthTexture;
    private Texture2D _emptyWeaponDrink;

    public class Weapon
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public Texture2D Texture { get; set; }

        public Weapon(string name, int damage, Texture2D texture, ContentManager content)
        {
            Name = "Schwert";
            Damage = 30; //Beispielschadenswert, kann noch verändert werden
            Texture = content.Load<Texture2D>("weaponSword");

            Name = "Dolch";
            Damage = 20; //Beispielschadenswert, kann noch verändert werden
            Texture = content.Load<Texture2D>("weaponDagger");

            Name = "Speer";
            Damage = 10; //Beispielschadenswert, kann noch verändert werden
            Texture = content.Load<Texture2D>("weaponSpeer");

            Name = "Axt";
            Damage = 40; //Beispielschadenswert, kann noch verändert werden
            Texture = content.Load<Texture2D>("weaponAxe");
        }
    }

    public Inventory(int currentWeapon, int currentDrink, int countOfCurrentKeys, ContentManager content)
    {
        // TODO: Hier müssen die Daten aus dem Json Speicher geladen werden
        _currentWeapon = currentWeapon;
        _currentDrink = currentDrink;
        this.countOfCurrentKeys = countOfCurrentKeys;

        _content = content;

        _weaponSwordTexture = content.Load<Texture2D>("weaponSword");
        _weaponDaggerTexture = content.Load<Texture2D>("weaponDagger");
        _weaponAxeTexture = content.Load<Texture2D>("weaponAxe");
        _weaponSpeerTexture = content.Load<Texture2D>("weaponSpeer");

        _drinkHealthTexture = content.Load<Texture2D>("drinkHealth");

        _emptyWeaponDrink = content.Load<Texture2D>("emptyWeaponDrink_placeholder");

        
    }

    public Texture2D TextureOfCurrentWeapon()
    {
        if (_currentWeapon == 1)
        {
            return _weaponSwordTexture;
        } if (_currentWeapon == 2)
        {
            return _weaponDaggerTexture;
        } if (_currentWeapon == 3)
        {
            return _weaponAxeTexture;
        } if (_currentWeapon == 4)
        {
            return _weaponSpeerTexture;
        }
        {
            return _emptyWeaponDrink;
        }
    }

    public Texture2D TextureOfCurrentDrink()
    {
        if (_currentDrink == 1)
        {
            return _drinkHealthTexture;
        }
        else
        {
            return _emptyWeaponDrink;
        }
    }
    
    public void EquipWeapon(int weaponNumber)
    {
        if (weaponNumber >= 0 && weaponNumber <= 4)
        {
            _currentWeapon = weaponNumber;
        }
    }
    
    public void RemoveWeapon()
    {
        _currentWeapon = 0;
    }
    
    public void EquipDrink(int drinkNumber)
    {
        if (drinkNumber == 1)
        {
            _currentDrink = 1;
        }
    }
    
    public void RemoveDrink()
    {
        _currentDrink = 0;
    }

    public int ValueOfCurrentWeapon()
    {
        return _currentWeapon;
    }

    public int ValueOfCurrentDrink()
    {
        return _currentDrink;
    }
    
}