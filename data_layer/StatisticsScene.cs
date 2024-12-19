using System; // Für Math
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics; // Für Dictionary
using Microsoft.Xna.Framework.Content;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using System.Collections.Generic;
using System.Diagnostics; // Für List
namespace Schloss.data_layer;


/*
Statistiken (Text aus GDD Beta):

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


 */

public class StatisticsScene
{
    private GraphicsDeviceManager _graphics;
    
    // Background Variablen:
    private Texture2D _StatisticsMenuBackgroundTexture;
    private float _stretchBackgroundBy;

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
        { 0, "Raetsel geloest: " },
        { 1, "Level beendet: " },
        { 2, "Schluessel gesammelt: " },
        { 3, "Gegner getoetet: " }
    };
    // Mit diesem ENUM kann an entscheidenden Stellen entschieden werden, welche Statistik wir bearbeiten:
    private enum StatisticType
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
    
    public void Update()
    {
        // ...
    }
    
    public StatisticsScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        
        // Schriftart laden + zugehörige Variablen:
        _font = content.Load<SpriteFont>("font");
        _spaceBetweenTextLines = 10;

        // Statistik-Variablen initialisieren:
        _floatStatistics = new List<float> {0f, 0f, 0f, 0f};
        _integerStatistics = new List<int> {0, 0, 0, 0};
        
        // Hintergrundbild über gesamtes Fenster strecken
        _StatisticsMenuBackgroundTexture = content.Load<Texture2D>("StatisticsMenu_Background");
        if (_StatisticsMenuBackgroundTexture.Width > _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = (float)_StatisticsMenuBackgroundTexture.Width / _graphics.PreferredBackBufferWidth;
        } else if (_StatisticsMenuBackgroundTexture.Width < _graphics.PreferredBackBufferWidth)
        {
            _stretchBackgroundBy = _graphics.PreferredBackBufferWidth / (float)_StatisticsMenuBackgroundTexture.Width;
        }
        else
        {
            _stretchBackgroundBy = 1;
        }

        // Weißes Pixel erstellen für den Hintergrund hinter den Statistiken:
        _whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        
    }

    private void RaiseStatistic(float value, StatisticType statisticType)
    {
        // _floatStatistics = [_dmgDone, _dmgTaken, _avarageLevelTime, _fastestLevelTime]
        
        // Hier für float.
        // Den entsprechenden Wert erhöhen:
        switch (statisticType)
        {
            case StatisticType.DmgDone:
                _floatStatistics[0] += value;
                break;
            case StatisticType.DmgTaken:
                _floatStatistics[1] += value;
                break;
            case StatisticType.AvarageLevelTime:
                _floatStatistics[2] += value;
                break;

            case StatisticType.FastestLevelTime:
                _floatStatistics[3] += value;
                break;

        }
    }
    
    private void RaiseStatistic(int value, StatisticType statisticType)
    {
        // _integerStatistics = [_raetselDone, _levelFinished, _keysCollected, _enemysKilled]
        
        // Hier für integer.
        // Den entsprechenden Wert erhöhen:
        switch (statisticType)
        {
            case StatisticType.RaetselDone:
                _integerStatistics[0] += value;
                break;
            case StatisticType.LevelFinished:
                _integerStatistics[1] += value;
                break;
            case StatisticType.KeysCollected:
                _integerStatistics[2] += value;
                break;
            case StatisticType.EnemysKilled:
                _integerStatistics[3] += value;
                break;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Hintergrundbild malen:
        spriteBatch.Draw(_StatisticsMenuBackgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);
        
        // Hintergrund hinter dem Text malen:
        Rectangle textBackground = new Rectangle((int)_positionOfStatisticsDrawBox.X, (int)_positionOfStatisticsDrawBox.Y, _graphics.PreferredBackBufferWidth / 2, 8 * (25 + _spaceBetweenTextLines) + _paddingInside);
        spriteBatch.Draw(_whitePixel, textBackground, Color.White);
        
        // Werte aus der Float-Liste alle malen:
        string textToWrite = "";
        int index = 0;
        int linesPrintedCounter = 0;
        foreach (var value in _floatStatistics)
        {
            spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextFloatValues[index]}{Math.Ceiling(_floatStatistics[index])}"), new Vector2((int)_positionOfStatisticsDrawBox.X + _paddingInside, (int)_positionOfStatisticsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.Black);
            index += 1;
            linesPrintedCounter += 1;
        }
        index = 0; // Zum Start der neuen Liste wieder resetten.
        // Werte aus der Integer-Liste malen:
        foreach (var value in _integerStatistics)
        {
            spriteBatch.DrawString(_font, ($"{_dictionaryPrefixTextIntValues[index]}{_integerStatistics[index]}"), new Vector2((int)_positionOfStatisticsDrawBox.X + _paddingInside, (int)_positionOfStatisticsDrawBox.Y + _paddingInside + linesPrintedCounter * (25 + _spaceBetweenTextLines)), Color.Black);
            index += 1;
            linesPrintedCounter += 1;
        }
        // Zurücksetzen
        index = 0;
        linesPrintedCounter = 0;
    }
}