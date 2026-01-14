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
            var result = newSolution.FourSum();
            Console.WriteLine(result.ToArray());

        }

        //  Insert newInterval
        public class Solution
        {
            public IList<IList<int>> FourSum(int[] nums, int target)
            {

            }
        }
    }
}