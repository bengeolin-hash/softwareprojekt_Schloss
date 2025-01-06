using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;

namespace Schloss;

using System.Text.Json.Serialization;

public class SavedData
{
    [JsonPropertyName("Level")] public int Level { get; set; } = 1;
    
    [JsonPropertyName("X Position of the World")] public float X_position { get; set; } = 0;
    
    [JsonPropertyName("Y Position of the World")] public float Y_position { get; set; } = 0;
    
    [JsonPropertyName("Key Count")] public int KeyCount { get; set; } = 0;
    
    [JsonPropertyName("Player Health")] public int PlayerHealth { get; set; } = 100;
}