using AdventOfCode.Shared;
using AdventOfCode.Shared.Algorithms;
using AdventOfCode.Shared.Geometry;

namespace AdventOfCode._2026.Day05;

public class Day05 : Day
{
    public Day05() : base(2026, 5, "Day05/input_2026_05.txt", "17676", "40180768", false)
    {

    }

    private Dictionary<string, Func<int,int>> _commands = [];
    public override void Initialise()
    {
        _commands = InputLines
            .Single()
            .Split(" ")
            .Select(x => x.Replace("[", "").Replace("]", ""))
            .ToDictionary(x => x, GetCommandFunction);
    }

    private Func<int, int> GetCommandFunction(string command)
    {
        if (command == "bksp")
        {
            return Backspace;
        }
        
        if (command == "oct")
        {
            return Octal;
        }

        if (command.StartsWith("*"))
        {
            var multiplier = int.Parse(command.Substring(1));
            return x => Multiply(x, multiplier);
        }

        if (command.StartsWith("/"))
        {
            var denominator = int.Parse(command.Substring(1));
            return x => Divide(x, denominator);
        }

        if (command.Contains("->"))
        {
            var elements = command.Split("->");
            return x => Map(x, elements[0], elements[1]);
        }

        var appendValue = int.Parse(command);
        return x => Append(x, appendValue);
    }

    private int Append(int input, int append) => input * 10 + append;
    private int Backspace(int input) => input / 10;
    private int Multiply(int input, int multiplier) => input * multiplier;
    private int Divide(int input, int denominator) => input / denominator;

    private int Map(int input, string find, string replace)
    {
        var inputString = input.ToString();
        var mappedString = inputString.Replace(find, replace);
        return int.Parse(mappedString);
    }

    private int Octal(int input)
    {
        if (input == 0)
        {
            return 0;
        }
        
        List<int> digits = new List<int>();

        var current = input;
        while (current > 0)
        {
            var digit = current % 8;
            digits.Add(digit);
            current = current / 8;
        }

        digits.Reverse();
        
        var stringResult = string.Join("", digits.Select(d => d.ToString()));

        return int.Parse(stringResult);
    }

    private int Calculate(List<string> commands)
    {
        var result = 0;
        
        foreach (var command in commands)
        {
            result = _commands[command](result);
        }

        return result;
    }

    private List<List<string>> KeyPermutations(List<string> keys, int maxKeyPresses)
    {
        return Enumerable.Range(0, maxKeyPresses + 1)
            .SelectMany(kp => KeyPermutations2(keys, kp))
            .ToList();
    }
    
    private IEnumerable<List<string>> KeyPermutations2(List<string> keys, int keyPresses)
    {
        if (keyPresses == 0)
        {
            yield return new List<string>();
            yield break;
        }
        
        foreach (var key in keys)
        {
            foreach (var variation in KeyPermutations2(keys, keyPresses - 1))
            {
                yield return new[] { key }.Concat(variation).ToList();
            }
        }
    }

    public override string Part1()
    {
        var commandStrings = _commands.Keys.ToList();
        /*
        var subsets = Permutations.GetSubsets(commandStrings);

        var allPermutations = subsets
            .SelectMany(s => Permutations.GetPermutations(s.ToList()));
        */

        var allPermutations = KeyPermutations(commandStrings, 3);
        Dictionary<int, string> results = new Dictionary<int, string>();
        foreach (var permutation in allPermutations)
        {
            var commands = permutation.ToList();
            var commandString = string.Join(", ", commands);
            
            var commandResult = Calculate(commands);
            results[commandResult] = commandString;
            
            // TraceLine($"{commandString} = {commandResult}");
        }

        var final = 0;
        foreach (var result in results.OrderBy(x => x.Key))
        {
            // TraceLine($"{result.Key} FROM {result.Value}");
            final += result.Key;
        }
        return final.ToString();
    }
    
    public override string Part2()
    {
        var overflowAt = 10000;
        
        var reachableMap = Enumerable.Range(0, overflowAt)
            .ToDictionary(
                x => x,
                x => (ReachedFrom)null
            );

        reachableMap[0] = new ReachedFrom
        {
            PreviousValue = 0,
            Key = "noop"
        };

        List<int> newValues = new List<int>();
        newValues.Add(0);
        while (newValues.Any())
        {
            List<int> newNewValues = new List<int>();
            foreach (var newValue in newValues)
            {
                foreach (var command in _commands.Keys)
                {
                    var produced = _commands[command](newValue);
                    if (produced >= overflowAt)
                    {
                        produced = newValue;
                    }
                    
                    if (reachableMap[produced] == null)
                    {
                        newNewValues.Add(produced);
                        reachableMap[produced] = new ReachedFrom
                        {
                            PreviousValue = newValue,
                            Key = command
                        };
                        
                        TraceLine($"{produced} reached from {newValue} {command}");
                    }
                }
            }

            newValues = newNewValues;
        }

        var result = reachableMap.Keys
            .Where(k => reachableMap[k] != null)
            .Sum();
        
        return result.ToString();
    }

    private class ReachedFrom
    {
        public int PreviousValue { get; set; }
        public string Key { get; set; }
    }
}