using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Schloss;

public class SavedOptionsData
{
    [JsonPropertyName("Full Screen")] public bool FullScreen { get; set; } = false;
    [JsonPropertyName("Screen Brightness")] public float ScreenBrightness { get; set; } = 1;

    
    [JsonPropertyName("InGameVolume")] public int InGamevolume { get; set; } = 50;

    [JsonPropertyName("MusicVolume")] public int MusicVolume { get; set; } = 50;


}