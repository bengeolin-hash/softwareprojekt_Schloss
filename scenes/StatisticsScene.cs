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
Statistiken (Text aus GDD Beta):

Öffentliche Mthoden:

(1) 'void RaiseStatistic(float value, StatisticType statisticType)'
(2) 'void RaiseStatistic(int value, StatisticType statisticType)'
    Beide obigen Methoden können einen der Statistikwerte erhöhen.
    Zwei Versionen der Methode (Overloaded): int + float
    Parameter 1 (int|float) = Wert, der angerechnet werden soll.
    Parameter 2 (Enum Type) = Welcher der Werte soll angerechnet werden.

FLOATS ---------------------------
(1) (float) Schaden angerichtet
    Dieser Wert erhöht sich, wenn der/die Spieler:in Gegner besiegt oder sie angreift.
    Ein höherer Schaden bedeutet eine aggressive Spielweise.

(2) (float) Schaden erlitten
    Diese Statistik steigt, wenn der/die Spieler:in von Gegnern getroffen wird.
    (Ein niedriger Wert zeigt Geschicklichkeit im Ausweichen oder Verteidigen.)

(3) (float) Durchschnittliche Ebenen-Zeit
    Zeigt an, wie effizient der/die Spieler:in ein Level abschließt.
    (Ein niedriger Wert kann auf schnelle Entscheidungsfindung und Effektivität hinweisen.)

(4) (float) Schnellste Ebene
    Diese Statistik motiviert den/die Spieler:in, eine Ebene schneller als zuvor abzuschließen, was das Tempo und die Dynamik des Spiels erhöht.

INTEGER --------------------------
(1) (int) Rätsel gelöst
    Die Anzahl erfolgreich gelöster Rätsel zeigt die Problemlösungsfähigkeit des/der Spieler:in.

(2) (int) Abgeschlossene Level
    Dieser Wert zeigt den Fortschritt im Spiel. Erhöht sich jedes Mal, wenn eine Ebene abgeschlossen wird.

(3) (int) Schlüssel gesammelt
    Diese Statistik gibt an, wie effektiv der/die Spieler:in Schlüsselsuche betreibt, da Schlüssel zum Voranschreiten benötigt werden.

(4) (int) Besiegte Gegner
    Ein hoher Wert zeigt Kampferfahrung und Erfolg im Umgang mit Gegnern.

    Welche Statistiken werden bereits gesammelt? (Stand 25.12.2024):
    DmgDone = wird gesammelt
    DmgTaken = wird gesammelt
    AvarageLevelTime = wird gesammelt
    FastestLevelTime = wird gesammelt
    RaetselDone = Kann erst gesammelt werden, wenn Raetsel fertig
    LevelFinished = wird gesammelt
    KeysCollected = wird gesammelt
    EnemysKilled = wird gesammelt
 */

public class StatisticsScene
{
    private Microsoft. Xna. Framework.Rectangle  _currentScreen;

    private Vector2 _buttonSize;

    // Background Variablen:
    private Texture2D _StatisticsMenuBackgroundTexture;
    private float _stretchBackgroundBy;
    
    // Reset-Button erstellen:
    private Button _resetButton;
    private Vector2 _resetButtonPosition;
    private Texture2D _resetButtonTexture;
    private Rectangle _resetHitbox;
    private Button _mainMenuButton;
    private Vector2 _mainMenuButtonPosition;
    private Texture2D _mainMenuButtonTexture;
    private Rectangle _mainMenuHitbox;
    private MouseState _prevMouseState;
    
    // Statistike-Variablen (float und int getrennt in Listen):
    private List<float> _floatStatistics; // [_dmgDone, _dmgTaken, _avarageLevelTime, _fastestLevelTime]
    private Dictionary<int, string> _dictionaryPrefixTextFloatValues = new Dictionary<int, string>
    {
        { 0, "Schaden gemacht: " },
        { 1, "Schaden erhalten: " },
        { 2, "Durchschnittliche Zeit pro Ebene: " },
        { 3, "Schnellste Zeit in einer Ebene: " }
    };
    private List<int> _integerStatistics; // [_raetselDone, _levelFinished, _keysCollected, _enemysKilled]
    private Dictionary<int, string> _dictionaryPrefixTextIntValues = new Dictionary<int, string>
    {
        { 0, "Rätsel gelöst: " },
        { 1, "Level beendet: " },
        { 2, "Schlüssel gesammelt: " },
        { 3, "Gegner getötet: " }
    };
    // Liste für alle bisherigen Levelzeiten - aus der dann die schnellste Levelzeit und die Durchschnittszeit berechnet wird:
    private List<float> _allLevelTimesSoFar;
    // Mit diesem ENUM kann an entscheidenden Stellen entschieden werden, welche Statistik wir bearbeiten:
    public enum StatisticType
    {
        DmgDone,
        DmgTaken,
        AvarageLevelTime,
        FastestLevelTime,
        RaetselDone,
        LevelFinished,
        KeysCollected,
        EnemysKilled
    };
    private StatisticType _statisticType;
    
    // Schrift (wird reingegeben):
    private SpriteFont _font;
    private int _spaceBetweenTextLines;

    // Für Hintergrund hinter dem Tet:
    private Texture2D _whitePixel;
    private Vector2 _positionOfStatisticsDrawBox = new Vector2(100, 140); // Position der oberen linken Ecke der Box in der der Text steht.
    private int _paddingInside = 15; // Versatz des Textes in die Mitte der Box.
    
    // Variablen für das Speichern und Laden:
    private SavedStatisticsData _statisticsData;
    private const string PATH = "savedStatisticsData.json";
    
    public StatisticsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        // Screen size anpassungen
        _currentScreen = ScreenManager.currentScreen;
        
        // Schriftart laden + zugehörige Variablen:
        _font = content.Load<SpriteFont>("JerseyRegularFont");
        _spaceBetweenTextLines = 10;

        // Statistik-Variablen initialisieren:
        _floatStatistics = new List<float> {0f, 0f, 0f, 0f};
        _integerStatistics = new List<int> {0, 0, 0, 0};
        _allLevelTimesSoFar = new List<float> { 0f };
        
        // Hintergrundbild über gesamtes Fenster strecken
        _StatisticsMenuBackgroundTexture = content.Load<Texture2D>("StatisticsMenu_Background");
 

        // Weißes Pixel erstellen für den Hintergrund hinter den Statistiken:
        _whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        
        // Daten aus der Json-Datei laden, die die Statistiken gespeichert hat:
        _statisticsData = StatisticsToJsonLoad();
        
        // Button Textures sind fest:
        _resetButtonTexture = content.Load<Texture2D>("ResetStatistics");
        _mainMenuButtonTexture = content.Load<Texture2D>("ResetStatistics");

        // alle anderen Button-Eigenschaften sind variabel:
        UpdateButtons();
        _prevMouseState = Mouse.GetState();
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
        _resetButton = new Button("Reset Statistics", _resetButtonTexture, _resetButtonPosition,
            new Vector2(_resetButtonTexture.Width, _resetButtonTexture.Height) * 1f * scale, () =>
            {
                ResetAllStatistics();
                Console.WriteLine("Statistics Reset Button pressed!");
            });
    
        _mainMenuButtonPosition = new Vector2(_mainMenuHitbox.X, _mainMenuHitbox.Y);
        _mainMenuButton = new Button("Zum Hauptmenu", _mainMenuButtonTexture, _mainMenuButtonPosition,
            new Vector2(_mainMenuButtonTexture.Width, _mainMenuButtonTexture.Height) * 1f * scale, () =>
            {
                Console.WriteLine("Back to Home Button pressed!");
                Globals.MainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                Globals.CurrentlyActiveScene.activeScene = Scenes.MAINMENU;
            });
    
        ScreenManager.ScreenWasAdjusted();
    }

    public void Update()
    {
        // Abfragen, ob der Reset-Button gedrückt wurde:
        var mouseState = Mouse.GetState();
        _resetButton.Update(mouseState, _prevMouseState);
        _mainMenuButton.Update(mouseState, _prevMouseState);
        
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
    
    public void RaiseStatistic(float value, StatisticType statisticType)
    {
        // _floatStatistics = [_dmgDone, _dmgTaken, _avarageLevelTime, _fastestLevelTime]

        // Hier für float.
        // Den entsprechenden Wert erhöhen:
        switch (statisticType)
        {
            case StatisticType.DmgDone:
                _floatStatistics[0] += value;
                _statisticsData.DmgDone = _floatStatistics[0];
                break;
            case StatisticType.DmgTaken:
                _floatStatistics[1] += value;
                _statisticsData.DmgTaken = _floatStatistics[1];
                break;
            case StatisticType.AvarageLevelTime:
            case StatisticType.FastestLevelTime:
                // Wenn der erste Eintrag noch 0f ist, dann ist die Liste noch frisch initialisiert.
                // In dem Fall wird der erste Eintrag überschrieben. Sonst wird an die List angehängt.
                if (_allLevelTimesSoFar[0] == 0f)
                {
                    _allLevelTimesSoFar[0] = value;
                }
                else
                {
                    _allLevelTimesSoFar.Add(value); // Levelzeit in die Liste einfügen
                }
                // AvarageLevelTime ausrechnen und in Statistiken schreiben:
                if (_allLevelTimesSoFar.Count >= 0)
                {
                    _floatStatistics[2] = _allLevelTimesSoFar.Average();
                }
                else
                {
                    _floatStatistics[2] = value;
                }
                _statisticsData.AverageLevelTime = _floatStatistics[2];
                // FastestLevelTime berechnen und in Statistiken schreiben:
                if (_allLevelTimesSoFar.Count >= 0)
                {
                    _floatStatistics[3] = _allLevelTimesSoFar.Min();
                }
                else
                {
                    _floatStatistics[3] = value;
                }
                _statisticsData.FastestLevelTime = _floatStatistics[3];
                break;
            case StatisticType.RaetselDone:
                _integerStatistics[0] += (int)value;
                _statisticsData.RaetselDone = _integerStatistics[0];
                break;
            case StatisticType.LevelFinished:
                _integerStatistics[1] += (int)value;
                _statisticsData.LevelFinished = _integerStatistics[1];
                break;
            case StatisticType.KeysCollected:
                _integerStatistics[2] += (int)value;
                _statisticsData.CountKeys = _integerStatistics[2];
                break;
            case StatisticType.EnemysKilled:
                _integerStatistics[3] += (int)value;
                _statisticsData.EnemiesKilled = _integerStatistics[3];
                break;
        }
        
        // Aktuelle Statistik speichern:
        StatisticsToJsonSave();
    }
    
    private void StatisticsToJsonSave()
    {
        // Serialisiere die Instanz in JSON und speichere sie in der Datei:
        // (Wenn die Datei noch nicht vorhanden ist, sollte die Datei automatisch erstellt werden.)
        string jsonString = JsonSerializer.Serialize(_statisticsData);
        File.WriteAllText(PATH, jsonString);
    }

    private SavedStatisticsData StatisticsToJsonLoad()
    {
        // Wenn die Datei nicht existiert wird mit der Methode 'StatisticsToJsonSave()' eine neue Datei erstellt:
        if (!File.Exists(PATH))
        {
            _statisticsData = new SavedStatisticsData();
            StatisticsToJsonSave();
        }
        // Lese die JSON-Datei und deserialisiere sie in eine Instanz der Klasse:
        string jsonString = File.ReadAllText(PATH);
        SavedStatisticsData save = JsonSerializer.Deserialize<SavedStatisticsData>(jsonString);
        
        // Werte aus der gespeicherten Datei laden:
        _floatStatistics[0] = save.DmgDone; // DmgDone / Schaden gemacht
        _floatStatistics[1] = save.DmgTaken; // DmgTaken / Schaden erhalten
        _floatStatistics[2] = save.AverageLevelTime; // AvarageLevelTime / Durchschnittliche Zeit in einer Ebene
        _floatStatistics[3] = save.FastestLevelTime; // FastestLevelTime / Schnellste Zeit in einer Ebene
        _integerStatistics[0] = save.RaetselDone; // RaetselDone / Anzahl Rätsel gelöst
        _integerStatistics[1] = save.LevelFinished; // LevelFinished / Antahl beendeter Ebenen
        _integerStatistics[2] = save.CountKeys; // KeysCollected / Anzahl bisher gesammelter Schlüssel
        _integerStatistics[3] = save.EnemiesKilled; // EnemysKilled / Anzahl erledigter Gegner bisher
        
        return save;
    }

    public void ResetAllStatistics()
    {
        // Setze die Statistiken alle auf 0 zurück:
        _statisticsData = new SavedStatisticsData();
        StatisticsToJsonSave();
        StatisticsToJsonLoad();
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);

                
        // BACKGROUND
        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _StatisticsMenuBackgroundTexture.Width, _StatisticsMenuBackgroundTexture.Height);
        // Zeichne das Bild
        spriteBatch.Draw(_StatisticsMenuBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.WhiteSmoke);

        // Hintergrund hinter dem Text malen:
        //Rectangle textBackground = new Rectangle((int)_positionOfStatisticsDrawBox.X, (int)_positionOfStatisticsDrawBox.Y, Globals.Graphics.PreferredBackBufferWidth / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
        //spriteBatch.Draw(_whitePixel, textBackground, Color.White);
        
        // Werte aus der Float-Liste alle malen:
        string textToWrite = "";
        int index = 0;
        int linesPrintedCounter = 0;
        foreach (var value in _floatStatistics)
        {
            string text = $"{_dictionaryPrefixTextFloatValues[index]}{Math.Ceiling(_floatStatistics[index])}";
            Vector2 position = new Vector2(ScreenManager.Pos1.X ,
                ScreenManager.Pos4.Y +
                linesPrintedCounter * (25 + _spaceBetweenTextLines));
            spriteBatch.DrawString(_font, text, position, Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
            index += 1;
            linesPrintedCounter += 1;
        }
        index = 0; // Zum Start der neuen Liste wieder resetten.
        // Werte aus der Integer-Liste malen:
        foreach (var value in _integerStatistics)
        
        {
            string text = $"{_dictionaryPrefixTextIntValues[index]}{_integerStatistics[index]}";
            Vector2 position = new Vector2(ScreenManager.Pos1.X,
                ScreenManager.Pos5.Y +
                linesPrintedCounter * (25 + _spaceBetweenTextLines));

            spriteBatch.DrawString(_font, text, position, Color.White, 0f, Vector2.Zero, 1.2f* ScreenManager.scaleFactor, SpriteEffects.None, 0f);
            index += 1;
            linesPrintedCounter += 1;
        }
        // Zurücksetzen
        index = 0;
        linesPrintedCounter = 0;
        
        // Draw Reset Button:
        _resetButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
    }
}