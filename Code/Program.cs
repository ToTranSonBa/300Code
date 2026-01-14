using System;
using System.Collections.Generic;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var str = "-91283472332";
            var result = newSolution.MyAtoi(str);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public string s;
            public string p;
            public Dictionary<(int, int), bool> memo = new Dictionary<(int, int), bool>();
            public bool IsMatch(string s, string p)
            {
                this.s = s;
                this.p = p;
                memo = new Dictionary<(int, int), bool>();

                return Dp(0, 0);
            }

            public bool Dp(int i, int j)
            {
                if (memo.ContainsKey((i, j)))
                {
                    return memo[(i, j)];
                }
                if (j == p.Length)
                {
                    return i == s.Length;
                }
                bool firstMatch = (i < s.Length && (s[i] == p[j] || p[j] == '.'));
                bool result;
                if (j + 1 < p.Length && p[j + 1] == '*')
                {
                    result = (Dp(i, j + 2) || (firstMatch && Dp(i + 1, j)));
                }
                else
                {
                    result = firstMatch && Dp(i + 1, j + 1);
                }
                memo[(i, j)] = result;
                return result;
            }

        }
    }
}