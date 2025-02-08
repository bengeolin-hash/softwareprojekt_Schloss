namespace Schloss;

public enum Scenes
{
    
    /*
     Hier stehen alle verschiedenen Scenes, in die wir wechseln können,
     ansprechbar über die in Game1.cs initialisierte SceneClass _activeScene
     
     LEVEL = Hauptraum
     ROOM = Nebenraum
     (Rest selbsterklärend.)
     */
    
    MAINMENU,
    ACHIEVEMENTS,
    STATISTICS,
    OPTIONS,
    LEVEL,
    ROOM,
    GAMEOVER,
    GAMEWON,
    PUZZLE,
    CONTROLS,
    PAUSE,
    EXPLANATION,
    TECHDEMO,
    INTRO,
    EXIT,
    OUTRO
};

public class ScenesClass
{
    public Scenes activeScene;

    public ScenesClass(Scenes activeScene)
    {
        this.activeScene = activeScene;
    }
    
}
