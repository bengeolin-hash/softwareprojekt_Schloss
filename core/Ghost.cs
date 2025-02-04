using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace Schloss;

public class Ghost : Collidable
{
    
    /*
     Öffentliche Funktionen/Methoden:
     (1) ...
     Öffentliche Variablen:
     (2) ...
     */
    
    // Verschiedenes:
    public EntityType Type { get; set; }
    // Für Lebensanzeige:
    private Texture2D _whitePixel;
    public SpriteFont _font;
    
    // Variablen allgemein:
    private float _walkingSpeed = 1f; // So schnell Läuft der Gheist.
    private double _runtimeAction; // Kann verwendet werden, um die Länger einer Aktion zu bestimmen.
    private bool _goLeft = false; // Flip sprite if true
    
    // Variablen für die Darstellung:
    private Texture2D _spriteSheetWalking;
    private float _scaleGhost = 2f; // Skalierung speziell für Trude - da diese größer angezeigt werden soll.
    private bool _highlighted = false;
    private Color _currentColor = Color.White;

    // Variablen für den Angriff:
    private int _damageAmount = 10;
    private int _damageAmountMax = 50;
    private float _damageIntervallTimeDamage = 0.15f;
    private float _damageIntervallTimeBetween = 1.0f;

    // Debug Vars:
    private Texture2D _pixel;
    
    // Die States in denen sich der Geist befinden kann:
    private enum GhostState
    {
        STANDING,
        STANDINGHIGHLIGHTED,
        WALKING,
        WALKINGHIGHLIGHTED
    };
    private GhostState _ghostState;
    
    private Vector2 _position;
    private Vector2 _walkingtowards; // Zu diesem Punkt ist Trude gerade unterwegs.
    private Vector2 _direction; // In diese Richtung ist Trude aktuell unterwegs.
    private List<Vector2> _path = new List<Vector2>();

    private Random _random; // Out of here, we can call a random Number with random.Next(startrange, endrange).

    private int speed = 1;
    
    public Ghost(Vector2 startposition)
    {
        _position = startposition;
        
        _ghostState = GhostState.STANDING;
        
        Type = EntityType.Ghost;

        // Bilder:
        _spriteSheetWalking = Globals.Content.Load<Texture2D>("Ghost");
        
        // Weißes Pixel erstellen für Lebensbalken und Balken:
        _whitePixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _whitePixel.SetData(new[] { Color.White });

        // Schrift für Text laden:
        _font = Globals.Content.Load<SpriteFont>("JerseyRegularFont");
        
        _random = new Random();

        _walkingtowards = new Vector2(Globals.Graphics.PreferredBackBufferWidth / (float)2, Globals.Graphics.PreferredBackBufferHeight / (float)2);
        _runtimeAction = 0;
        CurrentBbox = getWorldBBox(_position);
        Globals.TileManager.Register(this);
        Console.WriteLine($"Geist erschaffen an Position: {_position}");

        // Debug
        _pixel = new Texture2D(Globals.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }
    
    protected void DrawDebugBox()
    {
        if (true)
        {
            Rectangle r2 = CurrentBbox;
            r2.Offset(-Globals.World.Position);
            Globals.SpriteBatch.Draw(_pixel, r2, Type == EntityType.Enemy ? new Color(255, 0, 0, 128) : new Color(0, 255, 0, 128));
        }
    }
    
    public void Update(Rectangle roomSize, StarPointer starPointer)
    {
        
        // Ghost macht nur Schaden in gewissen Zeitintervallen:
        _runtimeAction += Globals.GameTime.ElapsedGameTime.TotalSeconds;
        if (_runtimeAction <= _damageIntervallTimeBetween)
        {
            _damageAmount = 0;
            _currentColor = Color.White;
        }
        else if (_runtimeAction > _damageIntervallTimeBetween && _runtimeAction <= _damageIntervallTimeBetween + _damageIntervallTimeDamage)
        {
            _damageAmount = _damageAmountMax;
            _currentColor = Color.LightCoral;
        }
        else
        {
            _runtimeAction = 0f;
        }

        switch (_ghostState)
            {
                case GhostState.STANDING:
                    // Standing...
                    break;
                case GhostState.STANDINGHIGHLIGHTED:
                case GhostState.WALKING:
                case GhostState.WALKINGHIGHLIGHTED:
                    _direction = _walkingtowards - _position;
                    float distance = _direction.Length();
                    if (distance > 1) _direction.Normalize();
                    _goLeft = _direction.X < 0;
                    // Laufen oder angekommen sein und dann auf STANDING stellen und Highlight entdernen:
                    if (distance >= 5)
                    {
                        if (_path == null)
                        {
                            moveIfPossible();
                        }
                        else
                        {
                            if (_path.Count == 0 && distance > 50)
                            {
                                Stopwatch sw = new Stopwatch();
                                if (starPointer.ap == null)
                                {
                                    sw.Start();
                                    starPointer.ap = new AStar(roomSize, getWorldBBox(_position), Globals.TileManager, 1, null, null);
                                    sw.Stop();
                                    System.Diagnostics.Debug.WriteLine($"AStar braucht: {sw.ElapsedMilliseconds}, Edges : {starPointer.ap.getEdges()}, Nodes: {starPointer.ap.getNodes()}");
                                }
                                sw.Start();
                                _path = starPointer.ap.MakePath(_walkingtowards, _position);
                                sw.Stop();
                                System.Diagnostics.Debug.WriteLine($"MakePath braucht: {sw.ElapsedMilliseconds} path-Länage = {(_path == null ? -1 : _path.Count)}");
                            }
                            if (_path == null) return;
                            if (_path.Count == 0) return;
                            Vector2 toMove = _path[0] - _position;
                            Vector2 step = Vector2.Normalize(toMove) * _walkingSpeed;
                            if (toMove.Length() < 0.5 || toMove.Length() < step.Length())
                            {
                                step = toMove;
                                _path.RemoveAt(0);
                            }
                            _direction = step;
                            moveIfPossible();
                        }
                    }
                    else
                    {
                        _ghostState = GhostState.STANDING;
                        _highlighted = false;
                    }
                    break;
            }
    }

    private bool moveIfPossible()
    {
        if (Globals.CurrentlyActiveScene.activeScene == Scenes.TECHDEMO)
        {
            Rectangle r = getWorldBBox(_position);
            Vector2 pNew = _position + _direction * _walkingSpeed;
            Rectangle rNew = getWorldBBox(pNew);
            if (Globals.TileManager.checkCollision(rNew, this)) return false;
            if (Globals.TileManager.NeedRegister(r, rNew))
            {
                Globals.TileManager.Unregister(this);
                _position += _direction * _walkingSpeed; // Gheist laufen lassen
                CurrentBbox = getWorldBBox(_position);
                Globals.TileManager.Register(this);
            }
            else { _position += _direction * _walkingSpeed; CurrentBbox = getWorldBBox(_position); }
            System.Diagnostics.Debug.Assert(CurrentBbox == rNew);
            return true;
        }
        else
        {
            Vector2 direction = _walkingtowards - _position;
            
            if (direction != Vector2.Zero)
            {
                direction.Normalize();
            }
            
            _position += direction * speed;

            float distanceToTarget = Vector2.Distance(_position, _walkingtowards);

            if (distanceToTarget < speed)
            {
                // Object has reached (or is very close to) the target
                _position = _walkingtowards;
            }
            else
            {
                // Move the object
                _position += direction * speed;
            }

            CurrentBbox = getWorldBBox(_position);
            return true;
        }

    }
    
    
    public void Draw()
    {   
        //  bugBox();
        // Bereich für aktuellen Frame berechnen:
        Rectangle sourceRectangle = new Rectangle(0, 0, _spriteSheetWalking.Width, _spriteSheetWalking.Height);
        
        Globals.DrawDebugBox(CurrentBbox);

        // debug pathfinding
        if (_path != null && _path.Count > 0 && Globals.CurrentlyActiveScene.activeScene == Scenes.TECHDEMO)
        {
            Vector2 p = _position;
            foreach (Vector2 vec in _path)
            {
                DrawPath(Globals.SpriteBatch, p, vec);
                p = vec;
            }
        }
        switch (_ghostState)
        {
            case GhostState.STANDING:
            case GhostState.STANDINGHIGHLIGHTED:
            case GhostState.WALKING:
            case GhostState.WALKINGHIGHLIGHTED:
                if (!_highlighted)
                {
                    Globals.SpriteBatch.Draw(_spriteSheetWalking,
                        _position - Globals.World.Position,
                        sourceRectangle,
                        _currentColor,
                        0f,
                        Vector2.Zero,
                        _scaleGhost,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // WEIßE Linie zur Spielfigur malen:
                    // DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(_walkingtowards.X - worldPosition.X,_walkingtowards.Y - worldPosition.Y), Color.White, 2);
                }
                else
                {
                    Globals.SpriteBatch.Draw(_spriteSheetWalking,
                        _position - Globals.World.Position,
                        sourceRectangle,
                        Color.Blue,
                        0f,
                        Vector2.Zero,
                        _scaleGhost,
                        _goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                        0f);
                    // BLAUE Linie zur Maus malen:
                    // DrawLine(spriteBatch, new Vector2(_position.X - worldPosition.X, _position.Y - worldPosition.Y), new Vector2(Mouse.GetState().X, Mouse.GetState().Y), Color.Blue, 2);
                }
                break;
        }
    }

    // ALL DEBUG!!!
    private void DrawPath(SpriteBatch spriteBatch, Vector2 from, Vector2 to)
    {
        Rectangle r2;
        r2 = toRect(to, from);
        if (r2.Width == 0) r2.Width = 2;
        if (r2.Height == 0) r2.Height = 2;
        r2.X -= (int)Globals.World.Position.X;
        r2.Y -= (int)Globals.World.Position.Y;
        spriteBatch.Draw(_pixel, r2, new Color(200, 200, 0, 128));
    }

    private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
    {
        // Berechne die Länge und den Winkel der Linie
        float length = Vector2.Distance(start, end);
        float angle = (float)Math.Atan2(end.Y - start.Y, end.X - start.X);

        // Erstelle eine Textur für die Linie
        Texture2D lineTexture = CreateLineTexture(Globals.Graphics.GraphicsDevice, thickness);

        // Zeichne die Linie
        spriteBatch.Draw(lineTexture, start, null, color, angle, Vector2.Zero, new Vector2(length / lineTexture.Width, 1), SpriteEffects.None, 0);
    }

    private Rectangle toRect(Vector2 a, Vector2 b)
    {
        //we need to figure out the top left and bottom right coordinates
        //we need to account for the fact that a and b could be any two opposite points of a rectangle, not always coming into this method as topleft and bottomright already.
        int smallestX = (int)Math.Min(a.X, b.X); //Smallest X
        int smallestY = (int)Math.Min(a.Y, b.Y); //Smallest Y
        int largestX = (int)Math.Max(a.X, b.X);  //Largest X
        int largestY = (int)Math.Max(a.Y, b.Y);  //Largest Y

        //calc the width and height
        int width = largestX - smallestX;
        int height = largestY - smallestY;

        //assuming Y is small at the top of screen
        return new Rectangle(smallestX, smallestY, width, height);
    }
    // DEBUG STOP !!!

    private Texture2D CreateLineTexture(GraphicsDevice graphics, float thickness)
    {
        // Erstelle eine Textur für die Linie
        Texture2D texture = new Texture2D(graphics, 1, 1);
        Color[] data = new Color[1];
        data[0] = Color.White; // Farbe der Linie
        texture.SetData(data);

        return texture;
    }

    public Rectangle GhostsRectangle()
    {
        return _spriteSheetWalking.Bounds;
    }
    
    public Vector2 GhostsPositon()
    {
        return _position;
    }

    public void CheckMouseAndHighlight(StarPointer starPointer)
    {
        Vector2 mp = new Vector2(Mouse.GetState().X, Mouse.GetState().Y);
        Vector2 gp = new Vector2(_position.X + _spriteSheetWalking.Width  / 2 - Globals.World.Position.X,
                                 _position.Y + _spriteSheetWalking.Height / 2 - Globals.World.Position.Y);
        float dist = MathUtils.GetDistance(mp, gp);
        if (dist <= _spriteSheetWalking.Width)
        {
            _highlighted = true;
            starPointer.ap = null;
        } else if (dist > _spriteSheetWalking.Width && _highlighted)
        {
            _walkingtowards = Globals.World.Position + mp;
            if (Globals.CurrentlyActiveScene.activeScene == Scenes.TECHDEMO)_path = new List<Vector2>();
            _ghostState = GhostState.WALKING;
            _highlighted = false;
        }
    }

    public void Mark()
    {
        _highlighted = true;
    }

    public bool Highlighted()
    {
        // Gibt zurück, ob der Geist angewählt ist:
        return _highlighted;
    }

    public int GetDamageValue()
    {
        // Gibt den Schaden zurück, den der Geist anrichtet:
        return _damageAmount;
    }

    private Rectangle getWorldBBox(Vector2 pos)
    {
        return new Rectangle((int) Math.Round(pos.X), (int) Math.Round(pos.Y), (int)(_spriteSheetWalking.Width * _scaleGhost), (int)(_spriteSheetWalking.Height * _scaleGhost));
    }
    
}
