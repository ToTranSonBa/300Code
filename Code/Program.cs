using System;
using System.Collections.Generic;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            int[] nums = new int[] { -100, -98, -2, -1 };
            var result = newSolution.LetterCombinations("23");
            Console.WriteLine(result.ToArray());

        }

        //  Insert newInterval
        public class Solution
        {
            string[] letterCombi = new string[]
{
                    "", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"
            };
            public IList<string> LetterCombinations(string digits)
            {
                return Combinations(digits, 0);
            }

            public IList<string> Combinations(string digits, int next)
            {
                IList<string> result = new List<string>();
                if (next == digits.Length)
                {
                    result.Add("");
                    return result;
                }
                var nextCombi = Combinations(digits, next + 1);
                var letters = letterCombi[digits[next] - '0'];
                foreach (var letter in letters)
                {
                    foreach (var combi in nextCombi)
                    {
                        result.Add(letter + combi);
                    }
                }
                return result;
            }
        }
    }
}