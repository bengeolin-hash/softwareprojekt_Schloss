using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Weapon : Item
{
    public WeaponType WeaponType;
    public float angle = 0f;
    public Vector2 position = new Vector2(0, 0);
    private int _damage;
    private int _range;
    private AttackSpeed _attackSpeed;

    enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Weapon(WeaponType weaponType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
    {
        WeaponType = weaponType;
        ItemType = ItemType.Weapon;

        switch (weaponType)
        {
            case WeaponType.None:
                _damage = 0;
                _attackSpeed = AttackSpeed.Slow;
                _range = 0;
                break;
            case WeaponType.Sword:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case WeaponType.Speer:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 15;
                break;
            case WeaponType.Dagger:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 10;
                break;
            case WeaponType.Axe:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                break;
        }

        ItemTexture = GetWeaponTexture(content);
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

    public bool Attack(bool attacking, WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.None:
                return false;
            case WeaponType.Sword:
                return AttackSword(attacking);
            case WeaponType.Speer:
                return AttackSpeer(attacking);
            case WeaponType.Dagger:
                return AttackDagger(attacking);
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

        position = new Vector2(48f+50*angle, 32f);
        return stillAttacking;
    }

    public bool AttackSpeer(bool attacking)
    {
        return false;
    }

    public bool AttackDagger(bool attacking)
    {
        return false;
    }
}