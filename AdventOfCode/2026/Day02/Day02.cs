using AdventOfCode.Shared;

namespace AdventOfCode._2026.Day02;

public class Day02 : Day
{
    public Day02() : base(2026, 2, "Day02/input_2026_02.txt", "3883", "6367", false)
    {

    }

    private const string Waypoints = "roygbv";
    private char Waypoint(int position)
    {
        return Waypoints[position % Waypoints.Length];
    }
    
    public override string Part1()
    {
        var program = InputLines.Single();
        var result = GetDistance(program);
        return result.ToString();
    }

    private static string WaypointSortOrderString = Waypoints[0] + string.Join("", Waypoints.Skip(1).Reverse());
    
    public override string Part2()
    {
        var program = InputLines.Single();
        var sortedProgram = program.OrderBy(WaypointSortOrderString.IndexOf).ToList();
        program = string.Join("", sortedProgram);
        
        var result = GetDistance(program);
        return result.ToString();
    }

    private int GetDistance(string program)
    {
        var position = 0;

        foreach (var programStep in program)
        {
            position += 1;
            
            while (Waypoint(position) != programStep)
            {
                position += 1;
            }
        }
        
        return position;
    }
}