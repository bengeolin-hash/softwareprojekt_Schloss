using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Schloss.logic_layer;


namespace Schloss
{
    /*
     * InGameScene ist eine Oberklasse für die LevelScene und die RoomScene und beinhaltet Variablen und Methoden die bei
     * beiden Klassen gleichen sind.
     *
     * Also sind alle Variablen hier in der Klasse die Variablen die von beiden Szenen genutzt werden. In den Klassen
     * der jeweiligen Szenen findet man dann die Szenen-spezifischen Variablen und Methoden.
     * 
     * In der Draw und Update Funktion wird im Switch Statement zwischen LevelScene und RoomScene unterschieden. Nachdem
     * Switch Statement werden dann Sachen gedrawt / Geupdated die immer geupdated werden müssen. Unabhängig von der Szene
     * 
     */
    
    
    public class InGameScene : InputHandler
    {
        protected Inventory _inventory;
        protected Floor floor;
        protected Door _door;    // created in room or level
        protected GraphicsDeviceManager _graphics;
        protected MainMenuScene _mainMenuScene;
        protected Texture2D _backgroundTexture;
        protected Player _player;
        protected Texture2D _playerSpriteSheet;
        protected Texture2D _keysTexture;
        private SpriteFont font;
        protected Texture2D _doorTexture;

        // Wall-Textures
        protected Texture2D _down;
        protected Texture2D _smallDown;
        protected Texture2D _downLeft;
        protected Texture2D _downRight;
        protected Texture2D _midPiece;
        protected Texture2D _smallMidPiece;
        protected Texture2D _up;
        protected Texture2D _smallUp;
        protected Texture2D _upLeft;
        protected Texture2D _upRight;

        private const string PATH = "savedData.json";
        protected SavedData _savedData;

        protected ContentManager _content;
        protected Texture2D _tutorialOverlay;

        private Song swordHit;
        private Song gunShot;
        private Song collision;

        private World _world;
        
        // Szenen wechsel
        public ScenesClass _activeScene;
        
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Weapon> _allItems;
        private int minimumDistanceToPickUpItem = 50;

        public InGameScene(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene, ScenesClass activeScene, Inventory inventory)
        {
            _content = content;
            _graphics = graphics;
            _mainMenuScene = mainMenuScene;
            _activeScene = activeScene;

            _world = new World(new(Load().X_position, Load().Y_position));

            // Initialisierung von Content und Assets
            _backgroundTexture = _content.Load<Texture2D>("background");
            _keysTexture = _content.Load<Texture2D>("keys");
            _tutorialOverlay = _content.Load<Texture2D>("Tutorial");
            font = _content.Load<SpriteFont>("font");
            _doorTexture = _content.Load<Texture2D>("door");
            // Wall-Sprites
            _down = content.Load<Texture2D>("WallSprites/down");
            _smallDown = content.Load<Texture2D>("WallSprites/smallDown");
            _downLeft = content.Load<Texture2D>("WallSprites/downLeft");
            _downRight = content.Load<Texture2D>("WallSprites/downRight");
            _midPiece = content.Load<Texture2D>("WallSprites/midPiece");
            _smallMidPiece = content.Load<Texture2D>("WallSprites/smallMidPiece");
            _up = content.Load<Texture2D>("WallSprites/up");
            _smallUp = content.Load<Texture2D>("WallSprites/smallUp");
            _upLeft = content.Load<Texture2D>("WallSprites/upLeft");
            _upRight = content.Load<Texture2D>("WallSprites/upRight");

            // Sound laden
            swordHit = _content.Load<Song>("sword");
            gunShot = _content.Load<Song>("shot1");
            collision = _content.Load<Song>("collision2");

            // Spieler und Welt initialisieren
            _player = new Player(4, 1, content, graphics);
            floor = new Floor(10, _backgroundTexture);
            _inventory = inventory;
            _allItems = [];
            
            _savedData = Load();
        }

        public void Update(Scenes scenes, GameTime gameTime, LevelScene levelScene, RoomScene roomScene)
        {
            // Aktualisiere den Spieler
            _player.Update(gameTime);
            InGameScene realScene = this;       // "this" is neither roomScene nor levelScene but we need them to change scene (via door)
            switch (scenes)
            {
                case Scenes.LEVEL:
                    _world = levelScene.Update(gameTime);
                    realScene = levelScene;
                    break;
                case Scenes.ROOM:
                    _world = roomScene.Update(gameTime);
                    realScene = roomScene;
                    break;
            }

            Input(realScene);
        }

        private void Input(InGameScene realScene)
        {
            var keyboardState = Keyboard.GetState();
            

            //attack-mode
            if (Mouse.GetState().LeftButton == ButtonState.Pressed) { _player.attacking = true; }
            
            // Waffen wechseln (Testzwecke)
            HandleKeyInput(keyboardState, Keys.D0, () => _inventory.SwitchWeapon(0));
            HandleKeyInput(keyboardState, Keys.D1, () => _inventory.SwitchWeapon(1));
            HandleKeyInput(keyboardState, Keys.D2, () => _inventory.SwitchWeapon(2));
            HandleKeyInput(keyboardState, Keys.D3, () => _inventory.SwitchWeapon(3));
            HandleKeyInput(keyboardState, Keys.D4, () => _inventory.SwitchWeapon(4));

            // Gegenstände aufnehmen
            HandleKeyInput(keyboardState, Keys.F, () => PickUpItem());
            HandleKeyInput(keyboardState, Keys.Z, () => CreateExampleItem());
            
            // zwischen Level und Room wechseln
            HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene(realScene));

            // Spiel speichern
            HandleKeyInput(keyboardState, Keys.M, () => Save());
            
            // zwischen Level und Room wechseln
            HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene(realScene));
            
        }
// demo use only. swiching through all weapons with "Z" 
        protected void CreateExampleItem()
        {
            
            if (_inventory.CurrentWeapon.WeaponType is WeaponType.Sword)
            {
                Console.Write("Sword switched to Dagger");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Dagger, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
            {
                Console.Write("Dagger switched to Axe");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Axe, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
            {
                Console.Write("Axe switched to Speer");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Speer, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
            {
                Console.Write("Speer switched to Sword");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }            
            else
            {
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }        }
        
        protected void PickUpItem()
        {
            if (_allItems != null)
            {
                foreach (var item in _allItems.ToList())
                {
                    var distance = MathUtils.GetDistance(_world.position, item.ItemPosition - _player.position);
                    Console.WriteLine($"Distance to Item '{item.WeaponType}': {distance}");
                 
                    if (distance <= minimumDistanceToPickUpItem)
                    {
                        _inventory.PickUpItem(item);
                        _allItems.Remove(item);
                    }
                }
            }

        }

        void ChangeScene(InGameScene realScene)
        {
            /* check if player and door overlap for this we need to do:
             * 1: use realScene to access correct door and correct world.position
             * 2: transfer _doors Rectancle in same Coordinatespace as player
             * 3: for this copy of r is needed to be modified without changing the original
             */
            Rectangle r = realScene._door.getBoundingBox();
            Rectangle re = new Rectangle(r.X - (int) _world.position.X,
                r.Y - (int) _world.position.Y, r.Width, r.Height);
            if (_activeScene.activeScene == Scenes.LEVEL &&
                 CheckCollisionRectangle(re, _player.getBoundingBox()))
            {
                _activeScene.activeScene = Scenes.ROOM;
            }
            else if (_activeScene.activeScene == Scenes.ROOM &&
                CheckCollisionRectangle(re, _player.getBoundingBox()))
            {
                _activeScene.activeScene = Scenes.LEVEL;
            }
        }

        // for switching between room and level (we may want to move it to CollisionManager?)
        // true if Rectancles overlap, false if not
        private static bool CheckCollisionRectangle(Rectangle r1, Rectangle r2)
        {
            if (r1.Y < r2.Y + r2.Height && r1.Y + r1.Height > r2.Y &&
                r1.X < r2.X + r2.Width && r1.X + r1.Width > r2.X) return true;
            return false;
        }

        public void Draw(Scenes scene, SpriteBatch spriteBatch, LevelScene levelScene, RoomScene roomScene)
        {
            switch (scene)
            {
                case Scenes.LEVEL:
                    levelScene.Draw(spriteBatch);
                    break;
                case Scenes.ROOM:
                    roomScene.Draw(spriteBatch);
                    break;
            }
            
            // Zeichne gemeinsame Inhalte
            _player.Draw(spriteBatch, _world.position);
            
            DrawInventory(spriteBatch);
            DrawHud(spriteBatch);
            DrawItems(spriteBatch);
        }

        private void DrawItems(SpriteBatch spriteBatch)
        {
            // Zeichne alle Items
            if (_allItems != null)
                foreach (var item in _allItems)
                {
                    spriteBatch.Draw(item.ItemTexture, item.ItemPosition - _world.position, Color.White);
                }
        }
        
        private void DrawInventory(SpriteBatch spriteBatch)
        {
            // Die aktuell im "Inventory" ausgerüstete Waffe auf der Spielfigur malen
            if (_inventory.CurrentWeapon != null)
            {
                _player.attacking = _inventory.CurrentWeapon.Attack(_player.attacking);   // change weapon properties according to attack stage
                spriteBatch.Draw(_inventory.CurrentWeapon.ItemTexture,_player.position+_inventory.CurrentWeapon.position, null, Color.White, _inventory.CurrentWeapon.angle, Vector2.Zero, new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
            }
        }
        
        
        private void DrawHud(SpriteBatch spriteBatch)
        {
            // Zeichne HUD-Elemente (Waffen, Schlüssel)
            if (_inventory.CurrentWeapon != null)
            {
                Vector2 textSize = font.MeasureString(_inventory._currentSlot.ToString());

                // Das hier ist ein Text der anzeigt welchen Waffenslot man gerade ausgerüstet hat
                spriteBatch.DrawString(font, _inventory._currentSlot.ToString(), new Vector2(
                        _graphics.GraphicsDevice.Viewport.Width - textSize.X - 10, // 10px margin from the right
                        _graphics.GraphicsDevice.Viewport.Height - textSize.Y - 10 // 10px margin from the bottom
                    )
                    , Color.White);
                spriteBatch.Draw(_inventory.CurrentWeapon.ItemTexture,
                    new Vector2(_graphics.PreferredBackBufferWidth - 64, _graphics.PreferredBackBufferHeight - 64),
                    null, Color.White, 0f, Vector2.Zero, new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
            }
            
            spriteBatch.Draw(_keysTexture,
                new Vector2(_graphics.PreferredBackBufferWidth - 64, 0), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
        }


        protected void Save()
        {
            _savedData ??= new SavedData();

            
            _savedData.X_position = _world.position.X;
            _savedData.Y_position = _world.position.Y;
            
            var serializedData = JsonSerializer.Serialize(_savedData);
            File.WriteAllText(PATH, serializedData);
            Console.WriteLine($"Saved : {_savedData.X_position}; {_savedData.Y_position}, world.position.x = {_world.position.X}, world.position.y = {_world.position.Y}");
        }
        
        // Die Funktion Reset() setzt die Spieldaten auf den Stand eines neuen Spiels
        // TODO: Diese Funktion noch auf das Zurücksetzen aller Daten erweitern
        protected void Reset()
        {
            _savedData ??= new SavedData();

            _world = new World(Vector2.Zero);
            _savedData.X_position = _world.position.X;
            _savedData.Y_position = _world.position.X;
            
            var serializedData = JsonSerializer.Serialize(_savedData);
            File.WriteAllText(PATH, serializedData);
            Console.WriteLine($"Reset: {_savedData.X_position}; {_savedData.Y_position} world.position.x = {_world.position.X} world.position.y = {_world.position.Y}");
        }

        protected SavedData Load()
        {
            if (File.Exists(PATH))
            {
                var fileContents = File.ReadAllText(PATH);
                return JsonSerializer.Deserialize<SavedData>(fileContents);
            }
            else
            {
                Console.WriteLine($"No Save File: {PATH}");
                Reset();
                return Load();
            }
        }
        
        public void LoadOrResetFunction()
        {
            // Lade gespeicherte Daten
            switch (_mainMenuScene.MainMenuChoice)
            {
                case MainMenuChoice.LOADGAME:
                    _savedData = Load();
                    Console.WriteLine($"Loaded old game! world.position={(_savedData.X_position.ToString(), _savedData.Y_position)}");
                    _mainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                    break;
                case MainMenuChoice.NEWGAME:
                    Reset(); // Setzt die Json-Datei auf die Standardwerte zurück
                    Console.WriteLine($"Reset()");
                    _savedData = Load();
                    Console.WriteLine($"Loaded the reset Data! world.position={_world.position.ToString()}");
                    _mainMenuScene.MainMenuChoice = MainMenuChoice.NOTCHOSEN;
                    break;
                case MainMenuChoice.NOTCHOSEN:
                    // _savedData = Load();
                    break;
                default:
                    _savedData = Load();
                    break;
            }
        }


    }
}
