using AdventOfCode.Shared;
using AdventOfCode.Shared.Algorithms;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day06;

public class Day06 : Day
{
    public Day06() : base(2026, 6, "Day06/input_2026_06.txt", "535", "", true)
    {

    }

    private LightGrid  _lightGrid;
    
    public override void Initialise()
    {
        _lightGrid = new LightGrid();
        foreach (var line in InputLines)
        {
            var split = line.Split('-');
            var left = int.Parse(split[0]);
            foreach (var right in split[1].Split(',').Select(int.Parse))
            {
                _lightGrid.AddConnection(left, right);
                _lightGrid.AddConnection(right, left);
            }
        }
    }
/*
    public string Part1Draft()
    {
        var corners = _connections
            .Where(x => x.Value.Count == 2)
            .Select(x => x.Key)
            .ToList();
        
        var edges = _connections
            .Where(x => x.Value.Count == 3)
            .Select(x => x.Key)
            .ToList();

        var cornerOne = corners[0];
        var cornerTwo = corners[1];
        var cornerThree = corners[2];
        var cornerFour = corners[3];

        var edge = new List<int>();
        edge.Add(cornerOne);
        
        TraceLine($"Corner {cornerOne}");

        var current = cornerOne;
        bool completeEdge = false;
        while (!completeEdge)
        {
            var next = _connections[current]
                .Where(x => edges.Contains(x))
                .Where(x => !edge.Contains(x))
                .FirstOrDefault();

            if (next == 0)
            {
                var destCorner = _connections[current]
                    .Where(x => corners.Contains(x))
                    .FirstOrDefault();
                
                TraceLine($"Leads to {destCorner}");
                edge.Add(destCorner);
                completeEdge = true;
            }
            else
            {
                TraceLine($" Next Edge {current}");
                edge.Add(next);
                current = next;
            }
        }
        
        return string.Empty;
    }
    */

    public override string Part1()
    {
        var currentGrid = _lightGrid;

        while (currentGrid.GetNonBorderLights().Count > 1)
        {
            currentGrid = currentGrid.StripBorder();
        }
        
        return currentGrid.GetNonBorderLights().Single().ToString();
    }
    
    public override string Part2()
    {
        return string.Empty;
    }

    private class LightGrid
    {
        public int LightCount => _connections.Count;

        public int FirstLight => _connections.Keys.First();
        
        private Dictionary<int, HashSet<int>> _connections = [];

        public void AddConnection(int left, int right)
        {
            if (!_connections.ContainsKey(left))
            {
                _connections[left] = new HashSet<int> { right };
                return;
            }
        
            _connections[left].Add(right);
        }

        public bool IsCorner(int id)
        {
            return _connections.ContainsKey(id) && _connections[id].Count == 2;
        }

        public bool IsEdge(int id)
        {
            return _connections.ContainsKey(id) && _connections[id].Count == 3;
        }

        public List<int> GetNonBorderLights()
        {
            return _connections.Keys
                .Where(l => !IsCorner(l) && !IsEdge(l))
                .ToList();
        }

        public LightGrid StripBorder()
        {
            var newGrid = new LightGrid();
            foreach (var id in _connections.Keys)
            {
                if (IsCorner(id) || IsEdge(id))
                {
                    continue;
                }
                
                foreach (var neighbour in _connections[id])
                {
                    if (IsCorner(neighbour) || IsEdge(neighbour))
                    {
                        continue;
                    }
                    newGrid.AddConnection(id, neighbour);
                    newGrid.AddConnection(neighbour, id);
                }
            }

            return newGrid;
        }
    }
}