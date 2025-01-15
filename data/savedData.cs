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
    
    [JsonPropertyName("Key Count")] public int KeyCount { get; set; } = 0;
    
    [JsonPropertyName("Player Health")] public int PlayerHealth { get; set; } = 100;

    // Inventar
    
    [JsonPropertyName("Current Weapon")] public WeaponType CurrentWeapon  { get; set; }= WeaponType.Sword;
    
    [JsonPropertyName("Current Potion")] public PotionType CurrentPotion  { get; set; }= PotionType.None;
    
    [JsonPropertyName("Current Cast")] public CastType CurrentCast  { get; set; } = CastType.None;

    // Zustand der Kisten in einer verschachtelten Struktur
    /*
     * Level-ID (z. B. “Level1”) -> Raum-ID (z. B. “Room1”) -> Kisten-ID (z. B. “Chest1”) -> Zustand (true für geöffnet, false für geschlossen).
     */
    [JsonPropertyName("Chest States")]
    public Dictionary<int, Dictionary<int, Dictionary<int, bool>>> ChestStates { get; set; } =
        new Dictionary<int, Dictionary<int, Dictionary<int, bool>>>();
}