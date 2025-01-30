using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;

namespace Schloss;


using System.Text.Json.Serialization;

public class SavedData
{
    [JsonPropertyName("Level")] public int Level { get; set; } = 1;
    
    [JsonPropertyName("First Playthrough")] public bool FirstPlaythrough { get; set; } = true;
    
    [JsonPropertyName("Key Count")] public int KeyCount { get; set; } = 0;
    
    [JsonPropertyName("Trude Key Count")] public int TrudeKeyCount { get; set; } = 0;
    
    [JsonPropertyName("Player Health")] public int PlayerHealth { get; set; } = 100;

    // Inventar
    [JsonPropertyName("Current Weapon")] public WeaponType CurrentWeapon  { get; set; }= WeaponType.Sword;
    
    [JsonPropertyName("Current Potion")] public PotionType CurrentPotion  { get; set; }= PotionType.None;
    
    [JsonPropertyName("Current Cast")] public CastType CurrentCast  { get; set; } = CastType.None;

}