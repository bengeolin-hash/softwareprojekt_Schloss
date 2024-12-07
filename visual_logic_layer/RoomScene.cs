using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Schloss.data_layer;
using Schloss.logic_layer;

namespace Schloss.visual_logic_layer
{
    /* RoomScene is a Class for "Nebenräume" that holds their Information and deals with room-logic
     * floor, walls are drawn and enemies, chests are managed here
     * All coordinates are in World-Coordinatespace
     */

    public class RoomScene : InGameScene
    {
        public bool EnemysAreAllDead;
        private  List<List<Enemy>> _enemies; // list of lists of all enemy objects
        private Chest _chest;
        private Player _player;
        private List<Item> _allItems; // In dieser Liste sind alle Items, die im Raum liegen.

        private const int _scale = 5;
        // dimensions of floor
        private int _top = 0;
        private int _bot = 600;     // will be adjusted in draw
        private int _left = 0;
        private int _right = 1000;   // will be adjusted in draw

        ContentManager _content;
        GraphicsDeviceManager _graphics;

        private Texture2D _background;

        private Texture2D circleTexture;

        private bool attacking = false;
        

        public RoomScene(ContentManager content, GraphicsDeviceManager graphics, Game1 game, MainMenuScene mainMenuScene, Inventory inventory, Player player, Trude trude)
            : base(content, graphics, game, mainMenuScene, inventory, player, trude)
        {
            _content = content;
            _graphics = graphics;
            _player = player;
            EnemysAreAllDead = false;
            _chest = new Chest(content, new Vector2(50, 80), new Vector4(1, 3, 1, 1), inventory);   // position and loot of chest as arguments
            _allItems = [];
            _door = new Door(content, new Vector2(375, -19 * _scale));
            _background  = content.Load<Texture2D>("backgroundTile");
            _soundManager = new SoundManager(content);
            ChangeArmy(new List<int>(4) { 1, 1, 1, 1 });
            
            circleTexture = CreateCircle((int)100, Color.Red, graphics.GraphicsDevice);
        }

        public void ChangeArmy(List<int> army) {
            int type = 0;
            Rectangle r = new Rectangle(_left + (int)_world.position.X, _top + (int)_world.position.Y, _right - _left, _bot - _top);
            _enemies = new List<List<Enemy>>(army.Count); // number of enemies
            foreach (int x in army)
            {
                _enemies.Add(new List<Enemy>());
                for (int i = 0; i < x; i++) { _enemies[type].Add(new Enemy(_content, _graphics, r, type)); }  // arguments for enemy: position, texture, type
                type++;
            }
        }

        public override void  Update(GameTime gameTime, SoundManager soundManager)
        {
            MouseState mouseState = Mouse.GetState();
            var keyboardState = Keyboard.GetState();

            Rectangle bBox = _player.getBoundingBox();
            // Bewegung des Spielers basierend auf Eingabe
            if (_world.position.Y + bBox.Y > _top + 2)
                if (keyboardState.IsKeyDown(Keys.W)) _world.position.Y -= 2f;
            if (_world.position.Y + bBox.Y + bBox.Height < _bot - 2)
                if (keyboardState.IsKeyDown(Keys.S)) _world.position.Y += 2f;
            if (_world.position.X + bBox.X > _left + 2)
                if (keyboardState.IsKeyDown(Keys.A)) { _world.position.X -= 2f; _player.goLeft = true; }
            if (_world.position.X + bBox.X + bBox.Width < _right + 2)
                if (keyboardState.IsKeyDown(Keys.D)) {_world.position.X += 2f; _player.goLeft = false; }
            
            // Wenn Taste 'O' Gedrückt, können wir die Truhe öffnen
            if (keyboardState.IsKeyDown(Keys.O)) _chest.ChestOpened = true;
            
            // Wenn Taste 'F' Gedrückt, wird das Item aufgehoben
            // Item muss nah genug sein
            HandleKeyInput(keyboardState, Keys.F, () =>
            {
                // Alle Items aus der Truhe (wenn schon gedroppt) der Liste der Items im Raum hinzufügen.
                _allItems.AddRange(_chest.ReturnListOfItemsDropped());
                List<Item> _itemsToAddToList = []; // Hier sammeln wir temporär die Items, die in die Liste hinein sollen
                List<Item> _itemsToRemoveFromList = []; // Hier sammeln wir temporär die Items, die aus der Itemliste entfernt werden
                // Durch alle Items iterieren, die im Raum liegen
                foreach (var item in _allItems)
                {
                    // Jedes Items bearbeiten
                    // Abstand prüfen
                    // Wenn Abstand gering genug, dann Item aufnehmen
                    float distToWeapon = MathUtils.GetDistance(item.ItemPosition, _world.position + _player.position);
                    if (_chest != null && _chest.weapon != null)
                    {
                        // Item aufheben, wenn Distanz gering genug
                        switch (item.ItemType)
                        {
                            case ItemType.Weapon:
                                if (distToWeapon <= 80 && item is Weapon weapon)
                                {
                                    // Aktuell getragene Waffe hierher zurückgeben
                                    // und Waffe, die auf dem Boden liegt, ins Inventar geben:
                                    Weapon checkitemtype = _inventory.PickUpWeapon(weapon); // Kurz zwischenspeichern, um zu schauen, ob Type None ist
                                    Vector2 newposition = new Vector2(_player.position.X - _world.position.X,
                                        _player.position.Y - _world.position.Y);
                                    weapon.ItemPosition = newposition; // Position des Items noch fixen (wichtig fürs Malen der Items im Raum)
                                    if (checkitemtype.WeaponType != WeaponType.None) _itemsToAddToList.Add(checkitemtype); // <-- Waffe rein
                                    _itemsToRemoveFromList.Add(weapon); // --> Waffe aus Raum entfernen (temporär in _itemsToRemoveFromList laden)
                                    Console.WriteLine($"Item aufgehoben: {weapon}");
                                }
                                break;
                            case ItemType.Cast:
                                if (distToWeapon <= 80 && item is Cast cast)
                                {
                                    // Aktuell getragenen Zauber hierher zurückgeben
                                    // und Zauber, die auf dem Boden liegt, ins Inventar geben:
                                    Cast checkitemtype = _inventory.PickUpCast(cast); // Kurz zwischenspeichern, um zu schauen, ob Type None ist
                                    Vector2 newposition = new Vector2(_player.position.X - _world.position.X,
                                            _player.position.Y - _world.position.Y);
                                    cast.ItemPosition = newposition; // Position des Items noch fixen (wichtig fürs Malen der Items im Raum)
                                    if (checkitemtype.CastType != CastType.None) _itemsToAddToList.Add(checkitemtype); // <-- Zauber rein
                                    _itemsToRemoveFromList.Add(cast); // --> Zauber aus Raum entfernen (temporär in _itemsToRemoveFromList laden)
                                    Console.WriteLine($"Item aufgehoben: {cast}");
                                }
                                break;
                            case ItemType.Potion:
                                if (distToWeapon <= 80 && item is Potion potion)
                                {
                                    // Aktuell getragenen Zauber hierher zurückgeben
                                    // und Zauber, die auf dem Boden liegt, ins Inventar geben:
                                    Potion checkitemtype = _inventory.PickUpPotion(potion); // Kurz zwischenspeichern, um zu schauen, ob Type None ist
                                    Vector2 newposition = new Vector2(_player.position.X - _world.position.X,
                                        _player.position.Y - _world.position.Y);
                                    potion.ItemPosition = newposition; // Position des Items noch fixen (wichtig fürs Malen der Items im Raum)
                                    if (checkitemtype.PotionType != PotionType.None) _itemsToAddToList.Add(checkitemtype); // <-- Trank rein
                                    _itemsToRemoveFromList.Add(potion); // --> Trank aus Raum entfernenwd (temporär in _itemsToRemoveFromList laden)
                                    Console.WriteLine($"Item aufgehoben: {potion}");
                                }
                                break;
                        }
                    }
                }
                // Itemliste noch leeren/aufräumen
                foreach (var item in _itemsToRemoveFromList)
                {
                    _allItems.Remove(item);
                }
                _allItems.AddRange(_itemsToAddToList); // Temporäre Items anhängen
                // Temporäre Listen leeren
                _itemsToAddToList.Clear();
                _itemsToRemoveFromList.Clear();
            });
            
            // Linke Maustaste gedrückt halten mit attackspeed als Cooldown
            HandleMouseInputWithRepeat(mouseState, MouseButton.Left, Attacking, 0.3f, gameTime);
            if (mouseState.LeftButton == ButtonState.Released)
            {
                _player.attacking = false;
            }
            
            // Rechte Maus Taste drücken um Zauber zu werfen
            HandleMouseInput(mouseState, MouseButton.Left, HandleSpellCasting);
            
            // update Enemies
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                enemy.Update(gameTime, _world);
            }
            
            // Update Chest            
            _chest.Update(_world.position);
            base.Update(gameTime, soundManager);
        }

        public Vector2 GetPlayerPosition()
        {
            return _player.position; // Getter for player position.
        }
        public List<Enemy> GetEnemiesInRange(Vector2 playerPosition, float range)
        {
            List<Enemy> enemiesInRange = new List<Enemy>();
            
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                float distance = MathUtils.GetDistance(enemy.position, playerPosition);
                if (distance <= range)
                {
                    enemiesInRange.Add(enemy);
                }
            }
            return enemiesInRange;
        }
        
        public void AdjustWorld(LevelScene levelScene)
        {
            Vector2 v = levelScene.GetDoorPosition();
            _world.position = v + _door.position;
        }

        void Attacking()
        {
            _player.attacking = true;

            _inventory.CurrentWeapon.Attack(_player.attacking);

            foreach (var enemyList in _enemies) foreach (var enemy in new List<Enemy>(enemyList))
            {
                // Logic for attacking the enemy
                var distance = MathUtils.GetDistance(enemy.position, _world.position +_player.position);
                if (distance <= _inventory.CurrentWeapon._range)
                {
                    // play correct sound
                    _soundManager.PlaySound(_soundManager._weaponSoundEffects[_inventory.CurrentWeapon.WeaponType]);
                    if (enemy.lifePoints > 0)
                    {
                        enemy.lifePoints -= _inventory.CurrentWeapon._damage;
                    }
                    else
                    {
                        enemyList.Remove(enemy);
                        // Wenn kein Gegener mehr in der Liste, setze 'EnemysAreAllDead' auf true.
                        if (_enemies.Count <= 0)
                        {
                            EnemysAreAllDead = true; // (Vielleicht brauchen wir diese Variable gar nicht.)
                            _chest.ChestOpened = true;
                        }
                    }
                }
            }
        }
        
        
        // Spell Casting Logic
        public void HandleSpellCasting()
        {
            var currentSpell = _inventory.CurrentCast;
            if (currentSpell == null || currentSpell.CastType == CastType.None)
            {
                return; // No spell equipped or invalid spell
            }

            if (currentSpell.canCast)
            {
                currentSpell.Attack(this, true);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Zeichne den Raum-Boden
            DrawFloor(spriteBatch);
            _door.Draw(spriteBatch, _world.position);
            // draw Enemies
            foreach (var enemyList in _enemies) foreach (var enemy in enemyList) {
                enemy.Draw(spriteBatch, _world.position);
            }
            
            // Draw Chest and all Items it dropped
            _chest.Draw(spriteBatch, _world.position);
            
            // Zeichne alle Items, die im Raum liegen
            if (_allItems != null)
            {
                foreach (var item in _allItems)
                {
                    if (item is Weapon weapon)
                    {
                        spriteBatch.Draw(item.ItemTexture, weapon.ItemPosition - _world.position, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    }
                    else if (item is Cast cast)
                    {
                        spriteBatch.Draw(item.ItemTexture, cast.ItemPosition - _world.position, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    } else if (item is Potion potion)
                    {
                        spriteBatch.Draw(item.ItemTexture, potion.ItemPosition - _world.position, null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    }
                }
            }

            if (_player.attacking == true)
            {
                spriteBatch.Draw(circleTexture, new (_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2), null, new Color(255, 255, 255, 40), 0f, new Vector2(circleTexture.Width / 2f , circleTexture.Height / 2f), 1f, SpriteEffects.None, 0f);
            }
            // call draw of inGameSCene, draws player, inventory, etc.
            base.Draw(spriteBatch);
        }

        // helper function for DrawFloor
        private void DrawPiece(SpriteBatch spriteBatch, Texture2D piece, int x, int y)
        {
            spriteBatch.Draw(piece,
                        new Vector2(x, y) - _world.position,
                        null,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        _scale,
                        SpriteEffects.None,
                        0f);
        }

        // draws Floor and Walls
        private void DrawFloor(SpriteBatch spriteBatch)
        {
            int x, y = 0;
            // draw floor
            for (x = _left; x < _right; x += _background.Width * _scale)
            {
                for (y = _top; y < _bot; y += _background.Height * _scale)
                {
                    DrawPiece(spriteBatch, _background, x, y);
                }
            }
            _bot = y;
            _right = x;
            // draw walls arround (_left,_top) ---- (x,_top)
            //                         |             |
            //                    (_left,y)    ---- (x,y)

            int wallWidth = 5 * _scale;
            int x0 = _left - wallWidth;
            int y0 = _top - wallWidth + _scale;
            int y01 = y0;
            DrawPiece(spriteBatch, _upLeft, x0, y0);    // draw upper left edge
            DrawPiece(spriteBatch, _upRight, x, y0);    // draw upper right edge
            for (y0 += _upLeft.Height * _scale; y0 < y - _midPiece.Height * _scale; y0 += _midPiece.Height * _scale)
            {
                DrawPiece(spriteBatch, _midPiece, x0, y0);
                DrawPiece(spriteBatch, _midPiece, x, y0);
            }
            DrawPiece(spriteBatch, _smallMidPiece, x0, y0);
            DrawPiece(spriteBatch, _smallMidPiece, x, y0);
            DrawPiece(spriteBatch, _downLeft, x0, y -_scale + wallWidth - _downLeft.Height * _scale);
            DrawPiece(spriteBatch, _downRight, x, y - _scale + wallWidth - _downLeft.Height * _scale);
            for (x0 += _upLeft.Width * _scale; x0 < x - _down.Width *_scale; x0 += _down.Width * _scale)
            {
                DrawPiece(spriteBatch, _down, x0, y);
                DrawPiece(spriteBatch, _up, x0, y01);
            }
            DrawPiece(spriteBatch, _smallDown, x - 2 * _smallDown.Width * _scale, y);
            DrawPiece(spriteBatch, _smallDown, x - _smallDown.Width * _scale, y);
            //DrawPiece(spriteBatch, _smallUp, x - 2 * _smallUp.Width * _scale, y01);
            DrawPiece(spriteBatch, _smallUp, x -  _smallUp.Width * _scale, y01);
        }
        
        
        // Methode zum Erstellen einer Kreistextur
        private Texture2D CreateCircle(int radius, Color color, GraphicsDevice graphics)
        {
            int diameter = radius * 2;
            Texture2D texture = new Texture2D(graphics, diameter, diameter);

            Color[] data = new Color[diameter * diameter];

            float center = radius;
            float radiusSquared = radius * radius;

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    // Überprüfen, ob der Punkt innerhalb des Kreises liegt
                    float distanceSquared = (x - center) * (x - center) + (y - center) * (y - center);
                    if (distanceSquared <= radiusSquared)
                    {
                        data[y * diameter + x] = color;
                    }
                    else
                    {
                        data[y * diameter + x] = Color.Transparent;
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }
    }
}
