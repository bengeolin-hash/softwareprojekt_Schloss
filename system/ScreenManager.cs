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
    public static int spaceBetweenTextLines = 10;

    public static Vector2 menuHeadingPosition = new Vector2(395, 10);
    
    // Button Positions (can be used in the scenes
    /*
     * 1 2 3
     *     4
     *     ...
     *     9
     */
    public static Vector2 Pos1 = new Vector2(50, 20);
    public static Vector2 Pos2 = new Vector2(225, 20);
    public static Vector2 Pos3 = new Vector2(600, 20);
    public static Vector2 Pos4 = new Vector2(600, 80);
    public static Vector2 Pos5 = new Vector2(600, 140);
    public static Vector2 Pos6 = new Vector2(600, 200);
    public static Vector2 Pos7 = new Vector2(600, 260);
    public static Vector2 Pos8 = new Vector2(600, 320);
    public static Vector2 Pos9 = new Vector2(600, 380);
    
    

    public static void Update(int screenWidth, int screenHeight)
    {
        // Font needs to be adjusted
        Globals.AdjustFont();
        spaceBetweenTextLines = (int)(Globals.CurrentFont.MeasureString("A").Y);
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
        scaleFactor = (float)currentScreen.Width / 800f;
        Console.WriteLine($"scale factor: {scaleFactor}");
        buttonSize = (buttonSizeBase * scaleFactor);
        Console.WriteLine($"scale factor: {buttonSize}");
        gapBetweenButtons = (int)(buttonSize.Y / 4);
        

        // WORLD
        // BUTTONS
         Pos1 = new Vector2((int)(currentScreen.X+buttonSize.X*0.25), currentScreen.Y +gapBetweenButtons*2);
         Pos2 = new Vector2(currentCenter.X-buttonSize.X / 2, Pos1.Y);
        Pos3 = new Vector2(currentScreen.X + currentScreen.Width-(int)(buttonSize.X*1.5), Pos1.Y);
        Pos4 = new Vector2(Pos3.X, Pos3.Y+buttonSize.Y+ gapBetweenButtons);
         Pos5 = new Vector2(Pos3.X, Pos4.Y+buttonSize.Y+gapBetweenButtons);
         Pos6 = new Vector2(Pos3.X, Pos5.Y+buttonSize.Y+gapBetweenButtons);
        Pos7 = new Vector2(Pos3.X, Pos6.Y+buttonSize.Y+gapBetweenButtons);
        Pos8 = new Vector2(Pos3.X, Pos7.Y+buttonSize.Y+gapBetweenButtons);
        Pos9 = new Vector2(Pos3.X, Pos8.Y+buttonSize.Y+gapBetweenButtons);
        // size
        
        // menu heading
        menuHeadingPosition.X = currentScreen.X / 2 - buttonSize.X;
        menuHeadingPosition.Y = currentScreen.Y + buttonSize.Y / 2;
        // other positions
        
        //SZENES
        UpdateSzenes();
    }

    private static void UpdateSzenes()
    {
        /*
        AchievementsScene.UpdateButtons();
        Controls.UpdateButtons();
        ExplanationScene.UpdateButtons();
        GameOverScene.UpdateButtons();
        MainMenuScene.UpdateButtons();
        OptionsScene.UpdateButtons();
        PauseScene.UpdateButtons();
        StatisticsScene.UpdateButtons();
        */
    }

    public static void ScreenWasAdjusted()
    {
        prevScreen = currentScreen;
    }
    
}