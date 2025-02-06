using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Rectangle = System.Drawing.Rectangle;
using Vector2 = System.Numerics.Vector2;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class Weapon : Item
{
    public WeaponType WeaponType;
    public float Angle = 0f;
    public Vector2 Position = new Vector2(0, 0);
    public double Damage;
    private double originalDamage;
    public int Range;
    public bool Krit = false;
    public readonly AttackSpeed _attackSpeed;

    public float _attackCooldown; // Cooldown time in seconds
    public float _timeSinceLastAttack = 0.0f; // Time elapsed since last attack

    
    private bool _goLeft;
    
    // Die Stufe, die die Waffe haben kann:
    public enum WeaponGrade
    {
        ROST,
        EISEN,
        GOLD,
        STAHL
    };
    public WeaponGrade weaponGradeOfThisWeapon;
    private double _weapongradeMultiplyer = 1.0;
    
    public int CriticalDamagePropability = 50;
    public int CriticalDamageMultiplier = 2;
    

    private int originalCriticalDamageProbability;
    private float bloodthirstTimer = 0f;
    private bool isBloodthirstActive = false;

    
    private Vector2 _originalPosition; // Store the initial position of weopon used for attack rn
    private string _attackPhase = "Idle"; // "Idle", "Forward", "Backward"

    
    

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Weapon(WeaponType weaponType, Vector2 itemPosition, ItemType itemType, WeaponGrade weaponGrade) : base(itemPosition, itemType)
    {
        WeaponType = weaponType;
        ItemType = ItemType.Weapon;
        weaponGradeOfThisWeapon = weaponGrade;
        
        CalculateWeaponMultiplayer(weaponGradeOfThisWeapon); // Waffenmultiplyer berechnen.
        
        switch (weaponType)
        {
            case WeaponType.None:
                Damage = 0;
                _attackSpeed = AttackSpeed.Slow;
                Range = 0;
                _attackCooldown = 0;
                break;
            case WeaponType.Sword:
                Damage = 20 * _weapongradeMultiplyer;
                _attackSpeed = AttackSpeed.Slow;
                Range = 100;
                Position = new Vector2(48f, 32f);
                _attackCooldown = 0.35f;
                break;
            case WeaponType.Speer:
                Damage = 30 * _weapongradeMultiplyer;
                _attackSpeed = AttackSpeed.Slow;
                Range = 200;
                Position = new Vector2(45f, 30f);
                Angle = 1.6f;
                _attackCooldown = 0.6f;
                break;
            case WeaponType.Dagger:
                Damage = 13 * _weapongradeMultiplyer;
                _attackSpeed = AttackSpeed.Fast;
                Range = 60;
                Position = new Vector2(25f, 25f);
                _attackCooldown = 0.1f;
                break;
            case WeaponType.Axe:
                Damage = 45 * _weapongradeMultiplyer;
                _attackSpeed = AttackSpeed.Fast;
                Range = 150;
                Position = new Vector2(45f, 30f);
                Angle = (float)(1.5*Math.PI);
                _attackCooldown = 0.7f;
                break;
        }

        ItemRectangle = new Microsoft.Xna.Framework.Rectangle((int)itemPosition.X,(int) itemPosition.Y, GetWeaponRectangle().Width, GetWeaponRectangle().Height);
    }

    public int GetDamageOfThisWeapon()
    {
        return (int)Damage;
    }
    
    private void CalculateWeaponMultiplayer(WeaponGrade weaponGrade)
    {
        switch (weaponGrade)
        {
            case WeaponGrade.ROST:
                _weapongradeMultiplyer = 1.0;
                break;
            case WeaponGrade.EISEN:
                _weapongradeMultiplyer = 1.5;
                break;
            case WeaponGrade.GOLD:
                _weapongradeMultiplyer = 2.0;
                break;
            case WeaponGrade.STAHL:
                _weapongradeMultiplyer = 3.0;
                break;
        }
        Console.WriteLine($"Weapon multiplayer set to {_weapongradeMultiplyer}");
    }
    
    public Microsoft.Xna.Framework.Rectangle GetWeaponRectangle()
    {
        Microsoft.Xna.Framework.Rectangle weaponRectangle;
            
        switch (this.WeaponType)
        {
            case WeaponType.Axe:
                weaponRectangle = new Microsoft.Xna.Framework.Rectangle(288, 167, 16, 24);
                break;
            case WeaponType.Dagger:
                weaponRectangle = new Microsoft.Xna.Framework.Rectangle(293, 10, 6, 13);
                break;
            case WeaponType.Speer:
                weaponRectangle = new Microsoft.Xna.Framework.Rectangle(309, 159, 6, 32);
                break;
            case WeaponType.Sword:
                weaponRectangle = new Microsoft.Xna.Framework.Rectangle(291, 135, 10, 24);
                break;
            default:
                weaponRectangle = new Microsoft.Xna.Framework.Rectangle(293, 156, 6, 30);
                break;
        }

        return weaponRectangle;
    }
    
    public bool Attack(bool attacking)
    {
        _goLeft = Globals.Player.IsFacingLeft;
        switch (WeaponType)
        {
            case WeaponType.None:
                return false;
            case WeaponType.Sword:
                return AttackSword(attacking);
            case WeaponType.Speer:
                return AttackSpeer(attacking);
            case WeaponType.Dagger:
                return AttackDagger(attacking);            
            case WeaponType.Axe:
                return AttackAxe(attacking);
        }

        return false;
    }

    public bool AttackSword(bool attacking)
    {
        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && Angle < 1.0f)
        {
            Angle += 0.10f;
            stillAttacking = true;
        }
        else if (!attacking && Angle > 0f)
        {
            Angle -= 0.10f;
        }
        else if (attacking && Angle < 1.0f && _goLeft)
        {
            Angle += 0.20f;
            stillAttacking = true;
        }
        else if (!attacking && Angle > 0f && _goLeft)
        {
            Angle += 0.20f;
        }
        return stillAttacking;
    }

    Vector2 getWeaponOrigin()
    {
        switch (WeaponType)
        {
            case WeaponType.Axe:
                return new Vector2(GetWeaponRectangle().Width / 2f, GetWeaponRectangle().Height - 5);
                break;
            default:
                return new Vector2(
                    GetWeaponRectangle().Width / 2f,
                    GetWeaponRectangle().Height / 2f
                );
                break;
        }
    }

    public bool DoCriticalDamage()
    {
        var random = new Random();
        originalDamage = Damage;
        
        if (random.Next(1, 101) <= CriticalDamagePropability)
        {
            return true;
        }

        return false;
    }

    public Color GetColorOfWeaponFromGrade()
    {
        switch (weaponGradeOfThisWeapon)
        {
            case WeaponGrade.ROST:
                return Color.Brown;
            case WeaponGrade.EISEN:
                return Color.Gray;
            case WeaponGrade.GOLD:
                return Color.Gold;
            case WeaponGrade.STAHL:
                return Color.Violet;
        }
        return Color.White;
    }
    
    public void Draw(SpriteBatch spriteBatch, Vector2? position = null, float? rotation = null, Vector2? scale = null, bool effects = false)
    {
        spriteBatch.Draw(
            SpriteSheet,
            position ?? Vector2.Zero, // Use Vector2.Zero if position is null
            GetWeaponRectangle(),
            Krit ? Color.Red : GetColorOfWeaponFromGrade(),
            effects ? (-rotation ?? 0f) : (rotation ?? 0f),
            getWeaponOrigin(),
            scale ?? new Microsoft.Xna.Framework.Vector2(3, 3),
            effects ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
            0.5f
        ); 
    }



public bool AttackSpeer(bool attacking)
{
    bool stillAttacking = false;
    float attackDistance = 60f; // Wie weit der Speer vorgeht
    float attackSpeed = 4f;     // Bewegungsgeschwindigkeit
    //Console.WriteLine($"go left: {_goLeft}");

    // Angriff starten, wenn Button gedrückt wurde und wir nicht schon angreifen
    if (attacking && _attackPhase == "Idle")
    {
        _originalPosition = Position;
        _attackPhase = "Forward"; 
    }

    if (_attackPhase == "Forward")
    {
        // Speer nach vorne bewegen
        if (_goLeft) // Wenn nach links, X erhöhen
        {
            if (Position.X < _originalPosition.X + attackDistance)
            {
                Position.X += attackSpeed;
                stillAttacking = true;
            }
            else
            {
                _attackPhase = "Backward"; // Turning Point erreicht
            }
        }
        else // Wenn nach r, X verringern
        {
            if (Position.X > _originalPosition.X - attackDistance)
            {
                Position.X -= attackSpeed;
                stillAttacking = true;
            }
            else
            {
                _attackPhase = "Backward"; // Turning Point erreicht
            }
        }
    }
    
    if (_attackPhase == "Backward")
    {
        // Speer zurück zum Originalplatz
        if (_goLeft) // Wenn nach l, X verringern
        {
            if (Position.X > _originalPosition.X)
            {
                Position.X -= attackSpeed;
                stillAttacking = true;
            }
            else
            {
                Position = _originalPosition;
                _attackPhase = "Idle"; // Zurück zum Start
            }
        }
        else // Wenn nach r, X erhöhen
        {
            if (Position.X < _originalPosition.X)
            {
                Position.X += attackSpeed;
                stillAttacking = true;
            }
            else
            {
                Position = _originalPosition;
                _attackPhase = "Idle"; // Zurück zum Start
            }
        }
    }

    return stillAttacking;
}



public bool AttackDagger(bool attacking)
{
    bool stillAttacking = false;

    // Geschwindigkeit 
    float attackSpeed = 0.1f; // 
    float maxAngle = MathF.PI / 2; // 90 Grad (Viertelkreis)
    float radius = 50f; // Rad

    // Angriff starten, wenn Taste gedrückt 
    if (attacking && _attackPhase == "Idle")
    {
        _attackPhase = "Forward";
        _originalPosition = Position; // Startposition 
    }

    if (_attackPhase == "Forward")
    {
        if (Angle < maxAngle)
        {
            Angle += attackSpeed;
            stillAttacking = true;
        }
        else
        {
            _attackPhase = "Backward"; // Schlag abgeschlossen, jetzt zurück
        }
    }

    if (_attackPhase == "Backward")
    {
        if (Angle > 0f)
        {
            Angle -= attackSpeed;
            stillAttacking = true;
        }
        else
        {
            Angle = 0f;
            Position = _originalPosition; //
            _attackPhase = "Idle"; // Ruhezustand
        }
    }

    //  neue X- und Y-Position 
    float offsetX = radius * MathF.Cos(Angle);
    float offsetY = radius * MathF.Sin(Angle);

    // Wende Blickrichtung (_goLeft) an
    Position = _goLeft
        ? new Vector2(48f - offsetX, 32f - offsetY) // Linksschlag: spiegeln um Y-Achse
        : new Vector2(48f + offsetX, 32f - offsetY); 
    return stillAttacking;
}


public bool AttackAxe(bool attacking)
{
    float speed = (float)(0.07 * Math.PI); // rotation geschw
    bool stillAttacking = false;
    float fullRotation = 2 * MathF.PI; 

    if (attacking && _attackPhase == "Idle")
    {
        _attackPhase = "Forward"; // start
        Angle = 0; // 
    }

    if (_attackPhase == "Forward")
    {
        if (Angle < fullRotation)
        {
            Angle += speed;
            stillAttacking = true;
        }
        else
        {
            Angle = 0; // after full surrounding
            _attackPhase = "Idle"; // attack finish
        }
    }

    return stillAttacking;
}


public void BloodThirst(float duration)
{
    Console.WriteLine("Bloodthirst aktiviert!");

    int originalCriticalDamagePropability = CriticalDamagePropability; // Speichere den ursprünglichen Wert

    CriticalDamagePropability = 100; // Setze auf 100%

    // Nach Ablauf der Dauer wieder zurücksetzen
    Task.Run(async () =>
    {
        await Task.Delay((int)(duration * 1000)); // Warte die angegebene Dauer (in Millisekunden)
        CriticalDamagePropability = originalCriticalDamagePropability; // Setze den ursprünglichen Wert zurück
        Console.WriteLine("Bloodthirst beendet!");
    });
}
}