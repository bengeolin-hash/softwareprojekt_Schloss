using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;

namespace Schloss;

using System.Text.Json.Serialization;

public class SavedData
{
    [JsonPropertyName("Player Name")] public string PlayerName { get; set; } = "Select a name";

    [JsonPropertyName("Enemies Killed")] public int EnemiesKilled { get; set; } = 0;

    [JsonPropertyName("Player Level")] public int PlayerLevel { get; set; } = 1;

    [JsonPropertyName("Distance Travelled")]
    public int DistanceRun { get; set; } = 0;

    [JsonPropertyName("X Position of the Player")] public float X_position { get; set; } = 0;
    [JsonPropertyName("Y Position of the Player")] public float Y_position { get; set; } = 0;
    
    
}