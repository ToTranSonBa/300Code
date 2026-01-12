using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string s = "babad";
            var nums2 = new int[] { 1 };
            var result = newSolution.LongestPalindrome(s);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public string LongestPalindrome(string s)
            {
                string result = "";
                int maxLength = 0;
                string oddstring = "";
                string evenstring = "";
                for (int i = 0; i < s.Length; i++)
                {
                    oddstring = ExtendAroundCenter(s, i, i);
                    evenstring = ExtendAroundCenter(s, i, i + 1);
                    if (oddstring.Length > maxLength)
                    {
                        maxLength = oddstring.Length;
                        result = oddstring;
                    }
                    if (evenstring.Length > maxLength)
                    {
                        maxLength = evenstring.Length;
                        result = evenstring;
                    }
                }
                return result;
            }

            public string ExtendAroundCenter(string s, int left, int right)
            {
                while (left >= 0 && right < s.Length && s[left] == s[right])
                {
                    left--;
                    right++;
                }
                return s.Substring(left + 1, right - left - 1);
            }

        }

    }
}