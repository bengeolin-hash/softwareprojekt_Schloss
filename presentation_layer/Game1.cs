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


    // Scene and Screens Management
    private Scenes activeScene;
    private LevelScene _levelScene; // Das ist der Bildschirm in dem das Level ist und man das Spiel spielt
    private MainMenuScene _mainMenuScene; // Das ist der Bildschirm in dem das Hauptmenu ist
    private OptionsMenu _optionsMenu; // Das ist der Bildschirm in dem man verschiede Menus öffnen kann

    private bool spacePressed = false;
    private HUD _hud;
    private Inventory _inventory;
    private GraphicsDeviceManager _graphics;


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
        // Lade Texturen für Waffen und Heiltränke (Beispieltexturen)
        Texture2D swordTexture = Content.Load<Texture2D>("Sword");
        Texture2D bowTexture = Content.Load<Texture2D>("Bow");
        Texture2D magicStaffTexture = Content.Load<Texture2D>("MagicStaff");
        Texture2D healthPotionTexture = Content.Load<Texture2D>("HealthPotion");
        // Initialisiere das Inventar mit den Texturen
        _inventory = new Inventory(swordTexture, bowTexture, magicStaffTexture, healthPotionTexture);
        // Erstelle das HUD und übergebe das Inventar
        _hud = new HUD(Content.Load<SpriteFont>("Font"), null, null, _inventory);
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

        // Update-Logik für Waffenwechsel und Tranknutzung
        if (Keyboard.GetState().IsKeyDown(Keys.D1))
            _inventory.EquipWeapon(1); // Waffe 1 (z.B. Schwert)
        if (Keyboard.GetState().IsKeyDown(Keys.D2))
            _inventory.EquipWeapon(2); // Waffe 2 (Bogen)
        if (Keyboard.GetState().IsKeyDown(Keys.D3))
            _inventory.EquipWeapon(3); // Waffe 3 (Zauberstab)

        if (Keyboard.GetState().IsKeyDown(Keys.H)) // Taste für Heiltrank
            _inventory.ToggleHealthPotion(true);
        if (Keyboard.GetState().IsKeyDown(Keys.J)) // Taste, um Heiltrank abzulegen
            _inventory.ToggleHealthPotion(false);

        _hud.Update(100, 5, "Sword"); // Beispielaufruf für Update des HUDs
        base.Update(gameTime);
        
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
        _hud.Draw(_spriteBatch); // HUD zeichnen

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
