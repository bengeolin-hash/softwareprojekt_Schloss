using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Schloss.data_layer;
using Schloss.logic_layer;



namespace Schloss.visual_logic_layer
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
        protected Door _door;    // created in room or level
        protected GraphicsDeviceManager _graphics;
        protected MainMenuScene _mainMenuScene;
        protected Player _player;
        protected Trude _trude;
        protected Texture2D _playerSpriteSheet;
        protected Texture2D _keysTexture;
        private SpriteFont font;
        public SoundManager _soundManager;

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
        private SavedData _savedData;

        private ContentManager _content;

        private Song swordHit;
        private Song gunShot;
        private Song collision;

        protected World _world;
        
        // Szenen wechsel
        private Game1 _game;
        
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Weapon> _allItems;
        private int minimumDistanceToPickUpItem = 50;
        
        CollisonManager _collisonManager;
        
        // Für lebensanzeige
        Texture2D whitePixel;


        public InGameScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude)
        {
            _content = content;
            _graphics = graphics;
            _mainMenuScene = mainMenuScene;
            _game = game;
            _savedData = Load();
            _soundManager = new SoundManager(_content);

            if (_savedData != null)
            {
                _world = new World(new Vector2 (_savedData.X_position, _savedData.Y_position));
            }
            // Initialisierung von Content und Assets
            _keysTexture = _content.Load<Texture2D>("keys");
            font = _content.Load<SpriteFont>("font");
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

            // Sound laden (used here: swordHit, gunShot, collision
            swordHit = _content.Load<Song>("footstep_normal");
            gunShot = _content.Load<Song>("footstep_normal");
            collision = _content.Load<Song>("footstep_normal");

            // Spieler und Welt initialisieren
            _player = player;
            _trude = trude;
            _inventory = inventory;
            _allItems = [];       
            
            // Weißes Pixel erstellen
            whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
            whitePixel.SetData(new[] { Color.White });
        }

        public virtual void Update(GameTime gameTime)
        {
            // Aktualisiere den Spieler
            _player.Update(gameTime);
            var keyboardState = Keyboard.GetState();
            //attack-mode
            if (Mouse.GetState().LeftButton == ButtonState.Pressed) { _player.attacking = true; }
            
            // Aktualisiere Trude
            _trude.Update(gameTime, _world);
            
            // Waffen wechseln (Testzwecke)
            HandleKeyInput(keyboardState, Keys.D0, () => _inventory.SwitchWeapon(0));
            HandleKeyInput(keyboardState, Keys.D1, () => _inventory.SwitchWeapon(1));
            HandleKeyInput(keyboardState, Keys.D2, () => _inventory.SwitchWeapon(2));
            HandleKeyInput(keyboardState, Keys.D3, () => _inventory.SwitchWeapon(3));
            HandleKeyInput(keyboardState, Keys.D4, () => _inventory.SwitchWeapon(4));

            // Gegenstände aufnehmen
            // HandleKeyInput(keyboardState, Keys.F, () => PickUpItem());
            HandleKeyInput(keyboardState, Keys.Z, () => CreateExampleItem());
            
            // zwischen Level und Room wechseln
            HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene());

            // Spiel speichern
            HandleKeyInput(keyboardState, Keys.M, () => Save());
            
            // Taste O = Trudes Leben auf 0 setzen = K.O.
            // Taste P = Trudes Leben auf 500 setzen = nicht mehr K.O.
            HandleKeyInput(keyboardState, Keys.O, () => _trude.SetLifepoints(-75));
            HandleKeyInput(keyboardState, Keys.P, () => _trude.lifePoints = 500);
        }

// demo use only. swiching through all weapons with "Z" 
        protected void CreateExampleItem()
        {
            if (_inventory.CurrentWeapon.WeaponType is WeaponType.Sword)
            {
                Console.WriteLine("Sword switched to Dagger");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Dagger, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
            {
                Console.WriteLine("Dagger switched to Axe");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Axe, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
            {
                Console.WriteLine("Axe switched to Speer");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Speer, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
            {
                Console.WriteLine("Speer switched to Sword");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }            
            else
            {
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, _content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
        }
        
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

        private void ChangeScene()
        {
            /* check if player and door overlap for this we need to do:
             * 1: use realScene to access correct door and correct world.position
             * 2: transfer _doors Rectancle in same Coordinatespace as player
             * 3: for this copy of r is needed to be modified without changing the original
             */
            Rectangle r = _door.getBoundingBox();
            Rectangle re = new Rectangle(r.X - (int)_world.position.X,
                r.Y - (int)_world.position.Y, r.Width, r.Height);
            Rectangle pr = _player.getBoundingBox();
            bool isColliding = CollisonManager.CheckCollisionRectangle(re, pr);
            if (isColliding)
            {
                _soundManager.PlaySound("door");
                _game.ChangeScene();
            }
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            _player.Draw(spriteBatch, _world.position);
            _trude.Draw(spriteBatch, _world.position);
            
            DrawInventory(spriteBatch);
            DrawHud(spriteBatch);
            DrawItems(spriteBatch);
        }

        private void DrawItems(SpriteBatch spriteBatch)
        {
            // Zeichne alle Items
            if (_allItems != null)
            {
                foreach (var item in _allItems)
                {
                    spriteBatch.Draw(item.ItemTexture, item.ItemPosition - _world.position, Color.White);
                }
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
            Vector2 sliderPosition = new Vector2(20, 30); // Abstand von 20 Pixeln von links und oben

            // Hintergrundbalken (grau)
            Rectangle backgroundRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, 200, 20);
            spriteBatch.Draw(whitePixel, backgroundRect, Color.Gray);
            
            // Lebensbalken (grün)
            int lifeBarWidth = (int)(200 * ((float)_player.lifePoints / _player.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, lifeBarWidth, 20);
            spriteBatch.Draw(whitePixel, lifeBarRect, Color.Green);

            // Lebensbalken Text Player
            spriteBatch.DrawString(_content.Load<SpriteFont>("Font"), $"{_player.lifePoints}/{_player.maxLifePoints}", new Vector2(sliderPosition.X, sliderPosition.Y - 20), Color.White);
            
            // Tude: Hintergrundbalken (grau)
            Rectangle backgroundRectTrude = new Rectangle((int)_trude.position.X - (int)_world.position.X, (int)_trude.position.Y - (int)_world.position.Y, 200, 20);
            spriteBatch.Draw(whitePixel, backgroundRectTrude, Color.Gray);
            // Tude: Lebensbalken (rot)
            int lifeBarWidthTrude = (int)(200 * ((float)_trude.lifePoints / _trude.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRectTrude = new Rectangle((int)_trude.position.X - (int)_world.position.X, (int)_trude.position.Y - (int)_world.position.Y, lifeBarWidthTrude, 20);
            spriteBatch.Draw(whitePixel, lifeBarRectTrude, Color.Red);
            // Trude: Lebensbalken Text
            spriteBatch.DrawString(_content.Load<SpriteFont>("Font"), $"{_player.lifePoints}/{_player.maxLifePoints}", new Vector2(sliderPosition.X, sliderPosition.Y - 20), Color.White);


            // Zeichne HUD-Elemente (Waffen, Schlüssel)
            
            // Keys (oben rechts)
            spriteBatch.Draw(_keysTexture,
                new Vector2(_graphics.PreferredBackBufferWidth - 64, 0), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
            // Cast (unten links)
            spriteBatch.Draw(_inventory.CurrentCast.ItemTexture,
                new Vector2(0, _graphics.PreferredBackBufferHeight - 64), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
            // Cast (unten links)
            spriteBatch.Draw(_inventory.CurrentPotion.ItemTexture,
                new Vector2(_graphics.PreferredBackBufferWidth / 2 - 32, _graphics.PreferredBackBufferHeight - 64), null, Color.White, 0f, Vector2.Zero,
                new Vector2(2.0f, 2.0f), SpriteEffects.None, 0f);
            // Current Weapon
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
                // Anzahl der Schlüssel oben rechts hinmalen.
                spriteBatch.DrawString(font, _inventory.countOfCurrentKeys.ToString(), new Vector2(
                        _graphics.GraphicsDevice.Viewport.Width - textSize.X - 10, // 10px margin from the right
                        30 + textSize.Y // 10px margin from the bottom
                    )
                    , Color.White);
            }
            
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
        public void Reset()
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

        protected void terminateCurrentGame()
        {
            this.Reset();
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
