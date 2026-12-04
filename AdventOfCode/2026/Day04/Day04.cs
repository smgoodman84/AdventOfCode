using AdventOfCode.Shared;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day04;

public class Day04 : Day
{
    public Day04() : base(2026, 4, "Day04/input_2026_04.txt", "7984", "1999", false)
    {

    }

    private string GetInstruction(string input)
    {
        for (var repeatLength = 1; repeatLength <= input.Length; repeatLength += 1)
        {
            var instructions = Enumerable.Range(0, repeatLength).Select(x => '?').ToArray();
            var failed = false;

            for (var i = 0; i < input.Length; i++)
            {
                var c = input[i];
                if (c == '?')
                {
                    continue;
                }

                var instructionIndex = i % repeatLength;
                var currentInstruction = instructions[instructionIndex];
                if (currentInstruction == '?')
                {
                    instructions[instructionIndex] = c;
                    continue;
                }

                if (currentInstruction != c)
                {
                    failed = true;
                    break;
                }
            }

            if (!failed)
            {
                return string.Join("", instructions);
            }
        }

        throw new Exception("Unexpected");
    }
    
    public override string Part1()
    {
        var instructions = InputLines
            .Select(GetInstruction)
            .ToList();

        foreach (var instruction in instructions)
        {
            TraceLine(instruction);
        }
        
        var result = instructions.Sum(x => x.Length);

        return result.ToString();
    }
    
    public override string Part2()
    {
        var input = string.Join("", InputLines);
        
        var instruction = GetInstruction(input);
        TraceLine(instruction);
        
        return instruction.Length.ToString();
    }
}