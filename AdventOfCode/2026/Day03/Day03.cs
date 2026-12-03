using AdventOfCode.Shared;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day03;

public class Day03 : Day
{
    public Day03() : base(2026, 3, "Day03/input_2026_03.txt", "264", "", false)
    {

    }

    private Grid2D<bool> _map;
    public override void Initialise()
    {
        _map = Grid2D<bool>.CreateWithScreenCoordinates(
            InputLines,
            (coord, c) => c == '#'
            );
    }

    public override string Part1()
    {
        var squareCount = 0;
        foreach (var x in _map.XIndexes())
        {
            foreach (var y in _map.YIndexes())
            {
                var a = _map.Read(x, y);
                if (a)
                {
                    TraceLine($"{x},{y}");
                    var maxSize = Math.Min(_map.Width - x, _map.Height - y);
                    for (var size = 2; size <= maxSize; size++)
                    {
                        TraceLine($"size: {size}");
                        var b = _map.Read(x, y + size - 1);
                        var c = _map.Read(x + size - 1, y);
                        var d = _map.Read(x + size - 1, y + size - 1);

                        if (a && b && c && d)
                        {
                            TraceLine("square!");
                            squareCount += 1;
                        }
                    }
                }
            }
        }
        
        return squareCount.ToString();
    }
    
    public override string Part2()
    {
        return string.Empty;
    }
}