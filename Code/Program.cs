using System;
using System.Collections.Generic;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var result = newSolution.LengthOfLongestSubstring("abcabcbb");
            Console.WriteLine(result);

        }



        //  Insert newInterval
        public class Solution
        {
            public int LengthOfLongestSubstring(string s)
            {
                int left = 0;
                int right = 0;
                int maxLen = 0;
                List<char> chars = new List<char>();

                while (right < s.Length)
                {
                    //if (s[right] >= 'a' && s[right] <= 'z')

                    while (left < right && chars.Contains(s[right]))
                    {
                        chars.Remove(s[left]);
                        left++;
                    }
                    chars.Add(s[right]);
                    if (maxLen < chars.Count)
                    {
                        maxLen = chars.Count;
                    }
                    right++;
                }
                return maxLen;
            }
        }

    }
}