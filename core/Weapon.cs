using System;
using System.Runtime.CompilerServices;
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
    public float angle = 0f;
    public Vector2 Position = new Vector2(0, 0);
    private int __damage;
    public int _damage { get { if (krit) return __damage * 2; return __damage; } set { __damage = value; } }
    public int _range;
    public bool krit = false;
    public AttackSpeed _attackSpeed;
    
    private static float _cooldownTime = 5f; // Cooldown-Zeit für alle Zauber in Sekunden
    private static float _cooldownTimer = 0f;
    private bool _goLeft;
    
    

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Weapon(WeaponType weaponType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType, content)
    {
        WeaponType = weaponType;
        ItemType = ItemType.Weapon;
        var mouseState = Mouse.GetState();

        switch (weaponType)
        {
            case WeaponType.None:
                _damage = 0;
                _attackSpeed = AttackSpeed.Slow;
                _range = 0;
                _cooldownTime = 0;
                break;
            case WeaponType.Sword:
                _damage = 3;
                _attackSpeed = AttackSpeed.Slow;
                _range = 100;
                _cooldownTime = 5f;
                Position = new Vector2(48f, 32f);
                break;
            case WeaponType.Speer:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 100;
                _cooldownTime = 7f;
                Position = new Vector2(80f, 30f);
                angle = 0.9f;
                break;
            case WeaponType.Dagger:
                _damage = 3;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                _cooldownTime = 2f;
                Position = new Vector2(25f, 25f); 
                break;
            case WeaponType.Axe:
                _damage = 3;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                Position = new Vector2(35f, 60f);
                angle = (float)(1.5*Math.PI);
                break;
        }

        ItemTexture = GetWeaponTexture(content);
    }

    public void UpdateDirection(bool goLeft)
    {
        _goLeft = goLeft;
    }


    public Microsoft.Xna.Framework.Rectangle getWeaponRectangle()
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
    

    public Texture2D GetWeaponTexture(ContentManager content)
    {
        switch (WeaponType)
        {
            case WeaponType.Dagger:
                return content.Load<Texture2D>("weaponDagger");
            case WeaponType.Speer:
                return content.Load<Texture2D>("weaponSpeer");
            case WeaponType.Axe:
                return content.Load<Texture2D>("weaponAxe");
            case WeaponType.Sword:
                return content.Load<Texture2D>("weaponSword");
            default:
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }

    public bool Attack(bool attacking)
    {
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
        if (attacking && angle < 1.0f)
        {
            angle += 0.05f;
            stillAttacking = true;
        }
        else if (!attacking && angle > 0f)
        {
            angle -= 0.05f;

        }
        else if (attacking && angle < 1.0f && _goLeft)
        {
            angle -= 0.1f;
            stillAttacking = true;
        }
        else if (!attacking && angle > 0f && _goLeft)
        {
            angle -= 0.1f;

        }
        float offsetX = 50 * angle;
        Position = _goLeft 
            ? new Vector2(20f - offsetX, 40f) // Bewegung nach links
            : new Vector2(45f + offsetX, 45f); // Bewegung nach rechts
        
        return stillAttacking;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2? position = null, Vector2? ItemOrigin = null,Vector2? scale = null, float? rotation = null, bool effects = false)
    {
        spriteBatch.Draw(
            spriteSheet,
            position ?? Vector2.Zero, // Use Vector2.Zero if position is null
            getWeaponRectangle(),
            krit ? Color.Red : Color.White,
            angle,
            new Microsoft.Xna.Framework.Vector2(
                getWeaponRectangle().Width / 2f,
                getWeaponRectangle().Height / 2f
            ),
            new Vector2(3.0f, 3.0f),
            effects ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
            0.5f
        ); 
    }

    public bool AttackSpeer(bool attacking)
    {

        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && (_goLeft ? Position.X > 40f : Position.X < 120f))
        {
            Position.X += _goLeft ? -2f : 2f;
            stillAttacking = true;
        }
        else if (!attacking && (_goLeft ? Position.X < 80f : Position.X > 80f))
        {
            Position.X -= _goLeft ? 1.5f: -1.5f;
        }
        return stillAttacking;
    }
    
    public bool AttackDagger(bool attacking)
    {
        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && angle < 1.0f)
        {
            angle += 0.1f;
            stillAttacking = true;
        }
        else if (!attacking && angle > 0f)
        {
            angle -= 0.1f;

        }

        float offsetX = 80 * angle;
        Position = _goLeft 
            ? new Vector2(48f - offsetX, 32f) // Bewegung nach links
            : new Vector2(48f + offsetX, 32f); // Bewegung nach rechts
        return stillAttacking;
    }

    public bool AttackAxe(bool attacking)
    {
        float speed = 0f;
        if (_attackSpeed is AttackSpeed.Fast)
        {
            speed = (float)(0.05 * Math.PI);
        }
        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && angle > 2 * Math.PI)
        {
            angle = 0;
        }
        else if (attacking)
        {
            angle += speed;
            stillAttacking = true;
        }
        return stillAttacking;    }
}