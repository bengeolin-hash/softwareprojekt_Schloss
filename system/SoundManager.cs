using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Schloss;

// available: door, sword, axe, speer, dagger, steps, ice-potion, fire-potion, dringing(heiltrank)

public class SoundManager
{
    public readonly Dictionary<string, SoundEffectInstance> _environmentSoundEffects;
    public readonly Dictionary<WeaponType, SoundEffectInstance> _weaponSoundEffects;
    public readonly Dictionary<string, Song> _songsDictionary;
    public static Song _backgroundMusic;

    public SoundManager()
    {
        _environmentSoundEffects = new Dictionary<string, SoundEffectInstance>
        {
            { "door", Globals.Content.Load<SoundEffect>("Sounds/door").CreateInstance() },
            { "steps", Globals.Content.Load<SoundEffect>("Sounds/footstep_normal").CreateInstance() },
            { "fire", Globals.Content.Load<SoundEffect>("Sounds/fire").CreateInstance() },
            { "magic", Globals.Content.Load<SoundEffect>("Sounds/MagicProjectile").CreateInstance() },
            { "footstep", Globals.Content.Load<SoundEffect>("Sounds/footstep_normal").CreateInstance() },
        };

        _songsDictionary = new Dictionary<string, Song>
        {
            { "puzzle", Globals.Content.Load<Song>("Sounds/music_puzzlegame") },
            { "ambient", Globals.Content.Load<Song>("backgroundMusic") }
        };

        _weaponSoundEffects = new Dictionary<WeaponType, SoundEffectInstance>
        {
            { WeaponType.Sword, Globals.Content.Load<SoundEffect>("Sounds/sword").CreateInstance() },
            { WeaponType.Dagger, Globals.Content.Load<SoundEffect>("Sounds/dagger").CreateInstance() },
            { WeaponType.Speer, Globals.Content.Load<SoundEffect>("Sounds/speer").CreateInstance() },
            { WeaponType.Axe, Globals.Content.Load<SoundEffect>("Sounds/speer").CreateInstance() }
        };
    }

    public void Update()
    {
        foreach (var sound in _weaponSoundEffects)
        {
            sound.Value.Volume = Math.Min(Globals.SavedOptionsData.InGamevolume / 100f, 2.5f / 100f);
        }

        foreach (var sound in _environmentSoundEffects)
        {
            sound.Value.Volume = Math.Min(Globals.SavedOptionsData.InGamevolume / 100f, 2.5f / 100f);
        }

        MediaPlayer.Volume = Math.Min(Globals.SavedOptionsData.MusicVolume / 100f, 2.5f / 100f);    }
}