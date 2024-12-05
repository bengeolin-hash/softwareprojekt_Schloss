using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Schloss;

public class SavedOptionsData
{
    [JsonPropertyName("Full Screen")] public bool fullScreen { get; set; } = false;
    [JsonPropertyName("Muted")] public bool muted { get; set; } = false;


}