using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Schloss.data;

public class SavedOptionsData
{
    [JsonPropertyName("Full Screen")] public bool FullScreen { get; set; } = false;
    
    [JsonPropertyName("Muted")] public bool Muted { get; set; } = false;

    [JsonPropertyName("Music Muted")] public bool MusicMuted { get; set; } = false;
    
    [JsonPropertyName("InGameVolume")] public int InGamevolume { get; set; } = 50;

    [JsonPropertyName("MusicVolume")] public int MusicVolume { get; set; } = 50;


}