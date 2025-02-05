using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Trude : Collidable
{
    /*
     Öffentliche Funktionen/Methoden:
     (1) (void) 'ToggleIfTrudeIsWherePlayerIs()' schaltet Trude in dem Raum, in dem die Spielfirur sich befindet an oder aus.
     (2) (void) 'SetLifepoints(int points)' der eingegebene int-Wert wird mit Trudes Leben verrechnet: 50 = +50 Leben; -440 = -440 Leben.
     (3) (Vector2) 'GetPosition()' gibt trudes Position zurück als 'Vector2'
     (4) (void) 'Revive()' belebt Trude wieder aus dem K.O. Zustand
     (5) (bool) 'CheckTrudeKO()' gibt TRUE zurück, wenn Trude KO ist
     (6) (void) 'GetTrudeInRoom()' Trude in den Raum lassen
     (7) (void) 'KickTrudeOutOfRoom()' Trude aus dem Raum entfernen
     (8) (bool) 'CheckIfTrudeIsInSameRoom()' Gibt TRUE zurück, wenn Trude im gleichen Raum ist
     
     Öffentliche Variablen:
     maxLifePoints (int) 
     lifePoints (int)
     */
    
    // Verschiedenes:
    public EntityType Type { get; set; }
    
    // Variablen für Trudes generelles Handling:
    private bool _isWherePlayerIs = false;
    private float _trudeWalkingSpeed = 1f; // So schnell Läuft Trude.
    private double _runtimeAction; // Kann verwendet werden, um die Länger einer Aktion zu bestimmen.
    private bool _attackingAndIgnoringDistance = false; // True heißt, Trude greift erstmal an, egal wie weit sie weg ist.
    private bool _trudeIsAllowedToSwitchStates = true; // Diese Variable steuert, ob Trude in einer Stellung verharren muss oder wechseln darf.
    public int theRoomTrudeWentKOIn = -1; // In welchem Raum sich Trude beim K.O.-Gehen befunden hat. -1 = Hauptraum, 0 - n = Raum-ID.
    // (Trudes Position innerhalb der Räume ist dann in Globals.DictionaryOfRooms gespeichert.)
    
    // Pathfinding:
    private Texture2D _pathfindingTexture;
    private Projectile _pathfindingPrjectile;
    private double _pathfindingCooldown = 2f;
    private double _pathfindingCounter = 0.0;
    private bool _ausweichZiel = false;
    private List<Vector2> _path;
    public Herold heroldForPath;

    // End Fight:
    private int _endFightDifficulty = 1; // 1 = easy, 2 = normal, 3 = very hard.
    private double _fireWallCooldown = 10.0;
    private double _fireWallCounter = 0.0;
    private int _countOfProjectiles = 30; // Wie lang soll die Feuerwand sein.
    private Texture2D _fireWallTexture;
    
    // Leben von Trude (öffentlich zugreifbar):
    public int maxLifePoints = 200 + (50 * Globals.Level);
    public int lifePoints;
    
    // K.O. Sound nur einmal abspielen:
    private bool _koActionDoneOnce = false;
    
    // Für Lebensanzeige:
    private Texture2D _whitePixel;
    public SpriteFont _font;
    
    // Variablen für Tudes SpriteSheets:
    private Vector2 _originChange;
    private Texture2D _spriteSheetStanding;
    private Texture2D _spriteSheetWalking;
    private Texture2D _spriteSheetKO;
    private Texture2D _spriteSheetAttacking;
    private Texture2D _spriteSheetShooting;
    private Texture2D _spriteSheetShootingProjectile;
    private int _frameWidth;
    private int _frameHeight;
    private int _currentFrame; // Aktueller Frame
    private double _timeCounter; // Zeit bis zum Wechsel des Frames
    private double _frameRate = 0.5; // Sekunden pro Frame
    private int _totalFrames; // Gesamtzahl der Frames im Sprite Sheet
    private bool _goLeft = false; // Flip sprite if true
    private const int _scaleTrude = 5; // Skalierung speziell für Trude - da diese größer angezeigt werden soll.
    
    // Variablen für Trudes ATTACK (Angriff 1, der auflädt und dann Schaden macht):
    private float _attackRadiusCurrent = 1;
    private float _attackRadiusMax = 50;
    private float _attackRotation = 0f;
    private double _attackLoadTime = 1.5;
    private int _attackDamage = 10;
    private Texture2D _attackCircleTextureLoading;
    private Texture2D _attackCircleTexturePreview;
    private float _distanceToWalkingtarget;
    
    // Variablen für Trudes Nahkampfangriff 'WEAPONHIT':
    private double _weaponRaiseTimeMax = 1.25;
    private double _weaponRaiseTimeCurrent = 0;
    private int _weaponRaiseDistanceMax = 50;
    private int _weaponRaiseDistanceCurrent = 0;
    private double _weaponRotationCurrent = 180f;
    private double _weaponScaleMax = 3f;
    private double _weaponScaleCurrent = 1f;
    private int _weaponDamage = 10;
    private int _weaponRange = 70;
    private Texture2D _weaponTexture;
    private bool _trudeIsNowHitting = false; // Führt Trude gerade einen Schlag aus?
    
    // Variablen für Trudes SHOOTING (Trude schießt ein paar Projektile Richtung der Spielfigur):
    private int _maxProjectiles = 5;
    private List<Projectile> _projectilesList;
    private double _timeBetweenShots = 1.0;
    private int _projectileDamage = 20;
    private bool _shootingInProgress = false;
    private bool _shootingJustDone = false;
    private double _timeBetweenShooting = 20.0;
    private double _shootingCooldown = 0.0;
    private int _lastCorner = 1;
    private int _howOftenToShootMax = 4;
    private int _howOftenToShootCurrent = 1;
    private bool _shootingMode = false;
    
    // Variablen für Trudes HEALING:
    private int _healingAmount = 75;
    private double _healingLoadTime = 1.5;
    private bool _healingInProgress = false;
    private float _currentHealingBalkenWidth = 0;
    private bool _healingJustUsed = false;
    private double _timeBetweenHealing = 4.0;
    private double _healingCooldown = 0.0;
    
    // Variablen für CHASINGENEMY:
    private bool _choosingNewWalkingTargetIsLocked = false;
    private bool _targetIsPlayer = true;
    private Enemy _enemyAsTarget;
    
    // Trude K.O.
    public float TrudeKoTime = 6f;
    public bool koNotNecessaryAnymore = true; // Wenn diese Variable 'TRUE' ist, müssen wir Trude nicht mehr töten, wenn wir durch eine Tür wollen.
    
    // Die States in denen sich Trude befinden kann:
    private enum TrudeState
    {
        STANDING,
        WALKING,
        CHASINGPLAYER,
        CHASINGENEMY,
        KO,
        ATTACKING,
        WEAPONHIT,
        SHOOTINGFROMDISTANCE,
        HEALING,
        ISNOTWHEREPLAYERIS
    };
    private TrudeState _trudeState;
    
    private Vector2 _position;
    private Vector2 _walkingtowards; // Zu diesem Punkt ist Trude gerade unterwegs.
    private Vector2 _direction; // In diese Richtung ist Trude aktuell unterwegs.

    private Random _random; // Out of here, we can call a random Number with random.Next(startrange, endrange).
    private int _randomAction = 50;
    private bool _randomActionJustSet = false;
    private double _randomActionCooldown = 4.0f;
    private double _randomActionCurrent = 0.0f;
    private int _chanceThreshholdShooting = 70; // Unter diesem Wert (random 1-101) wird Shooting ausgeführt.
    private int _chanceThreshholdHealing = 70; // Unter diesem Wert (random 1-101) wird Heilung ausgeführt.
    private float _lifeThreshholdPercentage = 0.4f; // Ab wie viel Leben werden Heilung und Shooting ausgelöst?
    
    protected const int RectangleSize = 50;
    
    // Für das Auslesen der einzelnen Bilder aus dem Sprite
    protected int frameColumns;
    protected int frameRows;
    
    public Trude(int frameColumns, int frameRows)
    {
        this.frameColumns = frameColumns;
        this.frameRows = frameRows;
        
        _trudeState = TrudeState.STANDING;
        
        Type = EntityType.Trude;
        // Trudes Bilder:
        _spriteSheetStanding = Globals.Content.Load<Texture2D>("trudeSprites_attacking_V2");
        _spriteSheetWalking = Globals.Content.Load<Texture2D>("trudeSprites_attacking_V2");
        _spriteSheetKO = Globals.Content.Load<Texture2D>("trudeSprites_KO_V2");
        _spriteSheetAttacking = Globals.Content.Load<Texture2D>("trudeSprites_attacking_V2");
        _spriteSheetShooting = Globals.Content.Load<Texture2D>("trudeSprites_attacking_V2");
        _spriteSheetShootingProjectile = Globals.Content.Load<Texture2D>("trudeSprites_shooting_projectile_V2");
        _weaponTexture = Globals.Content.Load<Texture2D>("weaponAxe");
        _fireWallTexture = Globals.Content.Load<Texture2D>("castGhost");
        _pathfindingTexture = Globals.Content.Load<Texture2D>("castIce");
        _originChange = new Vector2(11, 11);
        
        // Attacking Bildmaterial:
        _attackCircleTextureLoading = Globals.Content.Load<Texture2D>("trudeSprites_shooting_projectile");
        // Weißes Pixel erstellen für Lebensbalken und Balken hinter Trudes K.O.-Timer:
        _whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });
        // Schrift für Text laden:
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");

        // Laufen und angreifen:
        _position = new Vector2(Globals.Graphics.PreferredBackBufferWidth / (float)2 - RectangleSize / (float)2,
            Globals.Graphics.PreferredBackBufferHeight / (float)2 - RectangleSize / (float)2);
        _walkingtowards = new Vector2(Globals.Graphics.PreferredBackBufferWidth / (float)2, Globals.Graphics.PreferredBackBufferHeight / (float)2);
        _runtimeAction = 0;

        // Random Generator:
        _random = new Random();
        
        // Projectile List initialisieren:
        _projectilesList = new List<Projectile>(_maxProjectiles);
        
        Initialize();
        CalculateMaxLifePointsTrude();
    }

    protected void Initialize()
    {
        _frameWidth = _spriteSheetStanding.Width / frameColumns;
        _frameHeight = _spriteSheetStanding.Height / frameRows;
        _totalFrames = frameColumns * frameRows;
        _trudeState = TrudeState.WALKING;
        lifePoints = maxLifePoints;
    }

    
    /// <summary>
    /// Die Schwierigkeit des Endkampfes einstellen.
    /// </summary>
    /// <param name="difficulty">1 = easy, 2 = normal, 3 = very hard</param>
    /// <returns>Void.</returns>
    public void SetEndFightDifficulty(int difficulty)
    {
        _endFightDifficulty = Math.Clamp(difficulty, 1, 3);
    }

    /// <summary>
    /// Gibt die Schwierigkeit des Endkampfes zurück.
    /// </summary>
    /// <returns>Difficulty of End Fight as int.</returns>
    public int GetEndFightDifficulty()
    {
        return _endFightDifficulty;
    }
    
    public void CalculateMaxLifePointsTrude()
    {
        // Das Leben von Trude richtet sich nach dem Spiel-Level:
        if (Globals.Level >= 5)
        {
            if(_endFightDifficulty <= 1) maxLifePoints = 500;
            if(_endFightDifficulty == 2) maxLifePoints = 1000;
            if(_endFightDifficulty >= 3) maxLifePoints = 3000;
        }
        else
        {
            maxLifePoints = 100 + (50 * Globals.Level);
        }
    }

    /// <summary>
    /// Setzt ein paar von Trudes Werten entsprechend der Schwierigkeit des Endkampfes.
    /// </summary>
    /// <returns>Void.</returns>
    public void ScaleTrudeWithDifficulty()
    {
        if (_endFightDifficulty <= 1)
        {
            _weaponDamage = 20;
            _projectileDamage = 20;
            _healingAmount = 75;
            _fireWallCooldown = 20.0;
            _maxProjectiles = 5;
            _chanceThreshholdShooting = 80;
            _chanceThreshholdHealing = 80;
            _lifeThreshholdPercentage = 0.4f;
        }
        else if (_endFightDifficulty == 2)
        {
            _weaponDamage = 30;
            _projectileDamage = 30;
            _healingAmount = 300;
            _fireWallCooldown = 10.0;
            _maxProjectiles = 10;
            _chanceThreshholdShooting = 50;
            _chanceThreshholdHealing = 50;
            _lifeThreshholdPercentage = 0.5f;
        }
        else if (_endFightDifficulty >= 3)
        {
            _weaponDamage = (int)(Globals.Player.MaxLifePoints * 0.5f);
            _projectileDamage = (int)(Globals.Player.MaxLifePoints * 0.5f);
            _healingAmount = (int)(maxLifePoints * 0.4);
            _fireWallCooldown = 6.0;
            _maxProjectiles = 20;
            _chanceThreshholdShooting = 20;
            _chanceThreshholdHealing = 20;
            _lifeThreshholdPercentage = 0.6f;
        }
        
        // Maximale Lebenspunkte berechnen:
        CalculateMaxLifePointsTrude();
    }
    
    public void SetLifepoints(int points)
    {
        // Falls ein Überlauf stattfinden sollte, wird stattdessen nur das Maximum erreicht.
        if ((lifePoints + points) >= maxLifePoints)
        {
            lifePoints = maxLifePoints;
        } else if ((lifePoints + points) <= 0)
        {
            lifePoints = 0;
        } else
        {
            lifePoints += points;
        }
    }
    
    public void Update()
    {
        // Maximales Leben an Spiel-Level anpassen.
        CalculateMaxLifePointsTrude();
        
        // Projektile fahren durch die Karte und man muss ihnen ausweichen:
        _fireWallCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
        if (Globals.Level >= 5 && _fireWallCounter >= _fireWallCooldown)
        {
            var scaling = 2;
            _countOfProjectiles = 4 + (int)(Globals.LevelScene.GetRoomSize().Y / _fireWallTexture.Height / scaling);
            var rand = _random.Next(1, _countOfProjectiles);
            // Projektile erzeugen:
            for (int i = 0; i < _countOfProjectiles; i++)
            {
                if(i == rand || i == rand + 1 || i == rand + 2) continue; // Lücke lassen, zum Durchlaufen.
                Vector2 spawnPoint = new Vector2(-400, 0);
                _projectilesList.Add(new Projectile(Globals.World, _fireWallTexture,
                    new Vector2(spawnPoint.X, spawnPoint.Y + (i * _fireWallTexture.Height * scaling)), new Vector2(4000, spawnPoint.Y +
                        (i * _fireWallTexture.Height * scaling)), scaling, 2.5f));
                if (i >= _countOfProjectiles)
                {
                    _projectilesList.Add(new Projectile(Globals.World, _fireWallTexture,
                        new Vector2(spawnPoint.X, spawnPoint.Y + (i * _fireWallTexture.Height * scaling)), new Vector2(4000, spawnPoint.Y +
                            (i * _fireWallTexture.Height * scaling)), scaling, 2.5f));
                    Globals.SoundManager.EnvironmentSoundEffects["magic"].Play();
                }
            }
            _fireWallCounter = 0.0;
            foreach (var projectile in _projectilesList)
            {
                projectile.SetMaxDistance(Globals.LevelScene.GetRoomSize().X + 400);
            }
        }
        
        // Random Number, die beim Starten der folgenden Aktionen teilweise angefragt wird:
        if(!_randomActionJustSet)
        {
            _randomAction = _random.Next(1, 101);
            Console.WriteLine($"_randomAction = {_randomAction}");
            _randomActionJustSet = true;
        }
        
        if (_isWherePlayerIs)
        {
            // Wenn Leben aufgebraucht, dann in den K.O Stand setzen:
            if (lifePoints <= 0)
            {
                _trudeState = TrudeState.KO;
                if (!_koActionDoneOnce)
                {
                    Globals.SoundManager.WeaponSoundEffects[WeaponType.Speer].Play();
                    
                    // Speichert die Position, an der sich Trude beim K.O.-Gehen als letztes in dem Raum befunden hat:
                    Globals.ChangeValueOfRoomId(Globals.DofLastUsedDoor, 3, (int)_position.X);
                    Globals.ChangeValueOfRoomId(Globals.DofLastUsedDoor, 4, (int)_position.Y);
                    Console.WriteLine($"In Raum-ID {Globals.DofLastUsedDoor} ist Trudes Position ( {_position.X}, {_position.Y}).");
                }
                _koActionDoneOnce = true;
                koNotNecessaryAnymore = true;
                
                // Schlüssel, die Trude gerade besitzt auf Spielfigur übertragen:
                if (Globals.Inventory.CountOfTrudesKeys >= 0)
                {
                    Globals.Inventory.CountOfCurrentKeys += Globals.Inventory.CountOfTrudesKeys;
                    Globals.Inventory.CountOfTrudesKeys = 0;
                }
            }
            else if (_shootingMode)
            {
                _trudeState = TrudeState.SHOOTINGFROMDISTANCE;
                
                // Prüfen, aus wie vielen Ecken/wie oft geschossen wurde und dann State beenden:
                if (_howOftenToShootCurrent >= _howOftenToShootMax)
                {
                    _howOftenToShootCurrent = 0;
                    _trudeIsAllowedToSwitchStates = true;
                    _shootingMode = false;
                }
            }
            else if (lifePoints <= maxLifePoints * _lifeThreshholdPercentage && !_healingJustUsed)
            {
                // Eine Chance hier in den ShootingMode zu wechseln:
                if (!_shootingJustDone && _randomAction > _chanceThreshholdShooting && Globals.Level >= 5)
                {
                    _shootingMode = true;
                }
                if (_randomAction > _chanceThreshholdHealing) _trudeState = TrudeState.HEALING;
                // Reset Values:
                ResetValuesAttacking();
            }
            else
            {
                if (!_trudeIsNowHitting)
                {
                    _trudeState = TrudeState.CHASINGENEMY;
                }
                else
                {
                    _trudeState = TrudeState.WEAPONHIT;
                }
                
            }

            // Timer zwischen der Neusetzung von '_randomAction':
            if (_randomActionJustSet)
            {
                _randomActionCurrent += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                if (_randomActionCurrent >= _randomActionCooldown)
                {
                    _randomActionJustSet = false;
                    _randomActionCurrent = 0.0;
                    // Console.WriteLine($"RANDOM RESET! {DateTime.Now}");
                }
            }
            
            // Wenn Trude eben schon geheilt hat, hat sie einen Cooldown auf die Fähigkeit:
            // Der Cooldown wird hier abgewartet.
            if (_healingJustUsed)
            {
                _healingCooldown += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                if (_healingCooldown >= _timeBetweenHealing)
                {
                    _healingJustUsed = false;
                    _healingCooldown = 0.0;
                    // Console.WriteLine($"HEALING RESET! {DateTime.Now}");
                }
            }
            
            // Wenn Trude im Shooting Modus war, kann sie eine Weile nicht wieder da hinein:
            // Der Cooldown wird hier abgewartet.
            if (_shootingJustDone)
            {
                _shootingCooldown += Globals.GameTime.ElapsedGameTime.TotalSeconds;
                if (_shootingCooldown >= _timeBetweenShooting)
                {
                    _shootingJustDone = false;
                    _shootingCooldown = 0.0;
                    // Console.WriteLine($"SHOOTING RESET! {DateTime.Now}");
                }
            }
            
            switch (_trudeState)
            {
                case TrudeState.STANDING:
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                         // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    break;
                case TrudeState.CHASINGPLAYER:
                    _trudeWalkingSpeed = 2.6f;
                    _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    // Ziel korrigieren, wenn eine gewisse Zeit vergangen ist:
                    if (_runtimeAction >= 0.25)
                    {
                        _walkingtowards = new Vector2(Globals.Player.Position.X, Globals.Player.Position.Y);
                        _runtimeAction = 0.0;
                    }
                    _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                        Globals.Player.Position.X, Globals.Player.Position.Y);
                    _distanceToWalkingtarget = _direction.Length();
                    if (_distanceToWalkingtarget > 0) _direction.Normalize();

                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    _position -= _direction * _trudeWalkingSpeed; // Trude laufen lassen
                    Globals.SoundManager.EnvironmentSoundEffects["footstep"].Play();
                    _trudeWalkingSpeed = 1f;
                    break;
                case TrudeState.CHASINGENEMY:
                    List<Enemy> listE = Globals.RoomScene.GetEnemiesInRange(_position, 600);
                    // if (!_choosingNewWalkingTargetIsLocked) Console.WriteLine($"List Enemies: {listE.Count}");
                    _trudeWalkingSpeed = 2.6f;
                    _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;
                    if (!_choosingNewWalkingTargetIsLocked || _choosingNewWalkingTargetIsLocked)
                    {
                        // Ziel korrigieren, wenn eine gewisse Zeit vergangen ist:
                        if (_runtimeAction >= 0.25)
                        {
                            if (listE.Count >= 1)
                            {
                                _walkingtowards = new Vector2(listE[0].Position.X, listE[0].Position.Y);
                                _enemyAsTarget = listE[0];
                                _targetIsPlayer = false;
                                _choosingNewWalkingTargetIsLocked = true;
                            }
                            else
                            {
                                _walkingtowards = new Vector2(Globals.Player.Position.X, Globals.Player.Position.Y);
                                _targetIsPlayer = true;
                                _choosingNewWalkingTargetIsLocked = true;
                            }
                            _runtimeAction = 0.0;
                        }
                    }
                    // Die '_direction' müssen wir anders ausrechnen, wenn es sich um einen Enemy handelt, als wenn es die Spielfigur ist.
                    // Deswegen unterscheiden wir hier.
                    if (_targetIsPlayer)
                    {
                        _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                            _walkingtowards.X, _walkingtowards.Y);
                    }
                    else
                    {
                        _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                            _walkingtowards.X - Globals.World.Position.X, _walkingtowards.Y - Globals.World.Position.Y);
                    }
                    _distanceToWalkingtarget = _direction.Length();
                    if (_distanceToWalkingtarget > 0) _direction.Normalize();
                    // Enemy ist nah genug angelaufen und jetzt erreichbar:
                    if (_distanceToWalkingtarget < _weaponRange / 2f)
                    {
                        // Console.WriteLine($"Enemy Reached! Distance: {_distanceToWalkingtarget}");
                        _trudeState = TrudeState.WEAPONHIT;
                        _trudeIsNowHitting = true;
                    }

                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    // Trude Pathfinding, wenn in Raum und wenn gerade kein Ausweichziel:
                    if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM && _ausweichZiel)
                    {
                        _pathfindingCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;
                        if (_pathfindingCounter >= _pathfindingCooldown)
                        {
                            // Pathfinding...
                            _pathfindingPrjectile = new Projectile(Globals.World, _pathfindingTexture,
                                new Vector2(_position.X, _position.Y), Globals.Player.Position + Globals.World.Position, 2, 20f);
                            _pathfindingCounter = 0.0;
                        }
                    }
                    else if (Globals.CurrentlyActiveScene.activeScene == Scenes.ROOM && _ausweichZiel)
                    {

                        _pathfindingCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;
                        if (_pathfindingCounter >= _pathfindingCooldown)
                        {
                            if (heroldForPath == null)
                            {
                                heroldForPath = new Herold(new Rectangle(0, 0, (int)Globals.LevelScene.GetRoomSize().X,
                                    (int)Globals.LevelScene.GetRoomSize().Y));
                                heroldForPath.SetPosition(_position);
                            }
                            // Console.WriteLine("PATHFINDING BERECHNEN!");
                            StarPointer starPointer = new StarPointer();
                            starPointer.ap = new AStar(new Rectangle(0, 0, (int)Globals.LevelScene.GetRoomSize().X, (int)Globals.LevelScene.GetRoomSize().Y), GetWorldBBox(), Globals.TileManager, 1, this, Globals.Player);
                            List<Vector2> _path = new List<Vector2>();
                            _path = starPointer.ap.MakePath(_walkingtowards, _position);
                            Console.WriteLine($"_path.Count {_path.Count}");
                            _pathfindingCounter = 0.0;
                        }
                            if (_path == null) return;
                            if (_path.Count == 0) return;
                            /*
                            Vector2 toMove = _path[0] - _position;
                            Vector2 step = Vector2.Normalize(toMove) * _trudeWalkingSpeed;
                            if (toMove.Length() < 0.5 || toMove.Length() < step.Length())
                            {
                                step = toMove;
                                _path.RemoveAt(0);
                            }
                            */
                            foreach (var vect in _path)
                            {
                                _position = vect; // Trude laufen lassen.
                            }
                            // MoveIfPossible();
                    }
                    else
                    {
                        if (!PillarContact())
                        {
                            _position -= _direction * _trudeWalkingSpeed; // Trude laufen lassen ohne Pathfinding.
                        }
                        else
                        {
                            _position += new Vector2(_trudeWalkingSpeed / 2, _trudeWalkingSpeed / 2);
                        }
                    }
                    Globals.SoundManager.EnvironmentSoundEffects["footstep"].Play();
                    _trudeWalkingSpeed = 1f;
                    break;
                case TrudeState.WALKING:
                    _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    // Neues Ziel wählen, wenn eine gewisse Zeit vergangen ist:
                    if (_runtimeAction >= 5.0)
                    {
                        // Random Spot auswählen, zu dem Trude als nächstes läuft:
                        Vector2 vec = Globals.RoomScene.GetRandomPosition();
                        _walkingtowards = new Vector2(vec.X - Globals.World.Position.X, vec.Y - Globals.World.Position.Y);
                        _runtimeAction = 0.0;
                    }
                    _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                        _walkingtowards.X - Globals.World.Position.X, _walkingtowards.Y - Globals.World.Position.Y);
                    float distance = _direction.Length();
                    if (distance > 0) _direction.Normalize();
                    _position -= _direction * _trudeWalkingSpeed; // Trude laufen lassen
                    Globals.SoundManager.EnvironmentSoundEffects["footstep"].Play();

                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    break;
                case TrudeState.KO:
                    // Nach gewissen Sekunden wird Trude wiederbelebt:
                    Globals.TrudeKoTime -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    // Trude wiederbeleben, wenn der K.O. Timer abgelaufen ist:
                    if (Globals.TrudeKoTime <= 0)
                    {
                        lifePoints = maxLifePoints;
                        Globals.TrudeKoTime = TrudeKoTime;
                        _attackingAndIgnoringDistance = false;
                        _koActionDoneOnce = false;
                    }
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    break;
                case TrudeState.ATTACKING:
                    // Trude greift an:
                    _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_runtimeAction < _attackLoadTime)
                    {
                        // Schlag aufladen:
                        _attackRadiusCurrent += 1.25f;
                        _attackRotation += 0.15f;
                    } else
                    {
                        // Schlag ausführen
                        Vector2 dire = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                            Globals.Player.Position.X, Globals.Player.Position.Y);
                        _distanceToWalkingtarget = dire.Length();
                        // Schaden an Player anrichten, wenn Player zu nah
                        if (_distanceToWalkingtarget < _attackRadiusMax) Globals.Player.LifePoints -= _attackDamage;
                        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                        Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                        // Statistics Schaden erlitten erhöhen:
                        Globals.StatisticsScene.RaiseStatistic(_attackDamage, StatisticsScene.StatisticType.DmgTaken);
                        _attackRadiusCurrent = 1;
                        _runtimeAction = 0.0;
                        _trudeState = TrudeState.STANDING;
                    }
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    break;
                case TrudeState.WEAPONHIT:
                    // Trude greift an:
                    _weaponRaiseTimeCurrent += Globals.GameTime.ElapsedGameTime.TotalSeconds;
                    if (_weaponRaiseTimeCurrent < _weaponRaiseTimeMax * 0.75)
                    {
                        // Schlag aufladen Phase 1 - Waffe heben:
                        if (_weaponRaiseDistanceCurrent < _weaponRaiseDistanceMax) _weaponRaiseDistanceCurrent += 1;
                        _weaponRotationCurrent -= 0.025f;
                        if (_weaponScaleCurrent < _weaponScaleMax) _weaponScaleCurrent += 0.075f;
                    } else if (_weaponRaiseTimeCurrent >= _weaponRaiseTimeMax * 0.75 && _weaponRaiseTimeCurrent < _weaponRaiseTimeMax * 0.90)
                    {
                        // Schlag aufladen Phase 2 - Waffe runter schlagen:
                        if (_weaponRaiseDistanceCurrent > 0) _weaponRaiseDistanceCurrent -= 10;
                        _weaponRotationCurrent += 0.20f;
                    } else if (_weaponRaiseTimeCurrent >= _weaponRaiseTimeMax * 0.90 && _weaponRaiseTimeCurrent <= _weaponRaiseTimeMax)
                    {
                        // Schlag aufladen Phase 3 - Waffe kurz halten...
                        _weaponRotationCurrent += 0.05f;
                    }
                    else
                    {
                        // Schlag ausführen/Schaden berechnen:
                        Vector2 dire = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                            Globals.Player.Position.X, Globals.Player.Position.Y);
                        _distanceToWalkingtarget = dire.Length();
                        // Schaden an Player anrichten, wenn Player zu nah:
                        if (_distanceToWalkingtarget < _weaponRange)
                        {
                            Globals.Player.LifePoints -= _weaponDamage;
                            Globals.SoundManager.WeaponSoundEffects[WeaponType.Speer].Play();
                            // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                            Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                            // Statistics Schaden erlitten erhöhen:
                            Globals.StatisticsScene.RaiseStatistic(_attackDamage, StatisticsScene.StatisticType.DmgTaken);
                        }
                        
                        // Enemies in Reichweite der Waffe abrufen:
                        List<Enemy> listEnemiesInRange = Globals.RoomScene.GetEnemiesInRange(_position, _weaponRange);
                        
                        // Schlag ausführen/Schaden berechnen:
                        foreach (var Enemy in listEnemiesInRange)
                        {
                            if (Enemy.LifePoints - _weaponDamage <= 0)
                            {
                                Enemy.LifePoints -= _weaponDamage;
                                Globals.SoundManager.WeaponSoundEffects[WeaponType.Speer].Play();
                                Enemy.IsDead = true;
                                Globals.InGameScene.SetKillCounterPlayerTrude(1, 1);
                                List<int> kills = Globals.InGameScene.ReturnKillCounterPlayerTrude();
                                Console.WriteLine($"Aktueller Killcounter -> Player {kills[0]} | {kills[1]} Trude");
                            }
                            else
                            {
                                Enemy.LifePoints -= _weaponDamage;
                                Globals.SoundManager.WeaponSoundEffects[WeaponType.Speer].Play();
                            }
                        }
                        // Auf jeden Fall Schaden am ursprünglichen Ziel:
                        // (Dieser Schaden sollte eventuell weg.)
                        if(_enemyAsTarget != null && _enemyAsTarget.LifePoints > 0)
                        {
                            _enemyAsTarget.LifePoints -= _weaponDamage;
                            if (_enemyAsTarget.LifePoints <= 0)
                            {
                                Globals.InGameScene.SetKillCounterPlayerTrude(1, 1);
                                List<int> kills = Globals.InGameScene.ReturnKillCounterPlayerTrude();
                                Console.WriteLine($"Aktueller Killcounter -> Player {kills[0]} | {kills[1]} Trude");
                            }
                        }
                        
                        // State einstellen:
                        _trudeState = TrudeState.CHASINGENEMY;
                        _targetIsPlayer = true;
                        _trudeIsNowHitting = false;
                        
                        // Reset Values:
                        _weaponRaiseTimeCurrent = 0.0;
                        _weaponRaiseDistanceCurrent = 0;
                        _weaponRotationCurrent = 180f;
                        _weaponScaleCurrent = 1f;

                    }
                    
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    break;
                case TrudeState.SHOOTINGFROMDISTANCE:
                    // Trude bleibt erstmal in diesem State, bis es intern hier wieder freigegeben wird:
                    _trudeIsAllowedToSwitchStates = false;
                    
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }
                    
                    if (!_shootingInProgress)
                    {
                        // Trude läuft (zufällig) in eine der 4 Ecken, von der aus sie dann schießt:
                        Vector2 roomSize = Globals.RoomScene.GetRoomSize();
                        int cornerToHealIn = _random.Next(1, 5);
                        if (cornerToHealIn == _lastCorner)
                        {
                            if (cornerToHealIn + 1 > 4)
                            {
                                cornerToHealIn = 1;
                            }
                            else
                            {
                                cornerToHealIn += 1;
                            }
                        }
                        _lastCorner = cornerToHealIn; // Letzte Ecke sichern:
                        
                        if(cornerToHealIn == 1)
                        {
                            _walkingtowards = new Vector2(0, 0);
                        } else if (cornerToHealIn == 2)
                        {
                            _walkingtowards = new Vector2(roomSize.X, 0);
                        } else if (cornerToHealIn == 3)
                        {
                            _walkingtowards = new Vector2(0, roomSize.Y);
                        } else
                        {
                            _walkingtowards = new Vector2(roomSize.X, roomSize.Y);
                        }

                        _shootingInProgress = true; // Das Schießen findet bereits statt - das Suchen der Ecke wird derweil nicht mehr gestartet.
                    }
                    _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                        _walkingtowards.X - Globals.World.Position.X, _walkingtowards.Y - Globals.World.Position.Y);
                    float distanceToShootingPosition = _direction.Length();
                    if (distanceToShootingPosition > 0) _direction.Normalize();
                    
                    // Trude läuft zum Shooting Spot, wenn sie noch weit weg ist ODER sie startet das Schießen:
                    if (distanceToShootingPosition > 30)
                    {
                        _trudeWalkingSpeed = 10f;
                        _position -= _direction * _trudeWalkingSpeed; // Trude laufen lassen.
                        Globals.SoundManager.EnvironmentSoundEffects["footstep"].Play();
                        _trudeWalkingSpeed = 1f;
                    }
                    else
                    {
                        _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                        if (_runtimeAction >= _timeBetweenShots)
                        {
                            // Trude schießt Projektile in Richtung der Spielfigur:
                            // Projektile erzeugen:
                            for (int i = 0; i < _maxProjectiles; i++)
                            {
                                Vector2 randPos = new Vector2(_random.Next(-400, 400), _random.Next(-65, 65));
                                _projectilesList.Add(new Projectile(Globals.World, _spriteSheetShootingProjectile,
                                    new Vector2(_position.X, _position.Y - 400) + randPos, Globals.Player.Position + Globals.World.Position + randPos, 3, 4f));
                                Globals.SoundManager.EnvironmentSoundEffects["magic"].Play();
                                if (lifePoints + _projectileDamage <= maxLifePoints) lifePoints += _projectileDamage; // Trude heilt sich auch um eine gewisse Menge.
                            }
                            
                            _howOftenToShootCurrent += 1;
                            _shootingInProgress = false;
                            _shootingJustDone = true;
                            _runtimeAction = 0.0;
                        }
                    }
                    break;
                case TrudeState.HEALING:
                    // Zeit für das nächste Frame-Update berechnen:
                    _timeCounter += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                    if (_timeCounter > _frameRate)
                    {
                        _currentFrame++; // Nächster Frame.
                        _timeCounter -= _frameRate;   // Zeit zurücksetzen

                        // Zurück zum Anfang wenn Frames durch sind:
                        if (_currentFrame >= _totalFrames)
                        {
                            _currentFrame = 0;
                        }
                    }

                    if (!_healingInProgress)
                    {
                        // Trude läuft (zufällig) in eine der 4 Ecken, in der sie sich dann heilen wird:
                        // int cornerToHealIn = _random.Next(1, 5);
                        int cornerToHealIn = 1;
                        if(cornerToHealIn == 1)
                        {
                            _walkingtowards = Globals.LevelScene.GetRandomPosition();
                            // _walkingtowards = new Vector2(0, 0);
                        } else if (cornerToHealIn == 2)
                        {
                            _walkingtowards = new Vector2(800, 0);
                        } else if (cornerToHealIn == 3)
                        {
                            _walkingtowards = new Vector2(0, 600);
                        } else
                        {
                            _walkingtowards = new Vector2(800, 600);
                        }

                        _healingInProgress = true; // Das Heilen findet bereits statt - das Suchen der Ecke wird derweil nicht mehr gestartet.
                    }
                    _direction = new Vector2(_position.X - Globals.World.Position.X, _position.Y - Globals.World.Position.Y) - new Vector2(
                        _walkingtowards.X - Globals.World.Position.X, _walkingtowards.Y - Globals.World.Position.Y);
                    float distanceToHealspot = _direction.Length();
                    if (distanceToHealspot > 0) _direction.Normalize();
                    
                    // Trude läuft zum Healing Spot, wenn sie noch weit weg ist ODER sie startet das Heilen:
                    if (distanceToHealspot > 30)
                    {
                        _trudeWalkingSpeed = 5f;
                        _position -= _direction * _trudeWalkingSpeed; // Trude laufen lassen
                        Globals.SoundManager.EnvironmentSoundEffects["footstep"].Play();
                        _trudeWalkingSpeed = 1f;
                    }
                    else
                    {
                        _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                        if (_runtimeAction < _healingLoadTime)
                        {
                            // Heilung aufladen:
                            _currentHealingBalkenWidth += 1.92f;
                            Globals.SoundManager.EnvironmentSoundEffects["magic"].Play();
                        } else {
                            // Heilen:
                            if (lifePoints + _healingAmount > maxLifePoints)
                            {
                                lifePoints = maxLifePoints;
                            }
                            else
                            {
                                lifePoints += _healingAmount;
                            }
                            _currentHealingBalkenWidth = 0;
                            _healingInProgress = false;
                            _runtimeAction = 0.0;
                            _healingJustUsed = true;
                        }
                    }
                    break;
            }
            
            // Update Projectiles:
            if (_pathfindingPrjectile != null)
            {
                var pillars = Globals.RoomScene.ReturnListOfPillars();
                _pathfindingPrjectile.Update(Globals.GameTime);
                // Pro Projektil einmal alle Säulen checken:
                foreach (var pillar in pillars)
                {
                    // Bei Kollision mit Säule, ein Zwischenziel für Trudes Weg setzen:
                    // CollisonManager.CheckCollisionRectangle(pillar.CurrentBbox, projectile.CurrentBbox)
                    float dist = CollisonManager.CheckDistance(
                        new Vector2(pillar.Position.X, pillar.Position.Y),
                        new Vector2(_pathfindingPrjectile.Position.X + Globals.World.Position.X, _pathfindingPrjectile.Position.Y + Globals.World.Position.Y));
                    if (dist <= 150)
                    {
                        _walkingtowards = pillar.Position + Globals.World.Position;
                        // _ausweichZiel = true;
                        _targetIsPlayer = false;
                        Console.WriteLine($"Neues Zwischenziel: {dist}, {pillar.Position.X}, {pillar.Position.Y}");
                    }
                }
            }
            // Update Pathfinding Target:
            if(_pathfindingPrjectile != null) _pathfindingPrjectile.Update(Globals.GameTime);
            
            // Check if projectiles hit player:
            foreach (Projectile projectile in _projectilesList)
            {
                if (projectile.IsActive)
                {
                    if (MathUtils.GetDistance(projectile.GetCenter(), Globals.Player.Position + new Vector2(32, 32) + Globals.World.Position) <= projectile.GetSize())
                    {
                        Console.WriteLine($"Projektil trifft player - remove and do damage! {_projectileDamage}");
                        Globals.Player.LifePoints -= _projectileDamage;
                        Globals.SoundManager.EnvironmentSoundEffects["fire"].Play();
                        projectile.IsActive = false;
                        // Statistics Schaden erlitten erhöhen:
                        Globals.StatisticsScene.RaiseStatistic(_projectileDamage, StatisticsScene.StatisticType.DmgTaken);
                        // Achievement 'Unantastbar' kann jetzt nicht mehr erreicht werden:
                        Globals.AchievementsScene.SetUnantastbarDidGetDamage();
                    }
                }
            }
        }
        else
        {
            _trudeState = TrudeState.STANDING;
            // Trudes K.O. Timer soll auch laufen, wenn Trude nicht im Raum ist:
            {
                // Nach gewissen Sekunden wird Trude wiederbelebt:
                Globals.TrudeKoTime -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;;
                // Trude wiederbeleben, wenn der K.O. Timer abgelaufen ist:
                if (Globals.TrudeKoTime <= 0)
                {
                    lifePoints = maxLifePoints;
                    Globals.TrudeKoTime = TrudeKoTime;
                    _attackingAndIgnoringDistance = false;
                    _trudeState = TrudeState.WALKING; // Trude läuft wieder
                    _isWherePlayerIs = true; // Trude in den Raum holen
                }
            }
        }
    }

    // Für AStar benötigt:
    private Rectangle GetWorldBBox()
    {
        return new Rectangle((int)_position.X, (int)_position.Y, (int)_spriteSheetStanding.Height * _scaleTrude,
            (int)_spriteSheetStanding.Height * _scaleTrude);
    }

    public bool PillarContact()
    {
        var pillars = Globals.RoomScene.ReturnListOfPillars();
        // Pro Projektil einmal alle Säulen checken:
        foreach (var pillar in pillars)
        {
            // Bei Kollision mit Säule, ein Zwischenziel für Trudes Weg setzen:
            // CollisonManager.CheckCollisionRectangle(pillar.CurrentBbox, projectile.CurrentBbox)
            float dist = CollisonManager.CheckDistance(
                new Vector2(pillar.Position.X, pillar.Position.Y),
                new Vector2(_position.X + Globals.World.Position.X, _position.Y + Globals.World.Position.Y));
            if (dist <= 200)
            {
                return true;
            }
        }
        return false;
    }
    
    public void Revive()
    {
        lifePoints = maxLifePoints; // Lebenspunkte zurücksetzen
        Globals.TrudeKoTime = TrudeKoTime; // K.O.-Timer zurücksetzen
        _runtimeAction = 0.0; // Timer der Aktionen zurücksetzen
        _attackingAndIgnoringDistance = false;
        _currentHealingBalkenWidth = 0.0f;
        _trudeState = TrudeState.WALKING;
    }

    public void ResetValuesAndCounters()
    {
        // Alle Werte auf den Startpunkt der Aktionen zurücksetzen:
        ResetValuesNahkampf();
        ResetValuesHealing();
        ResetValuesAttacking();
    }

    public void ResetValuesNahkampf()
    {
        // WEAPONHIT (Nahkampfangriff)
        _weaponRaiseTimeCurrent = 0.0;
        _weaponRaiseDistanceCurrent = 0;
        _weaponRotationCurrent = 180f;
        _weaponScaleCurrent = 1f;
    }
    
    public void ResetValuesHealing()
    {
        // HEALING
        _currentHealingBalkenWidth = 0;
    }
    
    public void ResetValuesAttacking()
    {
        // ATTACKING
        _attackRadiusCurrent = 1;
    }

    public bool CheckIfTrudeIsInSameRoom()
    {
        return _isWherePlayerIs;
    }

    public void GetTrudeInRoom()
    {
        _isWherePlayerIs = true;
    }

    public void KickTrudeOutOfRoom()
    {
        _isWherePlayerIs = false;
    }
    
    public bool CheckTrudeKO()
    {
        if (_trudeState == TrudeState.KO)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public void Draw(GameTime gameTime, SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        if (_path != null && _path.Count > 0)
        {
            foreach (var piece in _path)
            {
                // Linie malen:
                DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(piece.X, piece.Y), Color.Yellow, 2);
            }
            // Linie malen:
            DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(_path[0].X, _path[0].Y), Color.Yellow, 2);
        }

        var pillars = Globals.RoomScene.ReturnListOfPillars();
        foreach (var pillar in pillars)
        {
            // Pillar malen
            Rectangle PillarRectangle = new Rectangle((int)pillar.Position.X - (int)worldPosition.X, (int)pillar.Position.Y - (int)worldPosition.Y, pillar.CurrentBbox.X / 4, pillar.CurrentBbox.Y / 4);
            spriteBatch.Draw(_whitePixel, PillarRectangle, Color.YellowGreen);
        }
        
        if (_isWherePlayerIs)
        {
            int columns = _spriteSheetStanding.Width / _frameWidth;
            int row = _currentFrame / columns;
            int column = _currentFrame % columns;

            // Bereich für aktuellen Frame berechnen:
            Rectangle sourceRectangle = new Rectangle(column * _frameWidth, row * _frameHeight, _frameWidth, _frameHeight);

            // Trude: Hintergrundbalken (grau)
            Rectangle backgroundRectTrude = new Rectangle((int)_position.X - (int)worldPosition.X - 100, (int)_position.Y - (int)worldPosition.Y - 70, 200, 20);
            spriteBatch.Draw(_whitePixel, backgroundRectTrude, Color.Gray);
            // Trude: Lebensbalken (rot)
            int lifeBarWidthTrude = (int)(200 * ((float)lifePoints / maxLifePoints)); // Breite basierend auf Lebenspunkten
            Rectangle lifeBarRectTrude = new Rectangle((int)_position.X - (int)worldPosition.X - 100, (int)_position.Y - (int)worldPosition.Y - 70, lifeBarWidthTrude, 20);
            spriteBatch.Draw(_whitePixel, lifeBarRectTrude, Color.Red);
            // Trude: Lebensbalken Text
            spriteBatch.DrawString(_font, $"{lifePoints}/{maxLifePoints}", new Vector2(_position.X - worldPosition.X - 50, _position.Y - worldPosition.Y - 70), Color.White);
            
            switch (_trudeState)
            {
                case TrudeState.CHASINGENEMY:
                case TrudeState.STANDING:
                    spriteBatch.Draw(_spriteSheetStanding,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // WEIßE Linie zur Spielfigur malen, wenn STANDING:
                    DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), Color.White, 2);
                    break;
                case TrudeState.WALKING:
                    spriteBatch.Draw(_spriteSheetWalking,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // GRÜNE Linie zum aktullen Ziel malen, wenn WALKING:
                    DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(_walkingtowards.X - worldPosition.X, _walkingtowards.Y - worldPosition.Y), Color.Green, 2);
                    break;
                case TrudeState.WEAPONHIT:
                    spriteBatch.Draw(_spriteSheetStanding,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // Waffe Malen, wenn sie den Nahkampfschlag macht:
                    spriteBatch.Draw(_weaponTexture,
                        new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y - _weaponRaiseDistanceCurrent),
                        new Rectangle(0, 0, _weaponTexture.Width, _weaponTexture.Height),
                        Color.White,
                        (float)_weaponRotationCurrent,
                        _originChange,
                        (float)_weaponScaleCurrent,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // WEIßE Linie zur Spielfigur malen, wenn STANDING:
                    DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(Globals.Player.Position.X, Globals.Player.Position.Y), Color.White, 2);
                    break;
                case TrudeState.CHASINGPLAYER:
                    spriteBatch.Draw(_spriteSheetWalking,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.Red,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // ROTE Linie zum aktullen Ziel (Spielfigur) malen, wenn CHASINGPLAYER:
                    DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(_walkingtowards.X, _walkingtowards.Y), Color.Red, 4);
                    break;
                case TrudeState.KO:
                    spriteBatch.Draw(_spriteSheetKO,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // Hintergrundbalken für die K.O.-Zeit malen:
                    Rectangle koBarRectangle = new Rectangle((int)(_position.X - worldPosition.X), (int)(_position.Y - worldPosition.Y - 48), 150, 20);
                    spriteBatch.Draw(_whitePixel, koBarRectangle, Color.White);
                    // Countdown für die K.O.-Zeit schreiben:
                    spriteBatch.DrawString(_font, ($"K.O.: {Math.Ceiling(Globals.TrudeKoTime)} Sekunden"), new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y - 48), Color.Black);
                    break;
                case TrudeState.ATTACKING:
                    spriteBatch.Draw(_spriteSheetAttacking,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    spriteBatch.Draw(_attackCircleTextureLoading, new (_position.X - worldPosition.X, _position.Y - worldPosition.Y), null, new Color(155, 155, 255, 50), _attackRotation, new Vector2(_attackCircleTextureLoading.Width / 2f , _attackCircleTextureLoading.Height / 2f), (0.05f * _attackRadiusCurrent), SpriteEffects.None, 0f);
                    break;
                case TrudeState.SHOOTINGFROMDISTANCE:
                    spriteBatch.Draw(_spriteSheetShooting,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.White,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    break;
                case TrudeState.HEALING:
                    spriteBatch.Draw(_spriteSheetWalking,
                        _position - worldPosition,
                        sourceRectangle,
                        Color.LightGreen,
                        0f,
                        _originChange,
                        _scaleTrude,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // Castbar Heilzauber
                    Rectangle HealingRectangle = new Rectangle((int)_position.X - (int)worldPosition.X - 80, (int)_position.Y - (int)worldPosition.Y, (int)_currentHealingBalkenWidth, 30);
                    spriteBatch.Draw(_whitePixel, HealingRectangle, Color.Green);
                    break;
            }
            // Draw Projectiles:
            foreach (Projectile projectile in _projectilesList)
            {
                projectile.Draw(spriteBatch);
            }
            // Draw Pathfinding Projectile:
            if(_pathfindingPrjectile != null)
            {
                _pathfindingPrjectile.Draw(Globals.SpriteBatch);
                // WEIßE Linie zwischen Trude und Pathfinding Projectile:
                DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(_pathfindingPrjectile.Position.X + Globals.World.Position.X, _pathfindingPrjectile.Position.Y + Globals.World.Position.Y), Color.Yellow, 2);
            }


        }
        else
        {
            // Trude is not here...
            // But we draw her K.O.-Time:
            // Hintergrundbalken für die K.O.-Zeit malen:
            Rectangle koBarRectangle = new Rectangle(0, 0, 150, 20);
            spriteBatch.Draw(_whitePixel, koBarRectangle, Color.White);
            // Countdown für die K.O.-Zeit schreiben:
            spriteBatch.DrawString(_font, ($"Trude K.O.: {Math.Ceiling(Globals.TrudeKoTime)}s"), new Vector2(0, 0), Color.Black);
        }
    }

    public Rectangle GetBoundingBox()
    {
        return new Rectangle((int) _position.X, (int) _position.Y, _frameWidth * _scaleTrude, _frameHeight * _scaleTrude);
    }

    public Vector2 GetPosition()
    {
        return _position;
    }

    public float GetPositionX()
    {
        return _position.X;
    }
    
    public float GetPositionY()
    {
        return _position.Y;
    }
    
    public void SetToAttackMode()
    {
        _attackingAndIgnoringDistance = true;
        _trudeState = TrudeState.CHASINGPLAYER;
        _isWherePlayerIs = true;
    }
    
    private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
    {
        // Berechne die Länge und den Winkel der Linie
        float length = Vector2.Distance(start, end);
        float angle = (float)Math.Atan2(end.Y - start.Y, end.X - start.X);

        // Erstelle eine Textur für die Linie
        Texture2D lineTexture = CreateLineTexture(thickness);

        // Zeichne die Linie
        spriteBatch.Draw(lineTexture, start, null, color, angle, Vector2.Zero, new Vector2(length / lineTexture.Width, 1), SpriteEffects.None, 0);
    }

    public void ToggleIfTrudeIsWherePlayerIs()
    {
        /*
         This function toggles on or off if Trude is where the player is located.
         */
        
        if (_isWherePlayerIs) _isWherePlayerIs = false; else _isWherePlayerIs = true;
    }
    
    private Texture2D CreateLineTexture(float thickness)
    {
        // Erstelle eine Textur für die Linie
        Texture2D texture = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        Color[] data = new Color[1];
        data[0] = Color.White; // Farbe der Linie
        texture.SetData(data);

        return texture;
    }
}
