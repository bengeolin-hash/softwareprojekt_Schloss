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
    PUZZLE,
    CONTROLS,
    PAUSE,
    EXPLANATION,
    EXIT
};

public class ScenesClass
{
    public Scenes activeScene;

    public ScenesClass(Scenes activeScene)
    {
        this.activeScene = activeScene;
    }
    public static Microsoft.Xna.Framework.Rectangle CalculateScreenRectangle(int imageWidth, int imageHeight, int screenWidth, int screenHeight)
    {


        // Zielrechteck berechnen, um das Bild proportional zu skalieren
        Microsoft.Xna.Framework.Rectangle destinationRectangle;
        float imageAspectRatio = imageWidth / (float)imageHeight;
        float screenAspectRatio = screenWidth / (float)screenHeight;

        if (imageAspectRatio > screenAspectRatio)
        {
            // Bild ist breiter als 4:3 -> Breite anpassen, Höhe zentrieren
            int width = screenWidth;
            int height = (int)(screenWidth / imageAspectRatio);
            int offsetY = (screenHeight - height) / 2;
            destinationRectangle = new Microsoft.Xna.Framework.Rectangle(0, offsetY, width, height);
        }
        else
        {
            // Bild ist höher als 4:3 -> Höhe anpassen, Breite zentrieren
            int height = screenHeight;
            int width = (int)(screenHeight * imageAspectRatio);
            int offsetX = (screenWidth - width) / 2;
            destinationRectangle = new Microsoft.Xna.Framework.Rectangle(offsetX, 0, width, height);
        }

        return destinationRectangle;    
    }
}
