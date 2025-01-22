using System;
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
    public static Rectangle prevScreen = new Rectangle(0, 0, 800,480);
    public static Rectangle currentScreen = new Rectangle(0, 0, 800,480);
    public static Vector2 currentCenter = new Vector2(400, 240);
    public static Vector2 referenceResolution = new Vector2(800, 480); // Ursprüngliche Auflösung
    public static float scaleFactor = 1f; // Skalierungsfaktor
    public static Vector2 buttonSizeBase = new Vector2(150, 50);
    public static Vector2 buttonSize = new Vector2(150, 50);
    public static int gapBetweenButtons = 10;
    public static Vector2 menuHeadingPosition = new Vector2(395, 10);
    

    public static void  Update(int screenWidth, int screenHeight)
    {
        // CURRENT SCREEN
        prevScreen = currentScreen;
        float wantedRatio = 5f / 3f; // Ensure floating-point division
        float givenRatio = (float)screenWidth / screenHeight; // Cast to float for proper ratio comparison

        if (wantedRatio > givenRatio)
        {
            // Bild ist breiter als ratio -> Breite anpassen, Höhe zentrieren
            int height = (int)(screenWidth / wantedRatio);
            currentScreen = new Microsoft.Xna.Framework.Rectangle(0, (screenHeight - height) / 2, screenWidth, height);
        }
        else
        {
            // Bild ist höher als ratio -> Höhe anpassen, Breite zentrieren
            int width = (int)(screenHeight * wantedRatio);
            currentScreen = new Microsoft.Xna.Framework.Rectangle((screenWidth - width) / 2, 0, width, screenHeight);
        }
        currentCenter = new Vector2(currentScreen.X + currentScreen.Width / 2f, currentScreen.Y + currentScreen.Height / 2f);
        Console.WriteLine($"chenged current center to {currentCenter}");
        scaleFactor = (float)currentScreen.Width / 800f;
        buttonSize = buttonSizeBase * scaleFactor;

        gapBetweenButtons = (int)(buttonSize.Y / 4);

        // WORLD
        // BUTTONS
        // size
        
        // menu heading
        menuHeadingPosition.X = currentScreen.X / 2 - buttonSize.X;
        menuHeadingPosition.Y = currentScreen.Y + buttonSize.Y / 2;
        // other positions
        

    }

    public static void ScreenWasAdjusted()
    {
        prevScreen = currentScreen;
    }
    
}