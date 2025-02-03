using System; // Für Math
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics; // Für Dictionary
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input; // Für due Mausabfrage
using Vector2 = Microsoft.Xna.Framework.Vector2;
using System.Collections.Generic;
using System.Diagnostics; // Für List
using System.Linq; // Für .Avarage() und .Min() bei Listen
using System.IO;
using System.Runtime.CompilerServices; // Fürs Speichern und Json
using System.Text.Json; // Fürs Speichern und Json


namespace Schloss;


/*
    Achievements aus GDD:
    
    [eingebaut] (1) Lichtgeschwindigkeit         Schließe eine Ebene ab, bevor der Timer abgelaufen ist.
    [eingebaut] (2) Unantastbar                  Sammle alle Schlüssel auf einer Ebene, ohne von einem Gegner getroffen zu werden.
    [eingebaut] (3) Raetselmeister I             Löse 5 Mini-Rätsel erfolgreich.
    [eingebaut] (4) Raetselmeister II            Löse 10 Mini-Rätsel erfolgreich.
    [eingebaut] (5) Raetselmeister III           Löse 15 Mini-Rätsel erfolgreich.
    [         ] (6) Kampflustig                  Besiege alle Gegner auf einer Ebene.
    [eingebaut] (7) Geschwindigkeit ist alles    Beende eine Ebene in der Hälfte der gegebenen Zeit.
    [eingebaut] (8) Champion                     Sammle alle Achievements.
*/


public class AchievementsScene
{
    // Positionierung und Größe der Buttons
    private Vector2 _buttonSize;

    private double _roomTime;
    private int _currentLevel;
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;

    
    // Variablen für das Malen der Achievement-Banner, wenn ein Achievement erreicht wurde:
    private Vector2 _achievementBannerPosition;
    private Texture2D _achievementBannerTexture;
    private double _achievementBannerDuration = 3.0f;
    private double _achievementBannerRunTime = 0.0f;
    private List<string> _achievementsToShowBannerList;
    
    // Background Variablen:
    private Texture2D _achievementsMenuBackgroundTexture;
    private float _stretchBackgroundBy;
    
    // Reset-Button erstellen:
    private Button _resetButton;
    private Vector2 _resetButtonPosition;
    private Texture2D _resetButtonTexture;
    private Rectangle _resetHitbox;

    private Button _mainMenuButton;
    private Vector2 _mainMenuButtonPosition;
    private Texture2D _mainMenuButtonTexture;
    private MouseState _prevMouseState;
    private Rectangle _mainMenuHitbox;


    // Achievements Variablen:
    private bool _lichtgeschwDone; // Ob bereits eine Ebene abgeschlossen wurde, ohne einmal zu wenig Zeit gehabt zu haben.
    private bool _lichtgeschwZeitWarAbgelaufen; // True, wenn bereits einmal die Zeit abgelaufen ist - dann kann '_LichtgeschwDone' nicht mehr ausgelöst werden.

    private bool _unantastbarDidGetDamage; // Wird auf false gesetzt, sobald einmal Schaden erlitten wurde.
    private bool _unantastbarDone; // Wenn eine neue Ebene betreten wird, während '_unantastbarDidGetDamage' = false ist. 
    
    private int _raetselCounter; // Wie viele Rätsel insgesamt schon gelöst wurden.
    private int _raetselThreshholdI = 5;
    private int _raetselThreshholdII = 10;
    private int _raetselThreshholdIII = 15;
    private bool _raetselIDone; // Wenn >=ThreshholdI Rätsel gelöst.
    private bool _raetselIIDone; // Wenn >=ThreshholdII Rätsel gelöst.
    private bool _raetselIIIDone; // Wenn >=ThreshholdII Rätsel gelöst.

    private string currentExplanation;
    private string explanation1;
    private string explanation2;
    private string explanation3;
    private string explanation4;
    private string explanation5;
    private string explanation6;
    private string explanation7;
    private string explanation8;
    
    private bool _kampflustigTrudeKilledOneEnemy; // Wenn Trude während einer Ebene mindestens einen Gegener erledigt hat.
    private bool _kampflustigDone; // Wenn beim Wechel in die nächste Ebene '_kampflustigTrudeKilledOneEnemy' immer noch FALSE ist.
    
    private float _timeOfAllRoomsCombined; // Anzahl Türen * Zeit pro Tür
    private bool _geschwindigkeitIstAllesDone; // Wenn eine Ebene in der Hälfte von '_timeOfAllRoomsCombined' erledigt wurde, beim Verlassen der Ebene.
    
    private bool _championDone; // Wenn alle anderen Achievements auf TRUE sind.

    // Achievement-bool-Variablen Liste:
    // [ _lichtgeschwDone, _unantastbarDone, _raetselIDone, _raetselIIDone, _raetselIIIDone, _kampflustigDone, _geschwindigkeitIstAllesDone ]
    private List<bool> _boolAchievements;
    
    private Dictionary<int, string> _dictionaryPrefixTextAchievements = new Dictionary<int, string>
    {
        {0, "Lichtgeschwindigkeit: "},
        {1, "Unantastbar: "},
        {2, "Rätselmeister I: "},
        {3, "Rätselmeister II: "},
        {4, "Rätselmeister III: "},
        {5, "Kampflustig: "},
        {6, "Geschwindigkeit ist alles: "},
        {7, "Champion: "}
    };

    // Mit diesem ENUM kann an entscheidenden Stellen entschieden werden, welche Achievements wir bearbeiten:
    public enum AchievementsType
    {
        lichtgeschwDone,
        unantastbarDidGetDamage,
        unantastbarDone,
        raetselCounter,
        raetselIDone,
        raetselIIDone,
        raetselIIIDone,
        kampflustigTrudeKilledOneEnemy,
        kampflustigDone,
        timeOfAllRoomsCombined,
        geschwindigkeitIstAllesDone,
        championDone
    };
    private AchievementsType _achievementsType;
    
    // Schrift (wird reingegeben):
    private SpriteFont _font;
    private int _spaceBetweenTextLines;

    // Für Hintergrund hinter dem Tet:
    private Texture2D _whitePixel;
    private Vector2 _positionOfAchievementsDrawBox = new Vector2(100, 140); // Position der oberen linken Ecke der Box in der der Text steht.
    private int _paddingInside = 15; // Versatz des Textes in die Mitte der Box.
    
    // Variablen für das Speichern und Laden:
    private SavedAchievementsData _achievementsData;
    private const string PATH = "savedAchievementsData.json";

    public AchievementsScene()
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;

        _roomTime = Globals.CountdownTime;
        
        // Schriftart laden + zugehörige Variablen:
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
        _spaceBetweenTextLines = 10;

        // Achievements-Variablen initialisieren:
        _boolAchievements = new List<bool> {false, false, false, false, false, false, false, false};
        
        // Hintergrundbild über gesamtes Fenster strecken
        _achievementsMenuBackgroundTexture = Globals.Content.Load<Texture2D>("AchievementsMenu_Background");

        // Weißes Pixel erstellen für den Hintergrund hinter den Achievements:
        _whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        
        // Daten aus der Json-Datei laden, die die Achievements gespeichert hat:
        _achievementsData = AchievementsToJsonLoad();
        
        // Achievement-Banner anlegen:
        //_achievementBannerTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
       // _achievementBannerPosition = new Vector2(50, 50);
        _achievementsToShowBannerList = new List<string>();
        
        // Reset Button :
        _resetButtonTexture = Globals.Content.Load<Texture2D>("MainMenuButton_NeuesSpiel");

        // Back to Main Menu Button anlegen:
        _mainMenuButtonTexture = Globals.Content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        UpdateButtons();
        _prevMouseState = Mouse.GetState();
        
        // explanation texte
        currentExplanation = "";
        explanation1 = "Schließe eine Ebene ab,\n" +
                       "bevor der Timer \n" +
                       "abgelaufen ist.";
        explanation2 = "Sammle alle Schlüssel \n" +
                       "auf einer Ebene, \n" +
                       "ohne von einem Gegner \n" +
                       "getroffen zu werden.";
         explanation3= "Löse 5 Mini-Rätsel.";
         explanation4="Löse 10 Mini-Rätsel.";
         explanation5="Löse 15 Mini-Rätsel.";
         explanation6="Besiege alle Gegner \n" +
                      "auf einer Ebene.";
         explanation7="Beende eine Ebene \n" +
                      "in der Hälfte der \n" +
                      "gegebenen Zeit.";
         explanation8 = "Sammle alle Achievements.\n";
        
    }
    

    public void UpdateButtons()
    {
        Console.WriteLine("Positioning buttons");
        _currentScreen = ScreenManager.currentScreen;
    
        // Positionierung der Buttons
        float scale = ScreenManager.scaleFactor;
        _buttonSize = ScreenManager.buttonSize;
    
        _resetHitbox = new Rectangle((int)(ScreenManager.Pos8.X), (int)(ScreenManager.Pos8.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
        _mainMenuHitbox = new Rectangle((int)(ScreenManager.Pos9.X), (int)(ScreenManager.Pos9.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));

        _resetButtonPosition = new Vector2(_resetHitbox.X, _resetHitbox.Y);
        _resetButton = new Button("Reset Achievements", _resetButtonTexture, _resetButtonPosition,
            new Vector2(_resetButtonTexture.Width, _resetButtonTexture.Height) * 1f * scale, () =>
            {
                ResetAllAchievements(); // Reset json-Data.
                Console.WriteLine("Achievements Reset Button pressed!");
            });
    
        _mainMenuButtonPosition = new Vector2(_mainMenuHitbox.X, _mainMenuHitbox.Y);
        _mainMenuButton = new Button("Zum Hauptmenu", _mainMenuButtonTexture, _mainMenuButtonPosition,
            new Vector2(_mainMenuButtonTexture.Width, _mainMenuButtonTexture.Height) * 1f * scale, () =>
            {
                Console.WriteLine("Back to Home Button pressed!");
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                Console.WriteLine("main menu set");
                Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
                Console.WriteLine("main menu in menu setting");
            });
    
        ScreenManager.ScreenWasAdjusted();
    }

   
    //
    public void Update()
    {
        // Abfragen, ob einer der Buttons gedrückt wurde:
        var mouseState = Mouse.GetState();
        _resetButton.Update(mouseState, _prevMouseState);
        _mainMenuButton.Update(mouseState, _prevMouseState);
        ShowExplanation(mouseState.X, mouseState.Y);
        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }
        // make szene's screen fit the current screen
        if (_currentScreen != ScreenManager.currentScreen)
        {
            UpdateButtons();
        }

    }

    public void CheckGeschwindigkeitAfterLevelDone(double EbenenZeit)
    {
        Console.WriteLine($"Achievement Geschwindigkeit wird jetzt geprueft! CurrentLevel: {Globals.Level}, Zeit uebrig: {_roomTime - EbenenZeit}, Zeit urspruenglich: {_roomTime}");
        // Hier prüfen wir, ob das Level in der Hälfte der gegebenen Zeit durchgespielt wurde:
        if ((Globals.Level * _roomTime / 2) <= (_roomTime - EbenenZeit)) RaiseAchievement(true, AchievementsType.geschwindigkeitIstAllesDone);
    }
    
    public void SetLichtgeschwZeitWarAbgelaufen()
    {
        // Das Achievement 'Lichtgeschwindigkeit' kann jetzt nicht mehr erreicht werden:
        // (Die Zeit in eine, Raum ist einmal abgelaufen.)
        _lichtgeschwZeitWarAbgelaufen = true;
    }

    public void SetUnantastbarDidGetDamage()
    {
        // Das Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
        // (Es ist Schaden erlitten worden.)
        _unantastbarDidGetDamage = true;
    }
    
    public void RaiseRaetselGeloest(int amount)
    {
        // Erhöht die Anzahl der gelösten Rätsel:
        _raetselCounter += amount;
        
        // Rätselachievements checken und ggf. auslösen:
        if (_raetselCounter >= _raetselThreshholdI)
        {
            RaiseAchievement(true, AchievementsType.raetselIDone);
        } else if (_raetselCounter >= _raetselThreshholdII)
        {
            RaiseAchievement(true, AchievementsType.raetselIIDone);
        } else if (_raetselCounter >= _raetselThreshholdIII)
        {
            RaiseAchievement(true, AchievementsType.raetselIIIDone);
        }
    }

    public void CheckChampionDone()
    {
        // Hier prüfen wir, ob alle Achievements abgehakt sind und setzen dann auch das Achievement 'Champion' auf True:
        foreach (var value in _boolAchievements)
        {
            if (value == false) return;
        }
        RaiseAchievement(true, AchievementsType.championDone);
        _championDone = true;
    }
    
    public void StartInNewLevel()
    {
        // Lichtgeschwindigkeit wird hier erreicht, wenn bis zu diesem Punkt '_lichtgeschwZeitWarAbgelaufen' nicht true war:
        if (!_lichtgeschwZeitWarAbgelaufen)
        {
            RaiseAchievement(true, AchievementsType.lichtgeschwDone);
        }
        
        // Unantastbar wird hier erreicht, wenn bis zu diesem Punkt '_unantastbarDidGetDamage' nicht true war:
        if (!_unantastbarDidGetDamage)
        {
            RaiseAchievement(true, AchievementsType.unantastbarDone);
        }
        
        // Hier setzen wir alle bools und Zähler wieder zurück, die pro Level laufen:
        // (Diese Funktion sollte aufgerufen werden, wenn wir in ein neues Level starten.)
        _lichtgeschwZeitWarAbgelaufen = false;
        _unantastbarDidGetDamage = false;
    }
    
    public void RaiseAchievement(bool state, AchievementsType achievementsType)
    {
        switch (achievementsType)
        {
            case AchievementsType.lichtgeschwDone:
                _boolAchievements[0] = state;
                _achievementsData.Lichtgeschwindigkeit = _boolAchievements[0];
                break;
            case AchievementsType.unantastbarDone:
                _boolAchievements[1] = state;
                _achievementsData.Unantastbar = _boolAchievements[1];
                break;
            case AchievementsType.raetselIDone:
                _boolAchievements[2] = state;
                _achievementsData.RaeselmeisterI = _boolAchievements[2];
                break;
            case AchievementsType.raetselIIDone:
                _boolAchievements[3] = state;
                _achievementsData.RaeselmeisterII = _boolAchievements[3];
                break;
            case AchievementsType.raetselIIIDone:
                _boolAchievements[4] = state;
                _achievementsData.RaeselmeisterIII = _boolAchievements[4];
                break;
            case AchievementsType.kampflustigDone:
                _boolAchievements[5] = state;
                _achievementsData.Kampflustig = _boolAchievements[5];
                break;
            case AchievementsType.geschwindigkeitIstAllesDone:
                _boolAchievements[6] = state;
                _achievementsData.GescheindigkeitIstAlles = _boolAchievements[6];
                break;
            case AchievementsType.championDone:
                _boolAchievements[7] = state;
                _achievementsData.Champion = _boolAchievements[7];
                break;
        }

        // Neuer Eintrag in Liste mit erreichten Achievements:
        if (_achievementsToShowBannerList.Contains($"{achievementsType}"))
        {
            // skip
        }
        else
        {
            _achievementsToShowBannerList.Add($"{achievementsType}");
        }

        // Prüfe, ob alle Achievements erledigt sind:
        if(!_championDone) CheckChampionDone();
        
        // Debuginfo - welche Achievements müssen noch angezeigt werden:
        Console.WriteLine($"Achievement hinzugefuegt: {achievementsType}");
        Console.Write("Achievements anzuzeigen: ");
        foreach (var str in _achievementsToShowBannerList)
        {
            Console.Write($"{str} ");
        }
        Console.WriteLine("-");
        
        // Aktuelle Achievements speichern:
        AchievementsToJsonSave();
    }
    
    private void AchievementsToJsonSave()
    {
        // Serialisiere die Instanz in JSON und speichere sie in der Datei:
        // (Wenn die Datei noch nicht vorhanden ist, sollte die Datei automatisch erstellt werden.)
        string jsonString = JsonSerializer.Serialize(_achievementsData);
        File.WriteAllText(PATH, jsonString);
    }

    private SavedAchievementsData AchievementsToJsonLoad()
    {
        // Wenn die Datei nicht existiert wird mit der Methode 'AchievementsToJsonSave()' eine neue Datei erstellt:
        if (!File.Exists(PATH))
        {
            _achievementsData = new SavedAchievementsData();
            AchievementsToJsonSave();
        }
        // Lese die JSON-Datei und deserialisiere sie in eine Instanz der Klasse:
        string jsonString = File.ReadAllText(PATH);
        SavedAchievementsData save = JsonSerializer.Deserialize<SavedAchievementsData>(jsonString);
        
        // Werte aus der gespeicherten Datei laden:
        _boolAchievements[0] = save.Lichtgeschwindigkeit;
        _boolAchievements[1] = save.Unantastbar;
        _boolAchievements[2] = save.RaeselmeisterI;
        _boolAchievements[3] = save.RaeselmeisterII;
        _boolAchievements[4] = save.RaeselmeisterIII;
        _boolAchievements[5] = save.Kampflustig;
        _boolAchievements[6] = save.GescheindigkeitIstAlles;
        _boolAchievements[7] = save.Champion;
        return save;
    }

    public void ResetAllAchievements()
    {
        // Setze die Achiegements alle auf false zurück:
        _achievementsData = new SavedAchievementsData();
        AchievementsToJsonSave();
        AchievementsToJsonLoad();
        _championDone = false;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);

        /*if (_achievementBannerRunTime <= _achievementBannerDuration)
        {
            // Achievement-Unlocked malen, nachdem ein Achievement erreicht wurde:
            spriteBatch.Draw(_achievementBannerTexture, _achievementBannerPosition, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, ($"Achievement erledigt"), new Vector2((int)_achievementBannerPosition.X + _paddingInside, (int)_achievementBannerPosition.Y + _paddingInside), Color.Black);
            _achievementBannerRunTime += Globals.GameTime.ElapsedGameTime.TotalSeconds;
        }
        else
        {
            _achievementBannerRunTime = 0.0f;
        }
        */
        
        /*
        // Hintergrundbild malen:
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _achievementsMenuBackgroundTexture.Width, _achievementsMenuBackgroundTexture.Height);

        // Zeichne das Bild
        spriteBatch.Draw(_achievementsMenuBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.White);
        spriteBatch.Draw(_achievementsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        Hintergrund hinter dem Text malen:
        Rectangle textBackground = new Rectangle((int)(_positionOfAchievementsDrawBox.X*ScreenManager.scaleFactor), (int)(_positionOfAchievementsDrawBox.Y*ScreenManager.scaleFactor), ScreenManager.currentScreen.Width / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
        spriteBatch.Draw(_whitePixel, textBackground, Color.White);
        */
        
        // Werte aus der Achievement-Liste alle malen:
        string textToWrite = "";
        int index = 0;
        int linesPrintedCounter = 0;
        foreach (var value in _boolAchievements)
        {
            var LineText = ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}");
            var FontHeight = (int)(_font.MeasureString("A")).Y;
            var FontWidth = (int)(_font.MeasureString(LineText)).X;
            // Wenn Achievement erreicht: Grüner Text.
            if (value)
            {
                Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (25 + _spaceBetweenTextLines));
                Vector2 PositionChangeForCheckbox = new Vector2(FontWidth + 50, 0);
                spriteBatch.DrawString(_font, LineText, PositionOfLine, Color.Green, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                //spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}"), new Vector2((int)_positionOfAchievementsDrawBox.X + _paddingInside, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.Green, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                // Kleines Kästchen in grün dazu malen:
                // Rectangle Checkbox = new Rectangle((int)PositionOfLine.X + (int)PositionChangeForCheckbox.X, (int)PositionOfLine.Y + (int)PositionChangeForCheckbox.Y, FontHeight, FontHeight);
                //Rectangle Checkbox = new Rectangle((int)_positionOfAchievementsDrawBox.X + _paddingInside + (int)PositionChangeForCheckbox.X, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)  + (int)PositionChangeForCheckbox.Y,FontHeight, FontHeight);
                // Checkbox erstmal ausblenden, weil das mit dem Verändern der Bildschirmgröße nicht mehr so klappt:
                // spriteBatch.Draw(_whitePixel, Checkbox, Color.Green);
            }
            else // Sonst weißer Text.
            {
                Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (25 + _spaceBetweenTextLines));

                spriteBatch.DrawString(_font, LineText, PositionOfLine, Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);

                //spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}"), new Vector2((int)_positionOfAchievementsDrawBox.X + _paddingInside, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
            }
            index += 1;
            linesPrintedCounter += 1;
        }

        spriteBatch.DrawString(_font, currentExplanation, ScreenManager.Pos4, Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
        
        // Button(s):
        _resetButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
    }
    private void ShowExplanation(int x, int y)
    {
        currentExplanation = "";
        //Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (25 + _spaceBetweenTextLines));
        if (ScreenManager.Pos1.X + ScreenManager.currentScreen.X <= x &&
            ScreenManager.currentScreen.X + ScreenManager.currentScreen.Width / 2 > x)
        {
            //ex1
            if (ScreenManager.Pos4.Y < y &&
                ScreenManager.Pos4.Y + 1 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation1;
            }
            //ex2
            else if (ScreenManager.Pos4.Y + 1 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 2 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation2;
            }
            //ex3
            else if (ScreenManager.Pos4.Y + 2 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y +  3* (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation3;
            }
            //ex4
            else if (ScreenManager.Pos4.Y + 3 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 4 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation4;
            }
            //ex5
            else if (ScreenManager.Pos4.Y + 4 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y +  5* (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation5;
            }
            //ex6
            else if (ScreenManager.Pos4.Y + 5 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 6 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation6;
            }
            //ex7
            else if (ScreenManager.Pos4.Y + 6 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 7 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation7;
            }
            //ex8
            else if (ScreenManager.Pos4.Y + 7 * (25 + _spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 8 * (25 + _spaceBetweenTextLines) > y)
            {
                currentExplanation = explanation8;
            }
        }
    }

}