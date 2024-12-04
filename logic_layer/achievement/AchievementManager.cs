namespace Schloss.logic_layer
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using Schloss.logic_layer; // benötigt für AchievementManager

    public class AchievementManager
    {
        public List<Achievement> achievements { get; private set; }
        private string saveFilePath = "Achievement.json"; // JSON-Datei auf den neuen Namen anpassen

        // Achievements initialisieren (z. B. am Anfang des Spiels)
        public void InitializeAchievements()
        {
            if (File.Exists(saveFilePath))
            {
                // Laden aus JSON-Datei
                LoadAchievements();
            }
            else
            {
                // Neue Achievements hinzufügen, wenn keine Datei existiert
                AddDefaultAchievements();
                SaveAchievements();
            }
        }

        // Fortschritt eines Achievements aktualisieren
        public void UpdateAchievement(string id, int progress)
        {
            var achievement = achievements.Find(a => a.Id == id); // Suche Achievement
            if (achievement != null)
            {
                bool completedStage = achievement.UpdateProgress(progress); // Fortschritt aktualisieren
                if (completedStage)
                    Console.WriteLine($"Achievement \"{achievement.Title}\" Stufe {achievement.CurrentProgress} abgeschlossen!");
                SaveAchievements();
            }
            else
            {
                Console.WriteLine($"Achievement mit ID \"{id}\" nicht gefunden.");
            }
        }

        // Achievements in JSON speichern
        public void SaveAchievements()
        {
            string json = JsonSerializer.Serialize(achievements, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(saveFilePath, json); // In Datei speichern
            Console.WriteLine($"Achievements wurden erfolgreich gespeichert! ({DateTime.Now})");

        }

        // Achievements aus JSON laden
        public void LoadAchievements()
        {
            string json = File.ReadAllText(saveFilePath); // JSON lesen
            achievements = JsonSerializer.Deserialize<List<Achievement>>(json) ?? new List<Achievement>();
        }

        // Standard-Achievements hinzufügen (nur beim ersten Start)
        private void AddDefaultAchievements()
        {
            achievements = new List<Achievement>(); // Liste initialisieren

            achievements.Add(new Achievement
            {
                Id = "lightspeed",
                Title = "Lichtgeschwindigkeit",
                Description = "Schließe eine Ebene ab, bevor der Timer abgelaufen ist.",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage { StageNr = 1, Description = "Alle Achievements sammeln.", TargetProgress = 1 }
                }
            });
                achievements.Add(new Achievement
                {
                Id = "untouchable",
                Title = "Unantastbar",
                Description = "Sammle alle Schlüssel in einer Ebene, ohne von einem Gegner getroffen zu werden",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage
                        { StageNr = 1, Description = "Alle Achievements sammeln.", TargetProgress = 1 }
                } 
            });

            achievements.Add(new Achievement
            {
                Id = "raetselmeister",
                Title = "Rätselmeister",
                Description = "Löse eine bestimmte Anzahl Mini-Rätsel erfolgreich.",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage { StageNr = 1, Description = "Löse 5 Mini-Rätsel.", TargetProgress = 5 },
                    new Achievement.Stage { StageNr = 2, Description = "Löse 10 Mini-Rätsel.", TargetProgress = 10 },
                    new Achievement.Stage { StageNr = 3, Description = "Löse 15 Mini-Rätsel.", TargetProgress = 15 }
                }
            });

            achievements.Add(new Achievement
            {
                Id = "kampflustig",
                Title = "Kampflustig",
                Description = "Besiege alle Gegner in einer Ebene.",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage { StageNr = 1, Description = "Alle Achievements sammeln.", TargetProgress = 1 }
                }
            });
            
            achievements.Add(new Achievement
            {
                Id = "geschwindigkeit_ist_alles",
                Title = "Geschwindigkeit_ist_alles",
                Description = "Beende eine Ebene in der Hälfte der gegebenen Zeit.",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage { StageNr = 1, Description = "Alle Achievements sammeln.", TargetProgress = 1 }
                }
            });

            achievements.Add(new Achievement
            {
                Id = "champion",
                Title = "Champion",
                Description = "Sammle alle Achievements.",
                Stages = new List<Achievement.Stage>
                {
                    new Achievement.Stage { StageNr = 1, Description = "Alle Achievements sammeln.", TargetProgress = 1 }
                }
            });
        }
    }
}
