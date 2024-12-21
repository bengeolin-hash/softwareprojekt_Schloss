using System.Text.Json.Serialization;

namespace Schloss.data_layer;

public class SavedStatisticsData
{
    [JsonPropertyName("Schluessel gesammelt")] public int CountKeys { get; set; } = 0;
}