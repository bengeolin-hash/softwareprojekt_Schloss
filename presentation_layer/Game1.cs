using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Vector2 = Microsoft.Xna.Framework.Vector2;



namespace Schloss;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Song _backgroundMusic;
    
    // Scene and Screens Management
    private Scenes activeScene;
    private LevelScene _levelScene; // Das ist der Bildschirm in dem das Level ist und man das Spiel spielt
    private MainMenuScene _mainMenuScene; // Das ist der Bildschirm in dem das Hauptmenu ist
    private OptionsMenu _optionsMenu; // Das ist der Bildschirm in dem man verschiede Menus öffnen kann

    private bool spacePressed = false;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        activeScene =
            Scenes.MAINMENU; // Bedeutet, dass das erste Menu, wenn man das Spiel startet, das Haupt Menu sein soll
    }

    protected override void Initialize()
    {
        _levelScene = new LevelScene(Content, _spriteBatch, _graphics);
        _mainMenuScene = new MainMenuScene(Content);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _backgroundMusic = Content.Load<Song>("backgroundMusic"); // Musikdatei laden
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Play(_backgroundMusic);
    }
    
    protected override void UnloadContent()
        {
            // Stellt sicher, dass Musik gestoppt wird, wenn Spiel beendet wird
            MediaPlayer.Stop();
            base.UnloadContent();
        }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_mainMenuScene.sceneChanged == true)
        {
            activeScene = Scenes.LEVEL;
        }
        
        /*
        if (Keyboard.GetState().IsKeyDown(Keys.Space) && spacePressed == false)
        {
            spacePressed = true;
            if (activeScene == Scenes.MAINMENU) activeScene = Scenes.LEVEL;
            else if (activeScene == Scenes.LEVEL) activeScene = Scenes.MAINMENU;
        }

        if (Keyboard.GetState().IsKeyUp(Keys.Space))
        {
            spacePressed = false;
        }*/

        switch (activeScene)
        {
            case Scenes.MAINMENU:
                _mainMenuScene.Update();
                break;
            case Scenes.OPTIONS:
                break;
            case Scenes.LEVEL:
                _levelScene.Update(gameTime);
                break;
        }
    }
    
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.White);
  
        _spriteBatch.Begin(SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointWrap, null, null);


        switch (activeScene)
        {
            case Scenes.MAINMENU:
                _mainMenuScene.Draw(_spriteBatch);
                break;
            case Scenes.OPTIONS:
                break;
            case Scenes.LEVEL:
                _levelScene.Draw(_spriteBatch);
                break;
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }

}
