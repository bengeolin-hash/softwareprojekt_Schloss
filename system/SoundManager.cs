using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Schloss;

// available: door, sword, axe, speer, dagger, steps, ice-potion, fire-potion, dringing(heiltrank)

public class SoundManager
{
    public readonly Dictionary<string, SoundEffectInstance> EnvironmentSoundEffects;
    public readonly Dictionary<WeaponType, SoundEffectInstance> WeaponSoundEffects;
    public readonly Dictionary<string, Song> SongsDictionary;
    public static Song BackgroundMusic;

    public SoundManager()
    {
        EnvironmentSoundEffects = new Dictionary<string, SoundEffectInstance>
        {
            { "door", Globals.Content.Load<SoundEffect>("Sounds/door").CreateInstance() },
            { "steps", Globals.Content.Load<SoundEffect>("Sounds/footstep_normal").CreateInstance() },
            { "fire", Globals.Content.Load<SoundEffect>("Sounds/fire").CreateInstance() },
            { "magic", Globals.Content.Load<SoundEffect>("Sounds/MagicProjectile").CreateInstance() },
            { "footstep", Globals.Content.Load<SoundEffect>("Sounds/footstep_normal").CreateInstance() },
            { "levelup", Globals.Content.Load<SoundEffect>("Sounds/sound_levelup").CreateInstance() },
            { "achievement", Globals.Content.Load<SoundEffect>("Sounds/sound_achievement").CreateInstance() },
            { "bookpickup", Globals.Content.Load<SoundEffect>("Sounds/sound_bookpickup").CreateInstance() },
            { "donewithstuff", Globals.Content.Load<SoundEffect>("Sounds/sound_donewithstuff").CreateInstance() },
            { "eating", Globals.Content.Load<SoundEffect>("Sounds/sound_eating").CreateInstance() },
            { "enemydead", Globals.Content.Load<SoundEffect>("Sounds/sound_enemy_dead").CreateInstance() },
            { "erfolg", Globals.Content.Load<SoundEffect>("Sounds/sound_erfolg").CreateInstance() }
        };

        SongsDictionary = new Dictionary<string, Song>
        {
            { "puzzle", Globals.Content.Load<Song>("Sounds/musik_bedohlich_puzzle") },
            { "ambient", Globals.Content.Load<Song>("backgroundMusic") },
            { "heiterbauern", Globals.Content.Load<Song>("Sounds/musik_heiter_bauern") },
            { "heiterburgfest", Globals.Content.Load<Song>("Sounds/musik_heiter_burgfest") },
            { "endboss", Globals.Content.Load<Song>("Sounds/musik_endboss") }
        };

        WeaponSoundEffects = new Dictionary<WeaponType, SoundEffectInstance>
        {
            { WeaponType.Sword, Globals.Content.Load<SoundEffect>("Sounds/sword").CreateInstance() },
            { WeaponType.Dagger, Globals.Content.Load<SoundEffect>("Sounds/dagger").CreateInstance() },
            { WeaponType.Speer, Globals.Content.Load<SoundEffect>("Sounds/speer").CreateInstance() },
            { WeaponType.Axe, Globals.Content.Load<SoundEffect>("Sounds/speer").CreateInstance() }
        };
    }

    public void Update()
    {
        foreach (var sound in WeaponSoundEffects)
        {
            sound.Value.Volume = Math.Min(Globals.SavedOptionsData.InGamevolume / 100f, 2.5f / 100f);
        }

        foreach (var sound in EnvironmentSoundEffects)
        {
            sound.Value.Volume = Math.Min(Globals.SavedOptionsData.InGamevolume / 100f, 2.5f / 100f);
        }

        MediaPlayer.Volume = Math.Min(Globals.SavedOptionsData.MusicVolume / 100f, 2.5f / 100f);    }
}