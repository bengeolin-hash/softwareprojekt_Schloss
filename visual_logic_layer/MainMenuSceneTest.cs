using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss.visual_logic_layer;

public class MainMenuSceneTest
{
    private GraphicsDeviceManager _graphics;
    private List<Button> _buttons;
    private Texture2D _backgroundTexture;
    private float _stretchBackgroundBy;

    private MouseState _previousMouseState;

    public MainMenuChoice MainMenuChoice;
    private ScenesClass _activeScene;

    public MainMenuSceneTest(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _activeScene = activeScene;
        MainMenuChoice = MainMenuChoice.NOTCHOSEN;

        // Hintergrundtextur laden
        _backgroundTexture = content.Load<Texture2D>("MainMenu_Background");
        _stretchBackgroundBy = _backgroundTexture.Width > _graphics.PreferredBackBufferWidth
            ? (float)_backgroundTexture.Width / _graphics.PreferredBackBufferWidth
            : (float)_graphics.PreferredBackBufferWidth / _backgroundTexture.Width;

        // Button-Größe und Position
        var buttonSize = new Vector2(300, 60);
        var positionOfFirstButton = new Vector2(_graphics.PreferredBackBufferWidth / 2 - buttonSize.X / 2, 100);
        var gapBetweenButtons = 10;

        // Buttons initialisieren
        _buttons = new List<Button>
        {
            new Button("Neues Spiel", content.Load<Texture2D>("MainMenuButton_NeuesSpiel"), positionOfFirstButton, buttonSize, () =>
            {
                MainMenuChoice = MainMenuChoice.NEWGAME;
                _activeScene.activeScene = Scenes.LEVEL;
            }),
            new Button("Spiel Laden", content.Load<Texture2D>("MainMenuButton_SpielLaden"), positionOfFirstButton + new Vector2(0, (buttonSize.Y + gapBetweenButtons) * 1), buttonSize, () =>
            {
                MainMenuChoice = MainMenuChoice.LOADGAME;
                _activeScene.activeScene = Scenes.LEVEL;
            }),
            new Button("Achievements", content.Load<Texture2D>("MainMenuButton_Achievements"), positionOfFirstButton + new Vector2(0, (buttonSize.Y + gapBetweenButtons) * 2), buttonSize, () =>
            {
                _activeScene.activeScene = Scenes.ACHIEVEMENTS;
            }),
            new Button("Statistiken", content.Load<Texture2D>("MainMenuButton_Statistiken"), positionOfFirstButton + new Vector2(0, (buttonSize.Y + gapBetweenButtons) * 3), buttonSize, () =>
            {
                _activeScene.activeScene = Scenes.STATISTICS;
            }),
            new Button("Optionen", content.Load<Texture2D>("MainMenuButton_Optionen"), positionOfFirstButton + new Vector2(0, (buttonSize.Y + gapBetweenButtons) * 4), buttonSize, () =>
            {
                _activeScene.activeScene = Scenes.OPTIONS;
            }),
            new Button("Spiel Beenden", content.Load<Texture2D>("MainMenuButton_SpielBeenden"), positionOfFirstButton + new Vector2(0, (buttonSize.Y + gapBetweenButtons) * 5), buttonSize, () =>
            {
                _activeScene.activeScene = Scenes.EXIT;
            })
        };

        // Beispiel: Deaktivieren des "Spiel Laden"-Buttons, wenn kein gespeichertes Spiel vorhanden ist
        bool hasSavedGame = false; // Beispielbedingung
        _buttons[1].SetEnabled(hasSavedGame);

        _previousMouseState = Mouse.GetState();
    }

    public void Update()
    {
        var mouseState = Mouse.GetState();

        foreach (var button in _buttons)
        {
            button.Update(mouseState, _previousMouseState);
        }

        _previousMouseState = mouseState;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_backgroundTexture, new Vector2(0, 0), null, Color.White, 0f, Vector2.Zero, 1f * _stretchBackgroundBy, SpriteEffects.None, 0f);

        foreach (var button in _buttons)
        {
            button.Draw(spriteBatch);
        }
    }
}
