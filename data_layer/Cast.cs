using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Cast : Item
{
    public CastType CastType;
    public float angle = 0f;
    public Vector2 position = new Vector2(0, 0);
    public int _damage;
    public int _range;
    public AttackSpeed _attackSpeed;

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Cast(CastType castType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
    {
        CastType = castType;
        ItemType = ItemType.Cast;

        switch (CastType)
        {
            case CastType.None:
                _damage = 0;
                _attackSpeed = AttackSpeed.Slow;
                _range = 0;
                break;
            case CastType.Fire:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case CastType.Ice:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 15;
                position = new Vector2(80f, 30f);
                angle = 0.9f;
                break;
            case CastType.Ghost:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 10;
                position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture(content);
    }

    public Texture2D GetCastTexture(ContentManager content)
    {
        switch (CastType)
        {
            case CastType.Fire:
                return content.Load<Texture2D>("Projektil");
            case CastType.Ice:
                return content.Load<Texture2D>("Projektil");
            case CastType.Ghost:
                return content.Load<Texture2D>("Projektil");
            default:
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }

    public bool Attack(bool attacking)
    {
        switch (CastType)
        {
            case CastType.None:
                return false;
            case CastType.Fire:
                return AttackFire(attacking);
            case CastType.Ice:
                return AttackIce(attacking);
            case CastType.Ghost:
                return AttackGhost(attacking);
        }

        return false;
    }

    public bool AttackFire(bool attacking)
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

    public bool AttackIce(bool attacking)
    {

        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && position.X < 120f)
        {
            position.X += 2f;
            stillAttacking = true;
        }
        else if (!attacking && position.X > 80f)
        {
            position.X -= 1.5f;

        }
        return stillAttacking;
    }
    
    public bool AttackGhost(bool attacking)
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

        position = new Vector2(48f + 80 * angle, 32f);
        return stillAttacking;
    }

    public bool AttackAxe(bool attacking)
    {
        float speed = 0f;
        if (_attackSpeed is AttackSpeed.Fast)
        {
            speed = (float)(0.05*Math.PI);
        }
        bool stillAttacking = false;
        // change angle and return if still executing an attack
        if (attacking && angle > 2*Math.PI)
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