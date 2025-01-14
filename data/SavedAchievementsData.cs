using System.Text.Json.Serialization;

namespace Schloss;

public class 
    SavedAchievementsData
{
    [JsonPropertyName("Lichtgeschwindigkeit")] public bool Lichtgeschwindigkeit { get; set; } = false;
    [JsonPropertyName("Unantastbar")] public bool Unantastbar { get; set; } = false;
    [JsonPropertyName("RaetselmeisterI")] public bool RaeselmeisterI { get; set; } = false;
    [JsonPropertyName("RaetselmeisterII")] public bool RaeselmeisterII { get; set; } = false;
    [JsonPropertyName("RaetselmeisterIII")] public bool RaeselmeisterIII { get; set; } = false;
    [JsonPropertyName("Kampflustig")] public bool Kampflustig { get; set; } = false;
    [JsonPropertyName("Geschwindigkeit ist alles")] public bool GescheindigkeitIstAlles { get; set; } = false;
    [JsonPropertyName("Champion")] public bool Champion { get; set; } = false;
}