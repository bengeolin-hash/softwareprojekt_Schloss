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
        public double secondsPerLevel = 0; // Zähler für die Zeit, die in einem Level verbracht wird
        
        protected Inventory _inventory;
        protected GraphicsDeviceManager _graphics;
        protected MainMenuScene _mainMenuScene;
        protected Player _player;
        protected Trude _trude;
        protected Texture2D _playerSpriteSheet;
        protected Texture2D _keysTexture;
        private SpriteFont font;
        public SoundManager _soundManager;
        private Texture2D _bannerTexture;
        private Texture2D _lifelineTexture;
        private Texture2D _potionTexture;
        private Texture2D _castTexture;
        private Texture2D _weaponTexture;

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
        private StatisticsScene _statisticsScene;

        public ContentManager Content;

        private Song swordHit;
        private Song gunShot;
        private Song collision;

        protected World _world;
        
        // Eine Liste mit allen Items die in der Spielwelt liegen
        protected List<Weapon> _allItems;
        private int _minimumDistanceToPickUpItem = 50;
        
        CollisonManager _collisonManager;
        
        // Für Lebensanzeige
        Texture2D whitePixel;

        private Random _random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
        
        // Variablen für den Geist:
        public List<Ghost> ghostsInList;

        public InGameScene(ContentManager content, GraphicsDeviceManager graphics, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude, StatisticsScene statisticsScene)
        {
            Content = content;
            _graphics = graphics;
            _mainMenuScene = mainMenuScene;
            _savedData = Load();
            _statisticsScene = statisticsScene;

            if (_savedData != null)
            {
                _world = new World(new Vector2 (_savedData.X_position, _savedData.Y_position));
            }
            // Initialisierung von Content und Assets
            _keysTexture = Content.Load<Texture2D>("keys");
            font = Content.Load<SpriteFont>("font");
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
            swordHit = Content.Load<Song>("footstep_normal");
            gunShot = Content.Load<Song>("footstep_normal");
            collision = Content.Load<Song>("footstep_normal");

            // Spieler und Welt initialisieren
            _player = player;
            _trude = trude;
            _inventory = inventory;
            _allItems = [];       
            
            // Weißes Pixel erstellen
            whitePixel = new Texture2D(_graphics.GraphicsDevice, 1, 1);
            whitePixel.SetData(new[] { Color.White });
<<<<<<< HEAD
            _bannerTexture = Content.Load<Texture2D>("TimerBackground");
=======
            _bannerTexture = Content.Load<Texture2D>("TimerBackgroundNeuErstellt");
>>>>>>> master
            _lifelineTexture = Content.Load<Texture2D>("LifelineBackground");
            _potionTexture = Content.Load<Texture2D>("PotionBackground");
            _castTexture = Content.Load<Texture2D>("castBackground");
            _weaponTexture = Content.Load<Texture2D>("weaponBackground");
<<<<<<< HEAD
=======
            
            // Random-Objekt:
            _random = new Random();
            
            // Geisterliste initialisieren:
            ghostsInList = new List<Ghost>(1);
>>>>>>> master
        }

        public virtual void Update(GameTime gameTime, SoundManager soundManager)
        {
            _soundManager = soundManager;
            
            // Aktualisiere den Spieler
            _player.Update(gameTime);
            var keyboardState = Keyboard.GetState();
            //attack-mode
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                _player.attacking = true;
                
                // Prüfe alle Geister, ob sie angeklickt wurden...
                foreach (var ghost in ghostsInList)
                {
                    ghost.CheckMouseAndHighlight(_world);
                }
            }
            // Update Ghosts:
            foreach (var ghost in ghostsInList)
            {
                ghost.Update(gameTime, _world);
            }
            
            // Aktualisiere Trude
            _trude.Update(gameTime, _world);
            
<<<<<<< HEAD
=======
            // Prüfe, ob Trude einen Geist berührt und macht dann dementsprechend Schaden:
            // Enemy erleidet Schaden, wenn Geist ihm zu nahe kommt:
            // TODO: Hier noch mit HashMap abfragen!
            foreach (var ghost in ghostsInList)
            {
                float distToGhost = MathUtils.GetDistance(_trude.GetPosition(), ghost.GhostsPositon());
                if (distToGhost <= 80)
                {
                    _trude.lifePoints -= ghost.GetDamageValue();
                    // Statistik Schaden gemacht erhöhen:
                    _statisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
                }
            }

            
>>>>>>> master
            // minimize lifepoints - TEST
            HandleKeyInput(keyboardState, Keys.L, () => _player.lifePoints -= 30);
            
            // Gegenstände aufnehmen
            // HandleKeyInput(keyboardState, Keys.F, () => PickUpItem());
            HandleKeyInput(keyboardState, Keys.Z, () => CreateExampleItem());
            
            // zwischen Level und Room wechseln
            HandleKeyInput(keyboardState, Keys.Space, () => ChangeScene());

            // Spiel speichern
            HandleKeyInput(keyboardState, Keys.M, () => Save());
            
            // Taste U = Toggle Trude on, off
            // Taste O = Trudes Leben auf 0 setzen = K.O.
            // Taste P = Trudes Leben auf 500 setzen = nicht mehr K.O.
            HandleKeyInput(keyboardState, Keys.U, () => _trude.ToggleIfTrudeIsWherePlayerIs());
            HandleKeyInput(keyboardState, Keys.O, () => _trude.SetLifepoints(-75));
            HandleKeyInput(keyboardState, Keys.P, () => _trude.Revive());
<<<<<<< HEAD
=======
            
            // Gheist testweise erzeugen:
            HandleKeyInput(keyboardState, Keys.C, () => CreateGhost());
            HandleKeyInput(keyboardState, Keys.D6, () => MarkAllGhosts()); // Alle Geister auswählen
            HandleKeyInput(keyboardState, Keys.D7, () => CreateOneThousandGhosts()); // 1000 Geister erstellen
>>>>>>> master
        }

        public void CreateGhost()
        {
            if (_inventory.CurrentCast.CastType == CastType.Ghost)
            {
                ghostsInList.Add(new Ghost(Content, _graphics, _player, new Vector2(_world.position.X + Mouse.GetState().X, _world.position.Y + Mouse.GetState().Y)));
            }
        }

        private void MarkAllGhosts()
        {
            foreach (var ghost in ghostsInList)
            {
                ghost.Mark();
            }
        }

        public void CreateOneThousandGhosts()
        {
            int numberOfGhosts = 50; // Hier noch auf 10000 stellen, wenn das nicht mehr laggt.
            // Erstelle 1000 zufällige positionierte Geister:
            for (int i = 0; i < numberOfGhosts; i++)
            {
                ghostsInList.Add(new Ghost(Content, _graphics, _player, new Vector2(_random.Next(0, 800), _random.Next(0, 600))));
            }
        }
        
// demo use only. swiching through all weapons with "Z" 
        protected void CreateExampleItem()
        {
            if (_inventory.CurrentWeapon.WeaponType is WeaponType.Sword)
            {
                Console.WriteLine("Sword switched to Dagger");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Dagger, Content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Dagger)
            {
                Console.WriteLine("Dagger switched to Axe");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Axe, Content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Axe)
            {
                Console.WriteLine("Axe switched to Speer");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Speer, Content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }
            else if (_inventory.CurrentWeapon.WeaponType is WeaponType.Speer)
            {
                Console.WriteLine("Speer switched to Sword");
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, Content,
                    new System.Numerics.Vector2(_player.position.X, _player.position.Y), ItemType.Weapon);
            }            
            else
            {
                _inventory.CurrentWeapon = new Weapon(WeaponType.Sword, Content,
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
                 
                    if (distance <= _minimumDistanceToPickUpItem)
                    {
                        _inventory.PickUpItem(item);
                        _allItems.Remove(item);
                    }
                }
            }

        }

        protected virtual void ChangeScene() {}

        public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {   
            // Zeichne gemeinsame Inhalte
            _player.Draw(spriteBatch, _world.position);
            _trude.Draw(gameTime, spriteBatch, _world.position);
<<<<<<< HEAD
=======
            if (ghostsInList != null)
            {
                foreach (var ghost in ghostsInList)
                {
                    ghost.Draw(gameTime, spriteBatch, _world.position);
                }
            }
>>>>>>> master
            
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
            Vector2 sliderPosition = new Vector2(35, 50); // Abstand von 20 Pixeln von links und oben
            
            // Hintergrund Schlüssel
            //Vector2 bannerPosition = new Vector2(580, 10); // Position des Banners
            //spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
            
            // Hintergrund Waffe
            Vector2 weaponPosition = new Vector2(_graphics.PreferredBackBufferWidth - 140, _graphics.PreferredBackBufferHeight + 20); // Position des Banners
            spriteBatch.Draw(_weaponTexture, weaponPosition, Color.White);
            
            // Hintergrund Potion
            Vector2 potionPosition = new Vector2(_graphics.PreferredBackBufferWidth / 2f - 30, _graphics.PreferredBackBufferHeight + 20); // Position des Banners
            spriteBatch.Draw(_potionTexture, potionPosition, Color.White);
            
            // Hintergrund Cast
            Vector2 castPosition = new Vector2(20 , _graphics.PreferredBackBufferHeight + 20); // Position des Banners
            spriteBatch.Draw(_castTexture, castPosition, Color.White);
            
            // Hintergrund Leben
            Vector2 lifelinePosition = new Vector2(10, 10); // Position des Banners
            spriteBatch.Draw(_lifelineTexture, lifelinePosition, Color.White);

            // Hintergrundbalken (grau)
            Rectangle backgroundRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, 200, 20);
            spriteBatch.Draw(whitePixel, backgroundRect, Color.Gray);
            
            // Lebensbalken (grün)
            int lifeBarWidth = (int)(200 * ((float)_player.lifePoints / _player.maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRect = new Rectangle((int)sliderPosition.X, (int)sliderPosition.Y, lifeBarWidth, 20);
            spriteBatch.Draw(whitePixel, lifeBarRect, Color.Green);
            
            // LevelTimer malen (eingefügt im Zuge des Sammeln der Statistiken):
            Rectangle backgroundLevelTimer = new Rectangle((int)_graphics.PreferredBackBufferWidth - 150, 0, 150, 20);
            spriteBatch.Draw(whitePixel, backgroundLevelTimer, Color.Yellow);
            spriteBatch.DrawString(Content.Load<SpriteFont>("Font"), $" Level Zeit: {(float)Math.Round(secondsPerLevel, 5)}", new Vector2(_graphics.PreferredBackBufferWidth - 150, 0), Color.Black);

            // Lebensbalken Text Player
            spriteBatch.DrawString(Content.Load<SpriteFont>("Font"), $"{_player.lifePoints}/{_player.maxLifePoints}", new Vector2(sliderPosition.X, sliderPosition.Y - 20), Color.Black);

            // Zeichne HUD-Elemente (Waffen, Schlüssel):
            // Keys (oben rechts)
            spriteBatch.Draw(_keysTexture,
                new Vector2(650 , 10), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.0f, 1.0f), SpriteEffects.None, 0f);
            // Cast (unten links)
            spriteBatch.Draw(_inventory.CurrentCast.ItemTexture,
                new Vector2(45, _graphics.PreferredBackBufferHeight + 45), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.5f, 1.5f), SpriteEffects.None, 0f);
            // Potion (unten Mitte)
            spriteBatch.Draw(_inventory.CurrentPotion.ItemTexture,
                new Vector2(_graphics.PreferredBackBufferWidth / 2f, _graphics.PreferredBackBufferHeight + 45), null, Color.White, 0f, Vector2.Zero,
                new Vector2(1.5f, 1.5f), SpriteEffects.None, 0f);
            // Current Weapon
            if (_inventory.CurrentWeapon != null)
            {
                Vector2 textSize = font.MeasureString(_inventory._currentWeaponSlot.ToString());

                // Das hier ist ein Text der anzeigt welchen Waffenslot man gerade ausgerüstet hat
                spriteBatch.DrawString(font, _inventory._currentWeaponSlot.ToString(), new Vector2(
                        _graphics.GraphicsDevice.Viewport.Width - textSize.X - 30, // 10px margin from the right
                        _graphics.GraphicsDevice.Viewport.Height - textSize.Y - 25 // 10px margin from the bottom
                    )
                    , Color.Black);
                spriteBatch.Draw(_inventory.CurrentWeapon.ItemTexture,
                    new Vector2(_graphics.PreferredBackBufferWidth - 110, _graphics.PreferredBackBufferHeight + 45),
                    null, Color.White, 0f, Vector2.Zero, new Vector2(1.5f, 1.5f), SpriteEffects.None, 0f);
                // Anzahl der Schlüssel oben rechts hinmalen.
                spriteBatch.DrawString(font, _inventory.countOfCurrentKeys.ToString(), new Vector2(
                        _graphics.GraphicsDevice.Viewport.Width - textSize.X - 100, // 10px margin from the right
                        30 + textSize.Y // 10px margin from the bottom
                    )
                    , Color.Black);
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
