using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Shared.Algorithms;

public class Permutations
{
	public static IEnumerable<IEnumerable<T>> GetPermutations<T>(List<T> elements)
	{
		if (elements.Count == 0)
		{
			yield return new T[] { };
			yield break;
		}
		
		if (elements.Count == 1)
		{
			yield return elements;
			yield break;
		}
		
		foreach (var element in elements)
		{
			var otherElements = elements.Where(e => !e.Equals(element)).ToList();
			
			foreach (var permutationsOfOthers in GetPermutations(otherElements))
			{
				yield return new[] { element }.Concat(permutationsOfOthers);
			}
		}
	}
	
	public static IEnumerable<IEnumerable<T>> GetSubsets<T>(List<T> elements)
	{
		yield return elements;
		
		foreach (var element in elements)
		{
			var otherElements = elements.Where(e => !e.Equals(element)).ToList();

			yield return otherElements;
			foreach (var subset in GetSubsets(otherElements))
			{
				yield return subset;
			}
		}
	}
}