using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;

namespace Schloss;

using System.Text.Json.Serialization;

public class SavedData
{
    [JsonPropertyName("Level")] public int Level { get; set; } = 1;
    
    [JsonPropertyName("Key Count")] public int KeyCount { get; set; } = 0;
    
    [JsonPropertyName("Player Health")] public int PlayerHealth { get; set; } = 100;

    [JsonPropertyName("Current Weapon")] public WeaponType currentWeapon = WeaponType.Sword;
    
    [JsonPropertyName("Current Potion")] public PotionType currentPotion = PotionType.None;
    
    [JsonPropertyName("Current Cast")] public CastType currentCast = CastType.None;

}