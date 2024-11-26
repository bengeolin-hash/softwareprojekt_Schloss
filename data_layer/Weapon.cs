using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Weapon : Item
{
    public WeaponType WeaponType;
    public int _damage;
    public int _range;
    public AttackSpeed _attackSpeed;

    public enum AttackSpeed
    {
        Fast,  Medium, Slow 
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
            case WeaponType.Dagger:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                break;
            case WeaponType.Axe:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                break;
            case WeaponType.Sword:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 100;
                break;
            case WeaponType.Speer:
                _damage = 100;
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
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");        }
    }
}