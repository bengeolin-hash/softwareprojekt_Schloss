using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class SavedOptionsData
{
    [JsonPropertyName("Full Screen")] public bool FullScreen { get; set; } = false;
    [JsonPropertyName("Screen Brightness")] public float ScreenBrightness { get; set; } = 1;

    
    [JsonPropertyName("InGameVolume")] public int InGamevolume { get; set; } = 50;

    [JsonPropertyName("MusicVolume")] public int MusicVolume { get; set; } = 50;

    [JsonPropertyName("Controls")] public Dictionary<string, Keys> KeyBindings { get; set; }= new Dictionary<string, Keys>
    {
        { "Nach oben", Keys.W },
        { "Nach unten", Keys.S },
        { "Nach links", Keys.A },
        { "Nach rechts", Keys.D },
        { "Heiltrank", Keys.H },
        { "Zauber", Keys.C },
        { "Truhe öffnen", Keys.E },
        { "Item aufheben", Keys.F },
        { "Zum nächsten Level", Keys.E },
        { "Dash", Keys.LeftControl },
        { "Raum wechseln", Keys.Space},
        { "Geist rufen", Keys.G }
    };
 

}