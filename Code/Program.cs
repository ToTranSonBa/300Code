using System;
using System.Collections.Generic;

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
            public bool ContainsDuplicate(int[] nums)
            {
                Dictionary<int, int> map = new Dictionary<int, int>();
                foreach (int i in nums)
                {
                    if (map.ContainsKey(i))
                        return true;
                    else
                        map[i] = 1;
                }
                return false;
            }
        }
    }
}