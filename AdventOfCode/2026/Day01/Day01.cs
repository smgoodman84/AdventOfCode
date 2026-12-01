using AdventOfCode.Shared;

namespace AdventOfCode._2026.Day01;

public class Day01 : Day
{
    public Day01() : base(2026, 1, "Day01/input_2026_01.txt", "64195560", "294123312", false)
    {

    }

    public override string Part1()
    {
        var grouped = InputLines
            .GroupBy(l => l)
            .OrderByDescending(g => g.Count());

        var topThree = grouped.Take(3).Select(g => int.Parse(g.Key));
        var result = 1;
        foreach (var topItem in topThree)
        {
            result *= topItem;
        }

        return result.ToString();
    }

    public override string Part2()
    {
        var grouped = InputLines
            .GroupBy(l => l)
            .OrderBy(g => g.Count());

        var topThree = grouped.Take(3).Select(g => int.Parse(g.Key));
        var result = 1;
        foreach (var topItem in topThree)
        {
            result *= topItem;
        }

        return result.ToString();
    }
}