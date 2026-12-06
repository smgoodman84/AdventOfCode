using AdventOfCode.Shared;
using AdventOfCode.Shared.Algorithms;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day06;

public class Day06 : Day
{
    public Day06() : base(2026, 6, "Day06/input_2026_06.txt", "535", "41,37", false)
    {

    }

    private LightGrid  _lightGrid;
    
    public override void Initialise()
    {
        _lightGrid = new LightGrid(TraceLine);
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
        var grid = LightGrid.ToGrid(_lightGrid);

        var currentOne = grid.FindCoordinates(x => x == 1).Single();
        var currentTwo = grid.FindCoordinates(x => x == 2).Single();
        var currentThree = grid.FindCoordinates(x => x == 3).Single();
        
        TraceLine($"1 at {currentOne}");
        TraceLine($"2 at {currentTwo}");
        TraceLine($"3 at {currentThree}");

        var expectedOne = new Coordinate2D(47, 30);
        var expectedTwo = new Coordinate2D(29, 59);
        var expectedThree = new Coordinate2D(56, 35);
        
        // example
        // expectedOne = new Coordinate2D(11, 20);
        // expectedTwo = new Coordinate2D(10, 22);
        // expectedThree = new Coordinate2D(12, 20);

        var expectedXDistances = new List<long>
        {
            Math.Abs(expectedOne.X - expectedTwo.X),
            Math.Abs(expectedOne.X - expectedThree.X),
            Math.Abs(expectedTwo.X - expectedThree.X),
        };
        
        var expectedYDistances = new List<long>
        {
            Math.Abs(expectedOne.Y - expectedTwo.Y),
            Math.Abs(expectedOne.Y - expectedThree.Y),
            Math.Abs(expectedTwo.Y - expectedThree.Y),
        };
        
        
        var currentXDistances = new List<long>
        {
            Math.Abs(currentOne.X - currentTwo.X),
            Math.Abs(currentOne.X - currentThree.X),
            Math.Abs(currentTwo.X - currentThree.X),
        };
        
        var currentYDistances = new List<long>
        {
            Math.Abs(currentOne.Y - currentTwo.Y),
            Math.Abs(currentOne.Y - currentThree.Y),
            Math.Abs(currentTwo.Y - currentThree.Y),
        };
        
        var currentXDistanceString = string.Join(",", currentXDistances.OrderBy(x => x));
        var currentYDistanceString = string.Join(",", currentYDistances.OrderBy(x => x));
        var expectedXDistanceString = string.Join(",", expectedXDistances.OrderBy(x => x));
        var expectedYDistanceString = string.Join(",", expectedYDistances.OrderBy(x => x));

        List<Func<Coordinate2D, Coordinate2D>> actualToExpectedCoordinateMappers = new();

        if (currentXDistanceString == expectedYDistanceString)
        {
            TraceLine();
            TraceLine($"Swapping X & Y");
            Func<Coordinate2D, Coordinate2D> func = c => new Coordinate2D(c.Y, c.X);
            actualToExpectedCoordinateMappers.Add(func);

            currentOne = func(currentOne);
            currentTwo = func(currentTwo);
            currentThree = func(currentThree);
            
            TraceLine($"1 now at {currentOne}");
            TraceLine($"2 now at {currentTwo}");
            TraceLine($"3 now at {currentThree}");
        }
        
        if (currentOne.X != expectedOne.X)
        {
            TraceLine();
            TraceLine($"Offsetting X");
            var dX = expectedOne.X - currentOne.X;
            Func<Coordinate2D, Coordinate2D> func = c => new Coordinate2D(c.X + dX, c.Y);
            actualToExpectedCoordinateMappers.Add(func);

            currentOne = func(currentOne);
            currentTwo = func(currentTwo);
            currentThree = func(currentThree);
            
            TraceLine($"1 now at {currentOne}");
            TraceLine($"2 now at {currentTwo}");
            TraceLine($"3 now at {currentThree}");
        }
        
        if (currentTwo.X != expectedTwo.X)
        {
            TraceLine();
            TraceLine($"Inverting X");
            var flipAtX = expectedOne.X;
            Func<Coordinate2D, Coordinate2D> func = c => new Coordinate2D(((c.X - flipAtX) * -1) + flipAtX, c.Y);
            actualToExpectedCoordinateMappers.Add(func);

            currentOne = func(currentOne);
            currentTwo = func(currentTwo);
            currentThree = func(currentThree);
            
            TraceLine($"1 now at {currentOne}");
            TraceLine($"2 now at {currentTwo}");
            TraceLine($"3 now at {currentThree}");
        }
        
        
        if (currentOne.Y != expectedOne.Y)
        {
            TraceLine();
            TraceLine($"Offsetting Y");
            var dY = expectedOne.Y - currentOne.Y;
            Func<Coordinate2D, Coordinate2D> func = c => new Coordinate2D(c.X, c.Y + dY);
            actualToExpectedCoordinateMappers.Add(func);

            currentOne = func(currentOne);
            currentTwo = func(currentTwo);
            currentThree = func(currentThree);
            
            TraceLine($"1 now at {currentOne}");
            TraceLine($"2 now at {currentTwo}");
            TraceLine($"3 now at {currentThree}");
        }
        
        if (currentTwo.Y != expectedTwo.Y)
        {
            TraceLine();
            TraceLine($"Inverting Y");
            var flipAtY = expectedOne.Y;
            Func<Coordinate2D, Coordinate2D> func = c => new Coordinate2D(c.X, ((c.Y - flipAtY) * -1) + flipAtY);
            actualToExpectedCoordinateMappers.Add(func);

            currentOne = func(currentOne);
            currentTwo = func(currentTwo);
            currentThree = func(currentThree);
            
            TraceLine($"1 now at {currentOne}");
            TraceLine($"2 now at {currentTwo}");
            TraceLine($"3 now at {currentThree}");
        }

        var current2026 = grid.FindCoordinates(x => x == 2026).Single();
        var mapped2026 = current2026;
        foreach (var func in actualToExpectedCoordinateMappers)
        {
            mapped2026 = func(mapped2026);
        }
        
        return mapped2026.ToString();
    }

    private class LightGrid
    {
        private readonly Action<string> _traceLine;

        public LightGrid(Action<string> traceLine)
        {
            _traceLine = traceLine;
        }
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

        public bool IsBorder(int id)
        {
            return IsCorner(id) || IsEdge(id);
        }

        public List<int> GetNonBorderLights()
        {
            return _connections.Keys
                .Where(l => !IsCorner(l) && !IsEdge(l))
                .ToList();
        }
        
        public List<int> GetCornerLights()
        {
            return _connections.Keys
                .Where(IsCorner)
                .ToList();
        }
        
        public List<int> GetEdgeLights()
        {
            return _connections.Keys
                .Where(IsEdge)
                .ToList();
        }

        public LightGrid StripBorder()
        {
            var newGrid = new LightGrid(_traceLine);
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

        public static Grid2D<int> ToGrid(LightGrid originalLightGrid)
        {
            LightGrid parentGrid = null;
            var lightGrid = originalLightGrid;
            
            var edgeWalkVectors = new List<Vector2D>
            {
                new Vector2D(1, 0),
                new Vector2D(0, 1),
                new Vector2D(-1, 0),
                new Vector2D(0, -1),
            };
            
            var edgeLength = (lightGrid.GetEdgeLights().Count / 4) + 2;
            var grid = new Grid2D<int>(edgeLength, edgeLength);
            var written = new HashSet<int>();

            var anchorCorner = lightGrid.GetCornerLights().First();
            var anchorCoordinate = new Coordinate2D(0, 0);

            while (lightGrid.LightCount > 1)
            {
                var edgeWalkVectorIndex = 0;
            
                var last = anchorCorner;
                var lastPosition = anchorCoordinate;

                grid.Write(lastPosition, last);
                written.Add(last);
                lightGrid._traceLine($"Written {last} to {lastPosition}");
            
                while (true)
                {
                    var thisValue = 0;
                    var thisPosition = lastPosition.Add(edgeWalkVectors[edgeWalkVectorIndex]);
                    
                    var potentialValues = lightGrid._connections[last]
                        .Where(x => !written.Contains(x) && lightGrid.IsBorder(x))
                        .ToList();

                    if (potentialValues.Count == 0)
                    {
                        thisValue = 0;
                    }
                    else if (potentialValues.Count == 1)
                    {
                        thisValue = potentialValues.Single();
                    }
                    else
                    {
                        if (thisPosition.Y == 0)
                        {
                            thisValue = potentialValues.FirstOrDefault();
                        }
                        else
                        {
                            var aboveThis = thisPosition.Add(new Vector2D(0, -1));
                            var aboveValue = grid.Read(aboveThis);
                            var belowAboveValue = parentGrid._connections[aboveValue]
                                .Single(v => !written.Contains(v));
                            thisValue = potentialValues.Single(pv => pv == belowAboveValue);
                        }
                    }

                    if (thisValue == 0)
                    {
                        lightGrid._traceLine($"Border Complete");
                        var anchorCornerNeighbours = lightGrid._connections[anchorCorner];
                        var anchorCornerNeighbourNeighbours =
                            anchorCornerNeighbours.Select(acn => lightGrid._connections[acn])
                                .ToList();

                        var common = anchorCornerNeighbourNeighbours
                            .First()
                            .Where(x => x != anchorCorner)
                            .Single(x => anchorCornerNeighbourNeighbours.All(acnn => acnn.Contains(x)));
                        
                        anchorCorner = common;
                        anchorCoordinate = anchorCoordinate.Add(new Vector2D(1, 1));
                        parentGrid = lightGrid;
                        lightGrid = lightGrid.StripBorder();
                        lightGrid._traceLine($"Stripped Border");
                        break;
                    }

                    grid.Write(thisPosition, thisValue);
                    written.Add(thisValue);
                    lightGrid._traceLine($"Written {thisValue} to {thisPosition}");
                
                    if (lightGrid.IsCorner(thisValue))
                    {
                        edgeWalkVectorIndex += 1;
                        lightGrid._traceLine($"Turning a corner");
                    }
                
                    lastPosition = thisPosition;
                    last = thisValue;
                }
            }
            
            lightGrid._traceLine($"Last Grid");
            
            grid.Write(anchorCoordinate, anchorCorner);
            written.Add(anchorCorner);
            lightGrid._traceLine($"Written {anchorCorner} to {anchorCoordinate}");


            lightGrid._traceLine("Verifying");
            foreach (var coordinate in grid.AllCoordinates())
            {
                var value = grid.Read(coordinate);
                var expectedNeighbours = originalLightGrid._connections[value];
                var actualNeighbours = coordinate.Neighbours()
                    .Where(c => grid.IsInGrid(c))
                    .Select(c => grid.Read(c))
                    .ToList();
                
                var expectedString = string.Join(",", expectedNeighbours.OrderBy(x => x));
                var actualString = string.Join(",", actualNeighbours.OrderBy(x => x));

                if (actualString != expectedString)
                {
                    throw new Exception($"Grid error - expected neighbours {expectedString} for {value} but found {actualString}");
                }
            }
            return grid;
        }
    }
}