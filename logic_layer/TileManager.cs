using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;



namespace Schloss.logic_layer;


public class Collidable
{
    public Rectangle registeredBbox;
    public Rectangle currentBbox;

    public virtual Rectangle getWorldBBox(World world) { return new Rectangle(); }
}


public class TileManager
{
    private struct NumTile
    {
        public int x, y;
    }

    private class Tile
    {
        public List<Collidable> collidables = new List<Collidable>();
    }

    private readonly int _tileSize;
    private Dictionary<NumTile, Tile> _tiles = new Dictionary<NumTile, Tile>();

    public TileManager(int tileSize)
    {
        _tileSize = tileSize;
    }

    private IEnumerable<NumTile> getNumTiles(Rectangle r)
    {
        NumTile numTile;
        int top, left, right, bot;
        top = r.Top / _tileSize;
        left = r.Left / _tileSize;
        right = r.Right / _tileSize;
        bot = r.Bottom / _tileSize;
        for (numTile.x = left; numTile.x <= right; numTile.x++)
        {
            for (numTile.y = top; numTile.y <= bot; numTile.y++)
            {
                yield return numTile;
            }
        }
    }

    public List<Collidable> GetCollidables(Rectangle r)
    {
        List<Tile> myTiles = new List<Tile>();
        foreach (NumTile numTile in getNumTiles(r))
            if (_tiles.ContainsKey(numTile)) myTiles.Add(_tiles[numTile]);

        Dictionary<Collidable, int> myCollidables = new Dictionary<Collidable, int>();
        foreach (Tile tile in myTiles)
        {
            foreach (Collidable j in tile.collidables)
            {
                myCollidables[j] = 1;
            }
        }
        List<Collidable> result = new List<Collidable> ();
        foreach (Collidable c in myCollidables.Keys)
        {
            result.Add(c);
        }
        return result;
    }

    public void Register(Rectangle r, Collidable c)
    {
        System.Diagnostics.Debug.Assert(!r.IsEmpty);
        foreach (NumTile numTile in getNumTiles(r))
        {
            if (!_tiles.ContainsKey(numTile)) _tiles[numTile] = new Tile();
            _tiles[numTile].collidables.Add(c);
            c.registeredBbox = r;
        }
    }

    public void Unregister(Collidable c)
    {
        foreach (NumTile numTile in getNumTiles(c.registeredBbox))
        {
            if (!_tiles.ContainsKey(numTile)) continue;
            _tiles[numTile].collidables.Remove(c);
            if (_tiles[numTile].collidables.Count == 0) { _tiles.Remove(numTile); }
        }
    }

    public bool NeedRegister(Rectangle r1, Rectangle r2)
    {
        int top1, left1, right1, bot1, top2, left2, right2, bot2;
        top1 = r1.Top / _tileSize;
        left1 = r1.Left / _tileSize;
        right1 = r1.Right / _tileSize;
        bot1 = r1.Bottom / _tileSize;
        top2 = r2.Top / _tileSize;
        left2 = r2.Left / _tileSize;
        right2 = r2.Right / _tileSize;
        bot2 = r2.Bottom / _tileSize;
        if (top1 == top2 && left1 == left2 && right1 == right2 && bot1 == bot2)
            return false;
        return true;
    }

    public bool checkCollision(Rectangle r, Collidable myself)
    {
        foreach (Collidable collidable in GetCollidables(r))
        {
            if (collidable == myself) continue;
            Rectangle rme = r;
            //rme.Width++;
            //rme.Height++;
            Rectangle rother = collidable.currentBbox;
            //rother.Width++;
            //rother.Height++;
            if (rme.Intersects(rother))
            {
                // System.Diagnostics.Debug.WriteLine(rme.ToString() + " " + rother.ToString());
                return true;
            }
        }
        return false;
    }
}