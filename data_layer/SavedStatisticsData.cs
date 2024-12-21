using System.Text.Json.Serialization;

namespace Schloss.data_layer;

public class SavedStatisticsData
{
    
    [JsonPropertyName("Schaden gemacht")] public float DmgDone { get; set; } = 0; // DmgDone / Schaden gemacht
    [JsonPropertyName("Schaden erhalten")] public float DmgTaken { get; set; } = 0; // DmgTaken / Schaden erhalten
    [JsonPropertyName("Durchschnittliche Level-Zeit")] public float AverageLevelTime { get; set; } = 0; // AvarageLevelTime / Durchschnittliche Zeit in einer Ebene
    [JsonPropertyName("Schnellstes Level")] public float FastestLevelTime { get; set; } = 0; // FastestLevelTime / Schnellste Zeit in einer Ebene
    [JsonPropertyName("Raetsel erledigt")] public int RaetselDone { get; set; } = 0; // RaetselDone / Anzahl Rätsel gelöst
    [JsonPropertyName("Erledigte Level")] public int LevelFinished { get; set; } = 0; // LevelFinished / Antahl beendeter Ebenen
    [JsonPropertyName("Schluessel gesammelt")] public int CountKeys { get; set; } = 0; // KeysCollected / Anzahl bisher gesammelter Schlüssel
    [JsonPropertyName("Gegner getoetet")] public int EnemiesKilled { get; set; } = 0; // EnemysKilled / Anzahl erledigter Gegner bisher
    
}