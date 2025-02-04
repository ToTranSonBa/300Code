using System;
using System.Text;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }

        public class Solution
        {
            public string LongestCommonPrefix(string[] strs)
            {
                StringBuilder result = new StringBuilder();
                if (strs == null || strs.Length == 0) return "";
                Array.Sort(strs);
                string first = strs[0];
                string last = strs[strs.Length - 1];
                for (int i = 0; i < first.Length; i++)
                {
                    if (first[i] == last[i])
                    {
                        result.Append(first[i]);
                    }
                    else
                    {
                        break;
                    }
                }
                return result.ToString();
            }
        }
    }
}