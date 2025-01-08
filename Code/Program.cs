using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
        public int LongestPalindrome(string s)
        {
            Dictionary<char, int> map = new Dictionary<char, int>();
            foreach (char c in s)
            {
                if (map.ContainsKey(c))
                {
                    map[c]++;
                }
                else
                {
                    map[c] = 1;
                }
            }
            if (map.Count == 1) return s.Length;
            int odds = map.Where(c => c.Value % 2 != 0).Count();
            int tmp;
            if (odds <= 1)
            {
                tmp = 0;
            }
            else
            {
                tmp = 1 - odds;
            }
            int result = s.Length + tmp;

            return result;
        }

    }
}