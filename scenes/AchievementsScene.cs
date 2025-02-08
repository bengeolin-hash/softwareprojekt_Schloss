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
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;
    
    // Variablen für das Malen der Achievement-Banner, wenn ein Achievement erreicht wurde:
    private Vector2 _achievementBannerPosition;
    private Texture2D _achievementBannerTexture;
    private double _achievementBannerDuration = 2.3f;
    private double _achievementBannerRunTime = 0.0f;
    private List<string> _achievementsToShowBannerList;
    private bool _bannerSoundPlayedOnce = false;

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

    private bool _lichtgeschwZeitWarAbgelaufen; // True, wenn bereits einmal die Zeit abgelaufen ist - dann kann '_LichtgeschwDone' nicht mehr ausgelöst werden.
    private bool _unantastbarDidGetDamage; // Wird auf false gesetzt, sobald einmal Schaden erlitten wurde.
    private int _raetselCounter; // Wie viele Rätsel insgesamt schon gelöst wurden.
    private readonly int _raetselThreshholdI = 5;
    private int _raetselThreshholdIi = 10;
    private int _raetselThreshholdIii = 15;
    private bool _kampflustigTrudeKilledOneEnemy = false;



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
    
    private string _currentExplanation;
    private string _explanation1;
    private string _explanation2;
    private string _explanation3;
    private string _explanation4;
    private string _explanation5;
    private string _explanation6;
    private string _explanation7;
    private string _explanation8;

    // Schrift (wird reingegeben):
    private SpriteFont _font;
    private int _spaceBetweenTextLines;

    // Variablen für das Speichern und Laden:
    private SavedAchievementsData _achievementsData;
    private const string Path = "savedAchievementsData.json";

    public AchievementsScene()
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;

        _roomTime = Globals.CountdownTime;
        
        // Schriftart laden + zugehörige Variablen:
        _font = Globals.CurrentFont;

        // Achievements-Variablen initialisieren:
        _boolAchievements = new List<bool> {false, false, false, false, false, false, false, false};
        
        // Daten aus der Json-Datei laden, die die Achievements gespeichert hat:
        _achievementsData = AchievementsToJsonLoad();
        
        // Achievement-Banner anlegen:
        _achievementBannerTexture = Globals.Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        _achievementBannerPosition = new Vector2(50, 50);
        _achievementsToShowBannerList = new List<string>();
        
        // Reset Button :
        _resetButtonTexture = Globals.Content.Load<Texture2D>("MainMenuButton_NeuesSpiel");

        // Back to Main Menu Button anlegen:
        _mainMenuButtonTexture = Globals.Content.Load<Texture2D>("MainMenuButton_NeuesSpiel");
        UpdateButtons();
        _prevMouseState = Mouse.GetState();
        
        // explanation texte
        _currentExplanation = "";
        _explanation1 = "Schließe eine Ebene" +
                       "ab, bevor der " +
                       "Timer abgelaufen" +
                       "ist.";
        _explanation2 = "Sammle alle Schlüssel \n" +
                       "auf einer Ebene, \n" +
                       "ohne von einem Gegner \n" +
                       "getroffen zu werden.";
         _explanation3= "Löse 5 Mini-Rätsel.";
         _explanation4="Löse 10 Mini-Rätsel.";
         _explanation5="Löse 15 Mini-Rätsel.";
         _explanation6="Besiege alle Gegner \n" +
                      "auf einer Ebene.";
         _explanation7="Beende eine Ebene \n" +
                      "in der Hälfte der \n" +
                      "gegebenen Zeit.";
         _explanation8 = "Sammle alle " +
                        "Achievements.\n";
        
    }
    

    public void UpdateButtons()
    {
        _font = Globals.CurrentFont;

        _spaceBetweenTextLines = (int)(_font.MeasureString("A").Y);

        Console.WriteLine("Positioning buttons");
        _currentScreen = ScreenManager.currentScreen;
    
        // Positionierung der Buttons
        float scale = ScreenManager.scaleFactor;
        _buttonSize = ScreenManager.buttonSize;
    
        _resetHitbox = new Rectangle((int)(ScreenManager.Pos8.X), (int)(ScreenManager.Pos8.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));
        _mainMenuHitbox = new Rectangle((int)(ScreenManager.Pos9.X), (int)(ScreenManager.Pos9.Y), (int)(_buttonSize.X), (int)(_buttonSize.Y));

        _resetButtonPosition = new Vector2(_resetHitbox.X, _resetHitbox.Y);
        _resetButton = new Button("zurücksetzen", _resetButtonTexture, _resetButtonPosition,
            new Vector2(_resetButtonTexture.Width, _resetButtonTexture.Height) * 1f * scale, () =>
            {
                ResetAllAchievements(); // Reset json-Data.
                Console.WriteLine("Achievements Reset Button pressed!");
            });
    
        _mainMenuButtonPosition = new Vector2(_mainMenuHitbox.X, _mainMenuHitbox.Y);
        _mainMenuButton = new Button("Hauptmenü", _mainMenuButtonTexture, _mainMenuButtonPosition,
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

    public void SetTrudeKilledAnEnemy()
    {
        // Das Achievement kann jetzt nicht mehr erreicht werden:
        _kampflustigTrudeKilledOneEnemy = true;
    }
    
    public void RaiseRaetselGeloest(int amount)
    {
        // Erhöht die Anzahl der gelösten Rätsel:
        _raetselCounter += amount;
        
        // Rätselachievements checken und ggf. auslösen:
        if (_raetselCounter >= _raetselThreshholdI)
        {
            RaiseAchievement(true, AchievementsType.raetselIDone);
        } else if (_raetselCounter >= _raetselThreshholdIi)
        {
            RaiseAchievement(true, AchievementsType.raetselIIDone);
        } else if (_raetselCounter >= _raetselThreshholdIii)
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
        
        // Kampflustig wird hier erreicht, wenn bis zu diesem Punkt '_kampflustigTrudeKilledOneEnemy' nicht true war:
        if (!_kampflustigTrudeKilledOneEnemy)
        {
            RaiseAchievement(true, AchievementsType.kampflustigDone);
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
                if (_boolAchievements[0] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[0] = state;
                _achievementsData.Lichtgeschwindigkeit = _boolAchievements[0];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Lichtgeschwindigkeit");
                }
                break;
            case AchievementsType.unantastbarDone:
                if (_boolAchievements[1] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[1] = state;
                _achievementsData.Unantastbar = _boolAchievements[1];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Unantastbar");
                }
                break;
            case AchievementsType.raetselIDone:
                if (_boolAchievements[2] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[2] = state;
                _achievementsData.RaeselmeisterI = _boolAchievements[2];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Rätselmeister I");
                }
                break;
            case AchievementsType.raetselIIDone:
                if (_boolAchievements[3] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[3] = state;
                _achievementsData.RaeselmeisterII = _boolAchievements[3];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Rätselmeister II");
                }
                break;
            case AchievementsType.raetselIIIDone:
                if (_boolAchievements[4] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[4] = state;
                _achievementsData.RaeselmeisterIII = _boolAchievements[4];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Rätselmeister III");
                }
                break;
            case AchievementsType.kampflustigDone:
                if (_boolAchievements[5] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[5] = state;
                _achievementsData.Kampflustig = _boolAchievements[5];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Kampflustig");
                }
                break;
            case AchievementsType.geschwindigkeitIstAllesDone:
                if (_boolAchievements[6] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[6] = state;
                _achievementsData.GescheindigkeitIstAlles = _boolAchievements[6];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Geschwindigkeit ist alles");
                }
                break;
            case AchievementsType.championDone:
                if (_boolAchievements[7] != state) Globals.SoundManager.EnvironmentSoundEffects["achievement"].Play(); // Sound abspielen.
                _boolAchievements[7] = state;
                _achievementsData.Champion = _boolAchievements[7];
                // Neuer Eintrag in Liste mit erreichten Achievements:
                if (!_achievementsToShowBannerList.Contains($"{achievementsType}"))
                {
                    _achievementsToShowBannerList.Add($"Champion");
                }
                break;
        }

        // Prüfe, ob alle Achievements erledigt sind:
        if(!_championDone) CheckChampionDone();
        
        // Debuginfo - welche Achievements müssen noch angezeigt werden:
        Console.WriteLine($"Achievement hinzugefuegt: {achievementsType}");
        
        // Aktuelle Achievements speichern:
        AchievementsToJsonSave();
    }
    
    private void AchievementsToJsonSave()
    {
        // Serialisiere die Instanz in JSON und speichere sie in der Datei:
        // (Wenn die Datei noch nicht vorhanden ist, sollte die Datei automatisch erstellt werden.)
        string jsonString = JsonSerializer.Serialize(_achievementsData);
        File.WriteAllText(Path, jsonString);
    }

    private SavedAchievementsData AchievementsToJsonLoad()
    {
        // Wenn die Datei nicht existiert wird mit der Methode 'AchievementsToJsonSave()' eine neue Datei erstellt:
        if (!File.Exists(Path))
        {
            _achievementsData = new SavedAchievementsData();
            AchievementsToJsonSave();
        }
        // Lese die JSON-Datei und deserialisiere sie in eine Instanz der Klasse:
        string jsonString = File.ReadAllText(Path);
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

    public void DrawAchievementsReachedOnScreen(SpriteBatch spriteBatch)
    {
        // Achievement-Unlocked malen, wenn es in der Liste '_achievementsToShowBannerList' steht:
        if (_achievementsToShowBannerList.Count >= 1)
        {
            if (_achievementBannerRunTime <= _achievementBannerDuration)
            {
                if (!_bannerSoundPlayedOnce)
                {
                    Globals.SoundManager.EnvironmentSoundEffects["erfolg"].Play();
                    _bannerSoundPlayedOnce = true;
                }
                int padding = 10;
                int factorOfYMovement = 20;
                string texttodraw = $"Achievement erledigt: {_achievementsToShowBannerList[0]}";
                // Banner Hintergrund malen:
                spriteBatch.Draw(
                    _achievementBannerTexture, 
                    new Rectangle((int)_achievementBannerPosition.X, (int)(_achievementBannerPosition.Y + (_achievementBannerRunTime * factorOfYMovement)), (int)_font.MeasureString(texttodraw).X + padding * 6, (int)_font.MeasureString(texttodraw).Y + padding * 2),
                    Color.White);
                // Banner Text malen:
                spriteBatch.DrawString(_font, texttodraw, new Vector2((int)_achievementBannerPosition.X + padding * 2, (int)_achievementBannerPosition.Y + padding + (int)(_achievementBannerRunTime * factorOfYMovement)), Color.Black);
                _achievementBannerRunTime += Globals.GameTime.ElapsedGameTime.TotalSeconds;
            }
            else
            {
                Console.WriteLine("Achievements lange genug gemalt!");
                _achievementsToShowBannerList.RemoveAt(0); // Ersten String entfernen, weil wir ihn jetzt eine Zeit lang angezeigt haben.
                _achievementBannerRunTime = 0.0f;
                _bannerSoundPlayedOnce = false;
                Globals.SoundManager.EnvironmentSoundEffects["erfolg"].Stop();
            }
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);
        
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
                Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (_spaceBetweenTextLines));
                Vector2 PositionChangeForCheckbox = new Vector2(FontWidth + 50, 0);
                spriteBatch.DrawString(_font, LineText, PositionOfLine, Color.Green, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                //spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}"), new Vector2((int)_positionOfAchievementsDrawBox.X + _paddingInside, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.Green, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
                // Kleines Kästchen in grün dazu malen:
                // Rectangle Checkbox = new Rectangle((int)PositionOfLine.X + (int)PositionChangeForCheckbox.X, (int)PositionOfLine.Y + (int)PositionChangeForCheckbox.Y, FontHeight, FontHeight);
                //Rectangle Checkbox = new Rectangle((int)_positionOfAchievementsDrawBox.X + _paddingInside + (int)PositionChangeForCheckbox.X, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)  + (int)PositionChangeForCheckbox.Y,FontHeight, FontHeight);
                // Checkbox erstmal ausblenden, weil das mit dem Verändern der Bildschirmgröße nicht mehr so klappt:
                // spriteBatch.Draw(_whitePixel, Checkbox, Color.Green);
            }
            else // Sonst weißer Text.
            {
                Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (_spaceBetweenTextLines));

                spriteBatch.DrawString(Globals.CurrentFont, LineText, PositionOfLine, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

                //spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}"), new Vector2((int)_positionOfAchievementsDrawBox.X + _paddingInside, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
            }
            index += 1;
            linesPrintedCounter += 1;
        }

        spriteBatch.DrawString(_font, _currentExplanation, ScreenManager.Pos4, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        
        // Button(s):
        _resetButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
    }
    private void ShowExplanation(int x, int y)
    {
        _currentExplanation = "";
        //Vector2 PositionOfLine = new Vector2(ScreenManager.Pos1.X ,ScreenManager.Pos4.Y + linesPrintedCounter * (25 + _spaceBetweenTextLines));
        if (ScreenManager.Pos1.X <= x &&
            ScreenManager.currentScreen.X + ScreenManager.currentScreen.Width / 2 > x)
        {
            //ex1
            if (ScreenManager.Pos4.Y < y &&
                ScreenManager.Pos4.Y + 1 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation1;
            }
            //ex2
            else if (ScreenManager.Pos4.Y + 1 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 2 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation2;
            }
            //ex3
            else if (ScreenManager.Pos4.Y + 2 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y +  3* (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation3;
            }
            //ex4
            else if (ScreenManager.Pos4.Y + 3 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 4 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation4;
            }
            //ex5
            else if (ScreenManager.Pos4.Y + 4 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y +  5* (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation5;
            }
            //ex6
            else if (ScreenManager.Pos4.Y + 5 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 6 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation6;
            }
            //ex7
            else if (ScreenManager.Pos4.Y + 6 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 7 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation7;
            }
            //ex8
            else if (ScreenManager.Pos4.Y + 7 * (_spaceBetweenTextLines) < y &&
                     ScreenManager.Pos4.Y + 8 * (_spaceBetweenTextLines) > y)
            {
                _currentExplanation = _explanation8;
            }
        }
    }

}