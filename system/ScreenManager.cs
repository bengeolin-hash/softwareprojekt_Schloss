using System.Data;
using Microsoft.Xna.Framework;

namespace Schloss;
/*
 * berechnet den angezeigten Bildschirm
 * größtmöglicher Bildschirm in 4:3 Format (change this via "wantedRatio" line 19)
 * stellt Button Positionen zur Verfügung
 */
public class ScreenManager

{
    public static Rectangle currentScreen = new Rectangle(0, 0, 400,300);
    public static Vector2 menuHeadingPosition = new Vector2(195, 10);
    public static int buttonSize = 10;
    

    public static void  Update(int screenWidth, int screenHeight)
    {
        // CURRENT SCREEN
        int wantedRatio = 4/ 3;
        int givenRatio = (screenWidth / screenHeight);
        
        if (wantedRatio > givenRatio)
        {
            // Bild ist breiter als ratio -> Breite anpassen, Höhe zentrieren
            int height = (int)(screenWidth / wantedRatio);
            currentScreen  = new Microsoft.Xna.Framework.Rectangle(0, (screenHeight - height) / 2, screenWidth, height);
        }
        else
        {
            // Bild ist höher als ratio -> Höhe anpassen, Breite zentrieren
            int width = (int)(screenHeight * wantedRatio);
            currentScreen = new Microsoft.Xna.Framework.Rectangle((screenWidth - width) / 2, 0, width, screenHeight);
        }
        // WORLD
        // BUTTONS
        // size
        
        // menu heading
        menuHeadingPosition.X = currentScreen.X / 2 - buttonSize;
        menuHeadingPosition.Y = buttonSize;
        // other positions
        

    }
    

}