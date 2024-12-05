using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace Schloss.data_layer;

// available: door, sword, axe, speer, dagger, steps, ice-potion, fire-potion, dringing(heiltrank)

public class SoundManager
{
    private ContentManager _content;
    private Dictionary<string, SoundEffect> _soundEffects;
    public bool muted;

    public SoundManager(ContentManager content)
    {
        _content = content;
        _soundEffects = new Dictionary<string, SoundEffect>
        {
            { "door", _content.Load<SoundEffect>("Sounds/door") },
            { "sword", _content.Load<SoundEffect>("Sounds/sword") },
            { "dagger", _content.Load<SoundEffect>("Sounds/dagger") },
            { "speer", _content.Load<SoundEffect>("Sounds/speer") },
            { "ice", _content.Load<SoundEffect>("Sounds/ice") },
            { "fire", _content.Load<SoundEffect>("Sounds/fire") },
            { "steps", _content.Load<SoundEffect>("Sounds/footstep_normal") },
            { "shot", _content.Load<SoundEffect>("Sounds/shot1") }
        };
    }

    public SoundEffect GetSound(string name)
    {
        if (_soundEffects.TryGetValue(name, out var sound))
        {
            return sound;
        }

        throw new KeyNotFoundException($"Sound '{name}' not found!");
    }

    public void PlaySound(string name)
    {
        var sound = GetSound(name);
        
        if (muted == false)
        {
            Console.WriteLine($"NOT MUTED!' {name}'");
            sound.Play();
        }
        else
        {
            Console.WriteLine($"MUTED!' {name}'");
        }
            
    }

    public void WeaponAttack(WeaponType weaponType)
    {
        switch (weaponType)
        {
            case WeaponType.None:
                break;
            case WeaponType.Sword:
                PlaySound("sword");
                break;
            case WeaponType.Speer:
                PlaySound("speer");
                break;
            case WeaponType.Dagger:
                PlaySound("dagger");
                break;
            case WeaponType.Axe:
                PlaySound("dagger");
                break;
        }
    }
    public void CastAttack(CastType castType)
    {
        switch (castType)
        {
            case CastType.None:
                break;
            case CastType.Fire:
                PlaySound("fire");
                break;
            case CastType.Ice:
                PlaySound("ice");
                break;
            case CastType.Ghost:
                //PlaySound("ghost");
                break;
        }
    } 
}