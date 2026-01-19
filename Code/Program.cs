using System;
using System.Collections.Generic;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var result = newSolution.GenerateParenthesis(3);
            //Console.WriteLine(result.ToArray());
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }

        public class Solution
        {
            public IList<string> GenerateParenthesis(int n)
            {
                if (n <= 0)
                {
                    return new List<string>();
                }
                var result = new List<string>();
                GenerateParenthesisHelper(result, "", n, n);
                return result.ToArray();
            }
            private void GenerateParenthesisHelper(IList<string> result, string current, int open, int close)
            {
                if (open == 0 && close == 0)
                {
                    result.Add(current);
                    return;
                }
                if (open > 0)
                {
                    GenerateParenthesisHelper(result, current + "(", open - 1, close);
                }
                if (close > open)
                {
                    GenerateParenthesisHelper(result, current + ")", open, close - 1);
                }
            }
        }
    }
}