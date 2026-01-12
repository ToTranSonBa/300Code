using System;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var nums2 = -123;
            var result = newSolution.Reverse(nums2);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public int Reverse(int x)
            {
                bool isNegative = false;
                if (x < 0)
                {
                    isNegative = true;
                    x = x * -1;
                }
                //string strX = ;
                string reversedStrX = string.Concat(x.ToString().Reverse());

                int result = 0;
                bool isInt = int.TryParse(reversedStrX, out result);
                if (isInt)
                    return (!isNegative ? result : result * -1);
                return 0;
            }

        }

    }
}