using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Schloss;

public class SavedOptionsData
{
    [JsonPropertyName("Player Name")] public bool fullScreen { get; set; } = false;
    
}