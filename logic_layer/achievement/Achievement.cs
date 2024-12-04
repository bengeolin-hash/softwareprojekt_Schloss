namespace Schloss.logic_layer;
using System;
using System.Collections.Generic;

public class Achievement
{
    public string Id { get; set; } // Eindeutige ID
    public string Title { get; set; } // Achievement Name
    public string Description { get; set; } // Beschreibung
    public bool IsCompleted { get; set; } // Ob Achievement abgeschlossen ist
    public int CurrentProgress { get; set; } = 0; // Aktueller Fortschritt
    public int TargetProgress { get; set; } = 0; // Zielwert (für einfache Achievements)
    public List<Stage> Stages { get; set; } = new(); // Liste der Stufen

    // Fortschritt aktuellen Stufen
    public bool UpdateProgress(int progressToAdd)
    {
        if (Stages.Count > 0) // Stufenbasiertes Achievement
        {
            return UpdateStageProgress(progressToAdd);
        }
        else // Einfaches Achievement
        {
            CurrentProgress += progressToAdd;
            if (CurrentProgress >= TargetProgress)
            {
                IsCompleted = true;
                CurrentProgress = TargetProgress; // Nicht über Ziel hinausgehen
                return true;
            }

            return false;
        }
    }

    public class Stage
    {
        public int StageNr { get; set; } // Stufen-Nummer
        public int TargetProgress { get; set; } // Zielwert
        public int CurrentProgress { get; set; } = 0; // Aktueller Fortschritt
        public string Description { get; set; } // Beschreibung
    }

    private bool UpdateStageProgress(int progressToAdd)
    {
        if (IsCompleted || Stages.Count == 0) return false;

        var currentStage = Stages[CurrentProgress];
        currentStage.CurrentProgress += progressToAdd;

        if (currentStage.CurrentProgress >= currentStage.TargetProgress)
        {
            CurrentProgress++;
            if (CurrentProgress >= Stages.Count) // Alle Stufen abgeschlossen
            {
                IsCompleted = true;
                return true;
            }
        }

        return false;
    }
}