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
 
 Methoden:
    • EquipWeapon(int weaponNumber) => Packt die Waffe mit der entsprechenden Nummer in den Waffenslot
        (1 = Schwert, 2 = Axt, 3 = Dolch, 4 = Speer)
        
    • EquipDrink(int drinkNumber) => Packt den Trank mit der entsprechenden Nummer in den Trankslot
        (1 = Heiltrank)
        
    • RemoveWeapon() => entfernt die Waffe aus dem Waffenslot
    • RemoveDrink() => entfernt den Trank aus dem Inventar (falls vorhanden)
    
    • TextureOfCurrentWeapon() => Gibt Texture2D der aktuell getragenen Waffe zurück
    • TextureOfCurrentDrink() => Gibt Texture2D des aktuellen Trankes zurück
 */

// TODO: Reicht diese Funktionalität? Welcher Programmteil kümmert sich darum, eine Waffe, die vor der Spielfigur liegt, in dieses Inventar zu laden?

public class Inventory
{
    // Von außen erreichbar:
    public int currentWeapon;
    public int currentDrink;
    public int countOfCurrentKeys;
    
    // Intern:
    private ContentManager _content;
    private Texture2D _weaponSwordTexture;
    private Texture2D _weaponDaggerTexture;
    private Texture2D _weaponAxeTexture;
    private Texture2D _weaponSpeerTexture;
    private Texture2D _drinkHealthTexture;
    private Texture2D _emptyWeaponDrink;

    public Inventory(int currentWeapon, int currentDrink, int countOfCurrentKeys, ContentManager content)
    {
        // TODO: Hier müssen die Daten aus dem Json Speicher geladen werden
        this.currentWeapon = currentWeapon;
        this.currentDrink = currentDrink;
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
        if (this.currentWeapon == 1)
        {
            return _weaponSwordTexture;
        } if (this.currentWeapon == 2)
        {
            return _weaponDaggerTexture;
        } if (this.currentWeapon == 3)
        {
            return _weaponAxeTexture;
        } if (this.currentWeapon == 4)
        {
            return _weaponSpeerTexture;
        }
        {
            return _emptyWeaponDrink;
        }
    }

    public Texture2D TextureOfCurrentDrink()
    {
        if (this.currentDrink == 1)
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
            currentWeapon = weaponNumber;
        }
    }
    
    public void RemoveWeapon()
    {
        currentWeapon = 0;
    }
    
    public void EquipDrink(int drinkNumber)
    {
        if (drinkNumber == 1)
        {
            currentDrink = 1;
        }
    }
    
    public void RemoveDrink()
    {
        currentDrink = 0;
    }

}