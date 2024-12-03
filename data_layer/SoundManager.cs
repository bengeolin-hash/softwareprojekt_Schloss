using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace Schloss.data_layer;

// available: door, sword, axe, speer, dagger, steps, ice-potion, fire-potion, dringing(heiltrank)

public class SoundManager
{
    private ContentManager _content;
    private Dictionary<string, SoundEffect> _soundEffects;

    public void Initialize(ContentManager content)
    {
        _content = content;
        _soundEffects = new Dictionary<string, SoundEffect>
        {
            { "door", _content.Load<SoundEffect>("Sounds/door.mp3") },
            { "sword", _content.Load<SoundEffect>("Sounds/sword.mp3") },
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
        sound.Play();
    }
}