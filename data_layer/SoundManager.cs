using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace Schloss.data_layer;

// available: door, sword, axe, speer, dagger, steps, ice-potion, fire-potion, dringing(heiltrank)

public class SoundManager
{
    private ContentManager _content;
    private Dictionary<string, SoundEffect> _soundEffects;
    public bool InGameMuted;
    public Dictionary<WeaponType,SoundEffect> _weaponSoundEffects;
    public Dictionary<string,SoundEffect> _environmentSoundEffects;
    private static Song _backgroundMusic; 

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
            { "shot", _content.Load<SoundEffect>("Sounds/shot1") }
        };
        
        _backgroundMusic = _content.Load<Song>("backgroundMusic");
        _environmentSoundEffects = new Dictionary<string, SoundEffect>
        {
            { "door", _content.Load<SoundEffect>("Sounds/door") },
            { "steps", _content.Load<SoundEffect>("Sounds/footstep_normal") },
        };
        
        _weaponSoundEffects = new Dictionary<WeaponType, SoundEffect>
        {
            { WeaponType.Sword, _content.Load<SoundEffect>("Sounds/sword") },
            { WeaponType.Dagger, _content.Load<SoundEffect>("Sounds/dagger") },
            { WeaponType.Speer, _content.Load<SoundEffect>("Sounds/speer") },
            { WeaponType.Axe, _content.Load<SoundEffect>("Sounds/speer") }
        };
    }

    public void PlayBackgroundMusic()
    {
        MediaPlayer.IsRepeating = true;
        if (!InGameMuted)
            MediaPlayer.Play(_backgroundMusic);
        else
        {
            MediaPlayer.Stop();
        }
    }

    public bool checkIfBackgroundMusicIsMuted()
    {
        return InGameMuted;
    }
    
    public void PlaySound(SoundEffect sound)
    {
        // var sound = GetSound(name);
        if (InGameMuted == false)
        {
            sound.Play();
            Console.WriteLine(InGameMuted);
        }
    }
    
/*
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
    } */
}