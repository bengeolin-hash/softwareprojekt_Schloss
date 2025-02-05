using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace Schloss;

public class AStar
{
    public class Node
    {
        public readonly int X, Y;
        public Node Parent;
        public float G, H;
        public float F => G + H;

        public Node(int x, int y, Node parent = null)
        {
            X = x;
            Y = y;
            Parent = parent;
        }
    }

    private readonly Vector2 _startGrid;
    private int _cols, _rows;
    private Rectangle _patchRect;
    private int[,] _grid;

    public AStar(Rectangle roomRect, Rectangle patchRect, TileManager tileManager, int gridsize, Collidable collidable, Player player)
    {
        // inizialize grid
        _patchRect = patchRect; // _ is der kleinere. (f�r genauere Wege)
        _patchRect.Width /= gridsize;
        _patchRect.Height /= gridsize;
        int leftOff = (_patchRect.X - roomRect.X) / _patchRect.Width;
        int topOff  = (_patchRect.Y - roomRect.Y) / _patchRect.Height;
        _cols = 1 + leftOff + (roomRect.Right  - _patchRect.Right)  / _patchRect.Width;
        _rows = 1 + topOff  + (roomRect.Bottom - _patchRect.Bottom) / _patchRect.Height;
        _startGrid.X = _patchRect.X - leftOff * _patchRect.Width;
        _startGrid.Y = _patchRect.Y - topOff  * _patchRect.Height;
        // make grid    lieber bool?
        _grid = new int[_cols, _rows];
        for (int x = 0; x < _cols; x++)
        {
            for (int y = 0; y < _rows; y++)
            {
                patchRect.X = (int) _startGrid.X + x * _patchRect.Width;
                patchRect.Y = (int) _startGrid.Y + y * _patchRect.Height;
                if (tileManager.checkCollision(patchRect, collidable, player)) _grid[x, y] = 1;
                else _grid[x, y] = 0;
            }
        } 
    }

    public int getNodes() { return _cols * _rows; }
    public int getEdges() { return _cols * (_rows - 1) + (_cols - 1) * _rows; }

    public List<Vector2> MakePath(Vector2 endPos, Vector2 startPos)
    {
        (int, int) startPoint, endPoint;
        startPoint.Item1 = (int) (startPos.X - _startGrid.X) / _patchRect.Width;
        startPoint.Item2 = (int) (startPos.Y - _startGrid.Y) / _patchRect.Height;
        endPoint.Item1 = (int) Math.Round((endPos.X - _startGrid.X) / _patchRect.Width);
        if (endPoint.Item1 < 0) endPoint.Item1 = 0;
        if (endPoint.Item1 >= _cols) endPoint.Item1 = _cols - 1;
        endPoint.Item2 = (int) Math.Round((endPos.Y - _startGrid.Y) / _patchRect.Height);
        if (endPoint.Item2 < 0) endPoint.Item2 = 0;
        if (endPoint.Item2 >= _rows) endPoint.Item2 = _rows - 1;
        if (_grid[startPoint.Item1, startPoint.Item2] == 1) _grid[startPoint.Item1, startPoint.Item2] = 0;
        if (_grid[endPoint.Item1, endPoint.Item2] == 1)
        {
            if      (endPoint.Item1 > 0         && _grid[endPoint.Item1 - 1, endPoint.Item2] == 0) endPoint.Item1 -= 1;
            else if (endPoint.Item1 < _cols - 1 && _grid[endPoint.Item1 + 1, endPoint.Item2] == 0) endPoint.Item1 += 1;
            else if (endPoint.Item2 > 0         && _grid[endPoint.Item1, endPoint.Item2 - 1] == 0) endPoint.Item2 -= 1;
            else if (endPoint.Item2 < _rows - 1 && _grid[endPoint.Item1, endPoint.Item2 + 1] == 0) endPoint.Item2 += 1;

        }
        var path = FindPath(_grid, startPoint, endPoint);
        if (path == null) return null;
        List<Vector2> vecPath = new List<Vector2>();
        foreach (var point in path)
        {
            Vector2 vec = new Vector2();
            vec.X = _startGrid.X + point.Item1 * _patchRect.Width;
            vec.Y = _startGrid.Y + point.Item2 * _patchRect.Height;
            vecPath.Add(vec);
        }
        return vecPath;
    }

    public static List<(int, int)> FindPath(int[,] grid, (int, int) start, (int, int) end)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        var openList = new PriorityQueue<Node, float>();
        var nodeMap = new Dictionary<(int, int), Node>();
        var closedList = new HashSet<(int, int)>();

        Node startNode = new Node(start.Item1, start.Item2);
        Node endNode = new Node(end.Item1, end.Item2);

        openList.Enqueue(startNode, startNode.F);
        nodeMap[(startNode.X, startNode.Y)] = startNode;

        while (openList.Count > 0)
        {
            Node currentNode = openList.Dequeue();

            if (currentNode.X == endNode.X && currentNode.Y == endNode.Y)
            {
                return ReconstructPath(currentNode);
            }

            closedList.Add((currentNode.X, currentNode.Y));

            foreach (var neighbor in GetNeighbors(currentNode, grid, rows, cols))
            {
                if (closedList.Contains((neighbor.X, neighbor.Y)))
                    continue;

                float tentativeG = currentNode.G + 1;

                if (!nodeMap.TryGetValue((neighbor.X, neighbor.Y), out Node existingNode))
                {
                    neighbor.G = tentativeG;
                    neighbor.H = Heuristic(neighbor, endNode);
                    neighbor.Parent = currentNode;
                    openList.Enqueue(neighbor, neighbor.F);
                    nodeMap[(neighbor.X, neighbor.Y)] = neighbor;
                }
                else if (tentativeG < existingNode.G)
                {
                    existingNode.G = tentativeG;
                    existingNode.Parent = currentNode;
                    // PriorityQueue unterst�tzt kein direktes Update -> Wir f�gen das Element erneut hinzu
                    openList.Enqueue(existingNode, existingNode.F);
                }
            }
        }

        return null; // Kein Pfad gefunden
    }

    private static List<Node> GetNeighbors(Node node, int[,] grid, int rows, int cols)
    {
        var neighbors = new List<Node>();

        var directions = new (int, int)[]
        {
            (0, -1), // oben
            (0, 1),  // unten
            (-1, 0), // links
            (1, 0)   // rechts
        };

        foreach (var dir in directions)
        {
            int newX = node.X + dir.Item1;
            int newY = node.Y + dir.Item2;

            if (newX >= 0 && newX < rows && newY >= 0 && newY < cols && grid[newX, newY] == 0)
            {
                neighbors.Add(new Node(newX, newY));
            }
        }

        return neighbors;
    }

    private static float Heuristic(Node a, Node b)
    {
        // Manhattan-Distanz
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    private static List<(int, int)> ReconstructPath(Node endNode)
    {
        var path = new List<(int, int)>();
        Node current = endNode;

        while (current != null)
        {
            path.Add((current.X, current.Y));
            current = current.Parent;
        }

        path.Reverse();
        return path;
    }
}

/*
public class Test
{
    public static void Main()
    {
        // Beispiel-Gitter: 0 = begehbar, 1 = Hindernis
        int[,] grid = new int[,]
        {
            { 0, 1, 0, 0, 0 },
            { 0, 1, 0, 1, 0 },
            { 0, 0, 0, 1, 0 },
            { 0, 1, 0, 0, 0 },
            { 0, 0, 0, 1, 0 },
            { 0, 1, 0, 1, 0 },
            { 0, 0, 0, 0, 0 }
        };

        var start = (0, 0);
        var end = (6, 2);

        var path = AStar.FindPath(grid, start, end);
        if (path != null)
        {
            System.Diagnostics.Debug.WriteLine("Gefundener Pfad:");
            foreach (var point in path)
            {
                System.Diagnostics.Debug.WriteLine($"({point.Item1}, {point.Item2})");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Kein Weg gefunden!");
        }
    }
}
*/