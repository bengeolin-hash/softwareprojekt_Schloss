using System.Collections.Generic;
//using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Schloss;

public class StarPointer
{
    public AStar ap;
}

public class TechDemoScene : InGameScene
{
    private Texture2D _backgroundTexture;
    private Floor _floor;
    private Color[] _floorColors;
    private StarPointer _starPointer = new StarPointer();

    // Variablen für den Geist:
    public List<Ghost> _allGhosts;
    private int _numberOfGhosts = 1000; // Hier noch auf 10000 stellen, wenn das nicht mehr laggt.

    
    public TechDemoScene() : base()
    {
        Globals.TileManager = new TileManager(100);
        _backgroundTexture = Globals.Content.Load<Texture2D>("background");
        _floor = new Floor(10, _backgroundTexture);
        _floorColors = new Color[4];
        _floorColors[0] = Color.Aqua;
        _floorColors[1] = Color.White;
        _floorColors[2] = Color.BlanchedAlmond;
        _floorColors[3] = Color.Firebrick;
        _allGhosts = [];
    }

    public override void Update()
    {
        var keyboardState = Keyboard.GetState();
        var mouseState = Mouse.GetState();
        base.Update();
        
        UpdateAllGhosts();
        HighlightGhosts(mouseState);
        
        CalculateFPS();

        Globals.Input.HandleKeyInput(keyboardState, Keys.C, CreateGhost); 
        Globals.Input.HandleKeyInput(keyboardState, Keys.D6, MarkAllGhosts);             // Alle Geister auswählen
        Globals.Input.HandleKeyInput(keyboardState, Keys.D7, CreateOneThousandGhosts);   // 1000 Geister erstellen
        
    }


    public void CreateGhost()
    {
        /*if (Globals.Inventory.CurrentCast.CastType == CastType.Ghost)
        {
            _allGhosts.Add(new Ghost(Globals.Content, Globals.Graphics, Globals.Player, new Vector2(Globals.World.position.X + Mouse.GetState().X, Globals.World.position.Y + Mouse.GetState().Y)));
        }*/
    }

    private void MarkAllGhosts()
    {
        int i = 0;
        foreach (var ghost in _allGhosts)
        {
            if (i++ >= 1000) break;
            ghost.Mark();
        }
    }
    
    public void CreateOneThousandGhosts()
    {
        // Erstelle 1000 zufällige positionierte Geister:
        int num = _numberOfGhosts;
        for (int i = 0; i < num; i++)
        {
            Vector2 v = new Vector2(i % 50 * 150, i / 50 * 150);
            Rectangle r = new Rectangle((int)v.X, (int)v.Y, 150, 150);
            if (Globals.TileManager.checkCollision(r, null)) { num++;  continue; }
            _allGhosts.Add(new Ghost(Globals.Content, Globals.Graphics, Globals.Player, v));
        }
    }
    
    public void HighlightGhosts(MouseState mouseState)
    {
        // Prüfe alle Geister, ob sie angeklickt wurden...
        if (mouseState.LeftButton == ButtonState.Pressed)
        {
            foreach (var ghost in _allGhosts)
            {
                ghost.CheckMouseAndHighlight(Globals.World, _starPointer);
            }
        }
    }

    public void UpdateAllGhosts()
    {
        Rectangle roomSize = new Rectangle(0, 0, 50 * 150, 21 * 150); // == enough space for all ghosts // borders = new Rectangle(Left, Top, Right - Left, Bottom - Top);
        //Parallel.ForEach(_allGhosts, ghost =>
        foreach (var ghost in _allGhosts)
        {
            ghost.Update(Globals.GameTime, Globals.World, roomSize, _starPointer);
        }
    }
    
    public void CheckForEnemysInGhostReach()
    {
        // Prüfe, ob Trude einen Geist berührt und macht dann dementsprechend Schaden:
        // Enemy erleidet Schaden, wenn Geist ihm zu nahe kommt:
        // TODO: Hier noch mit HashMap abfragen!
        foreach (var ghost in _allGhosts)
        {
            float distToGhost = MathUtils.GetDistance(Globals.Trude.GetPosition(), ghost.GhostsPositon());
            if (distToGhost <= 80)
            {
                Globals.Trude.lifePoints -= ghost.GetDamageValue();
                // Statistik Schaden gemacht erhöhen:
                Globals.StatisticsScene.RaiseStatistic(ghost.GetDamageValue(), StatisticsScene.StatisticType.DmgDone);
            }
        }
    }
   
    public override void Draw(SpriteBatch spriteBatch)
    {
        DrawFloor();
        DrawGhosts();
        base.Draw(Globals.SpriteBatch);
    }

    private void DrawGhosts()
    {
        if (_allGhosts != null)
        {
            foreach (var ghost in _allGhosts)
            {
                ghost.Draw(Globals.GameTime, Globals.SpriteBatch, Globals.World.Position);
            }
        }
    }
    
    private void DrawFloor()
    {
        // Berechne sichtbare Tiles
        int startX = (int)(Globals.World.Position.X / _floor.tileSize) - _floor.viewDistance;
        int endX = (int)(Globals.World.Position.X / _floor.tileSize) + _floor.viewDistance;
        int startY = (int)(Globals.World.Position.Y / _floor.tileSize) - _floor.viewDistance;
        int endY = (int)(Globals.World.Position.Y / _floor.tileSize) + _floor.viewDistance;

        var tileColor = Color.Green;

        // Zeichne sichtbare Tiles
        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                Vector2 tilePosition = new Vector2(x * _floor.tileSize - Globals.World.Position.X,
                    y * _floor.tileSize - Globals.World.Position.Y);
                Globals.SpriteBatch.Draw(_floor.tile, tilePosition, tileColor);
            }
        }

        // Zeichne grauen Boden
        for (int x = 0; x < Globals.Graphics.PreferredBackBufferWidth; x += _backgroundTexture.Width)
        {
            for (int y = 0; y < Globals.Graphics.PreferredBackBufferHeight; y += _backgroundTexture.Height)
            {
                Globals.SpriteBatch.Draw(_backgroundTexture, new Vector2(x - Globals.World.Position.X, y - Globals.World.Position.Y),
                    _floorColors[Globals.Level % 4]);
            }
        }
    }
}