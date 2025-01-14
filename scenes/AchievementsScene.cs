using System; // Für Math
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics; // Für Dictionary
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input; // Für due Mausabfrage
using Vector2 = Microsoft.Xna.Framework.Vector2;
using System.Collections.Generic;
using System.Diagnostics; // Für List
using System.Linq; // Für .Avarage() und .Min() bei Listen
using System.IO; // Fürs Speichern und Json
using System.Text.Json; // Fürs Speichern und Json


namespace Schloss;


/*
    Achievements aus GDD:
    
    (1) Lichtgeschwindigkeit         Schließe eine Ebene ab, bevor der Timer abgelaufen ist.
    (2) Unantastbar                  Sammle alle Schlüssel auf einer Ebene, ohne von einem Gegner getroffen zu werden.
    (3) Raetselmeister I             Löse 5 Mini-Rätsel erfolgreich.
    (4) Raetselmeister II            Löse 10 Mini-Rätsel erfolgreich.
    (5) Raetselmeister III           Löse 15 Mini-Rätsel erfolgreich.
    (6) Kampflustig                  Besiege alle Gegner auf einer Ebene.
    (7) Geschwindigkeit ist alles    Beende eine Ebene in der Hälfte der gegebenen Zeit.
    (8) Champion                     Sammle alle Achievements.

    Variablen benötigt / müssen gespeichert werden:
    private bool _lichtgeschwDone; // Ob bereits eine Ebene abgeschlossen wurde, ohne einmal zu wenig Zeit gehabt zu haben.
    private bool _unantastbarDidGetDamage; // Wird auf false gesetzt, sobald einmal Schaden erlitten wurde.
    private bool _unantastbarDone; // Wenn eine neue Ebene betreten wird, während '_unantastbarDidGetDamage' = false ist. 
    private int _raetselCounter; // Wie viele Rätsel insgesamt schon gelöst wurden.
    private bool _raetselIDone; // Wenn >=5 Rätsel gelöst.
    private bool _raetselIIDone; // Wenn >=10 Rätsel gelöst.
    private bool _raetselIIIDone; // Wenn >=15 Rätsel gelöst.
    private bool _kampflustigTrudeKilledOneEnemy; // Wenn Trude während einer Ebene mindestens einen Gegener erledigt hat.
    private bool _kampflustigDone; // Wenn beim Wechel in die nächste Ebene '_kampflustigTrudeKilledOneEnemy' immer noch FALSE ist.
    private float _timeOfAllRoomsCombined; // Anzahl Türen * Zeit pro Tür
    private bool _geschwindigkeitIstAllesDone; // Wenn eine Ebene in der Hälfte von '_timeOfAllRoomsCombined' erledigt wurde, beim Verlassen der Ebene.
    private bool _championDone; // Wenn alle anderen Achievements auf TRUE sind.
 */


public class AchievementsScene
{
    private GraphicsDeviceManager _graphics;
    
    // Background Variablen:
    private Texture2D _AchievementsMenuBackgroundTexture;
    private float _stretchBackgroundBy;
    
    // Reset-Button erstellen:
    private Button _resetButton;
    private Vector2 _resetButtonPosition;
    private Texture2D _resetButtonTexture;
    private Button _mainMenuButton;
    private Vector2 _mainMenuButtonPosition;
    private Texture2D _mainMenuButtonTexture;
    private MouseState _prevMouseState;

    // Achievements Variablen:
    private bool _lichtgeschwDone; // Ob bereits eine Ebene abgeschlossen wurde, ohne einmal zu wenig Zeit gehabt zu haben.
    private bool _unantastbarDidGetDamage; // Wird auf false gesetzt, sobald einmal Schaden erlitten wurde.
    private bool _unantastbarDone; // Wenn eine neue Ebene betreten wird, während '_unantastbarDidGetDamage' = false ist. 
    private int _raetselCounter; // Wie viele Rätsel insgesamt schon gelöst wurden.
    private bool _raetselIDone; // Wenn >=5 Rätsel gelöst.
    private bool _raetselIIDone; // Wenn >=10 Rätsel gelöst.
    private bool _raetselIIIDone; // Wenn >=15 Rätsel gelöst.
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
        {2, "Raetselmeister I: "},
        {3, "Raetselmeister II: "},
        {4, "Raetselmeister III: "},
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
    
    public AchievementsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        // Schriftart laden + zugehörige Variablen:
        _font = content.Load<SpriteFont>("font");
        _spaceBetweenTextLines = 10;

        // Achievements-Variablen initialisieren:
        _boolAchievements = new List<bool> {false, false, false, false, false, false, false, false};
        
        // Hintergrundbild über gesamtes Fenster strecken
        _AchievementsMenuBackgroundTexture = content.Load<Texture2D>("AchievementsMenu_Background");
        if (_AchievementsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_AchievementsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_AchievementsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_AchievementsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        // Weißes Pixel erstellen für den Hintergrund hinter den Achievements:
        _whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        
        // Daten aus der Json-Datei laden, die die Achievements gespeichert hat:
        _achievementsData = AchievementsToJsonLoad();
        
        // Reset Button anlegen:
        _resetButtonTexture = content.Load<Texture2D>("ResetAchievements");
        _resetButtonPosition = new Vector2(_graphics.PreferredBackBufferWidth - _resetButtonTexture.Width - 5, _graphics.PreferredBackBufferHeight - _resetButtonTexture.Height - 5);
        _resetButton = new Button("ResetAchievements", _resetButtonTexture, _resetButtonPosition,
            new Vector2(_resetButtonTexture.Width, _resetButtonTexture.Height), () =>
            {
                ResetAllAchievements(); // Reset json-Data.
                Console.WriteLine("Achievements Reset Button pressed!");
            });
        // Back to Main Menu Button anlegen:
        _mainMenuButtonTexture = content.Load<Texture2D>("ZumHauptmenu");
        _mainMenuButtonPosition = new Vector2(_graphics.PreferredBackBufferWidth - _mainMenuButtonTexture.Width - 5, 5);
        _mainMenuButton = new Button("ZumHauptmenu", _mainMenuButtonTexture, _mainMenuButtonPosition,
            new Vector2(_mainMenuButtonTexture.Width, _mainMenuButtonTexture.Height), () =>
            {
                // Hier noch die Funktionalität, dass man ins Hauptmenü kommt.
                Console.WriteLine("Back to Home Button pressed!");
            });
        _prevMouseState = Mouse.GetState();
    }
    public void Update()
    {
        // Abfragen, ob der Reset-Button gedrückt wurde:
        var mouseState = Mouse.GetState();
        _resetButton.Update(mouseState, _prevMouseState);
        // Abfragen, ob der MainMenu-Button gedrückt wurde:
        _mainMenuButton.Update(mouseState, _prevMouseState);

        // Nur aktualisieren, wenn sich der Zustand verändert hat
        if (mouseState != _prevMouseState)
        {
            _prevMouseState = mouseState;
        }

    }
    
    public void RaiseAchievement(bool state, AchievementsType achievementsType)
    {
        // _boolAchievements = [_dmgDone, _dmgTaken, _avarageLevelTime, _fastestLevelTime]

        // Hier für float.
        // Den entsprechenden Wert erhöhen:
        switch (achievementsType)
        {
            case AchievementsType.lichtgeschwDone:
                _boolAchievements[0] = true;
                _achievementsData.Lichtgeschwindigkeit = _boolAchievements[0];
                break;
            case AchievementsType.unantastbarDone:
                _boolAchievements[1] = true;
                _achievementsData.Unantastbar = _boolAchievements[1];
                break;
            case AchievementsType.raetselIDone:
                _boolAchievements[2] = true;
                _achievementsData.RaeselmeisterI = _boolAchievements[2];
                break;
            case AchievementsType.raetselIIDone:
                _boolAchievements[3] = true;
                _achievementsData.RaeselmeisterII = _boolAchievements[3];
                break;
            case AchievementsType.raetselIIIDone:
                _boolAchievements[4] = true;
                _achievementsData.RaeselmeisterIII = _boolAchievements[4];
                break;
            case AchievementsType.kampflustigDone:
                _boolAchievements[5] = true;
                _achievementsData.Kampflustig = _boolAchievements[5];
                break;
            case AchievementsType.geschwindigkeitIstAllesDone:
                _boolAchievements[6] = true;
                _achievementsData.GescheindigkeitIstAlles = _boolAchievements[6];
                break;
            case AchievementsType.championDone:
                _boolAchievements[7] = true;
                _achievementsData.Champion = _boolAchievements[7];
                break;
        }
        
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
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Hintergrundbild malen:
        spriteBatch.Draw(_AchievementsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        // Hintergrund hinter dem Text malen:
        Rectangle textBackground = new Rectangle((int)_positionOfAchievementsDrawBox.X, (int)_positionOfAchievementsDrawBox.Y, _graphics.PreferredBackBufferWidth / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
        spriteBatch.Draw(_whitePixel, textBackground, Color.White);
        
        // Werte aus der Float-Liste alle malen:
        string textToWrite = "";
        int index = 0;
        int linesPrintedCounter = 0;
        foreach (var value in _boolAchievements)
        {
            spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextAchievements[index]}{_boolAchievements[index]}"), new Vector2((int)_positionOfAchievementsDrawBox.X + _paddingInside, (int)_positionOfAchievementsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.Black);
            index += 1;
            linesPrintedCounter += 1;
        }
        
        // Button(s):
        _resetButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
    }
}