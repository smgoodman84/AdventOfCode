using AdventOfCode.Shared;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day03;

public class Day03 : Day
{
    public Day03() : base(2026, 3, "Day03/input_2026_03.txt", "264", "941", false)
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

    private bool IsSquare(long x, long y, int boundingBoxSize, int offset)
    {
        var coords = new List<Coordinate2D>
        {
            new Coordinate2D(x + offset, y),
            new Coordinate2D(x, y + boundingBoxSize - 1 - offset),
            new Coordinate2D(x + boundingBoxSize - 1, y + offset),
            new Coordinate2D(x + boundingBoxSize - 1 - offset, y + boundingBoxSize - 1),
        };

        return coords.All(IsTree);
    }

    private bool IsTree(Coordinate2D c)
    {
        return _map.IsInGrid(c) && _map.Read(c);
    }
    
    public override string Part1()
    {
        var squareCount = 0;
        var corners = _map.AllCoordinates().Where(_map.Read).ToList();
        
        foreach (var corner in corners)
        {
            var maxSize = Math.Min(_map.Width - corner.X, _map.Height - corner.Y);
            for (var size = 2; size <= maxSize; size++)
            {
                if (IsSquare(corner.X, corner.Y, size, 0))
                {
                    // TraceLine("square!");
                    squareCount += 1;
                }
            }
        }
        
        return squareCount.ToString();
    }
    
    public override string Part2()
    {
        var squareCount = 0;
        
        var corners = _map.AllCoordinates().Where(_map.Read).ToList();
        
        foreach (var corner in corners)
        {
            foreach (var corner2 in corners)
            {
                if (corner2.X > corner.X && corner2.Y >= corner.Y)
                {
                    var offset1 = corner2.X - corner.X;
                    var offset2 = corner2.Y - corner.Y;

                    var cX = corner.X - offset2;
                    var cY = corner.Y + offset1;
                    
                    var dX = corner2.X - offset2;
                    var dY = corner2.Y + offset1;

                    var cTree = IsTree(new Coordinate2D(cX, cY));
                    var dTree = IsTree(new Coordinate2D(dX, dY));
                    
                    TraceLine($"{corner} x {corner2} - {offset1} / {offset2} ({cX},{cY}) {cTree} ({dX},{dY}) {dTree}");
                    if (cTree && dTree)
                    {
                        squareCount += 1;
                    }
                }
            }
        }
        
        return squareCount.ToString();
    }
}