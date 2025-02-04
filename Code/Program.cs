using System;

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
            public int HammingWeight(int n)
            {
                int result = 0;
                while (n > 0)
                {
                    if (n % 2 == 1) { result++; }
                    n /= 2;
                }
                return result;
            }

            public int HammingWeight2(int n)
            {
                int result = 0;
                while (n != 0)
                {
                    n &= (n - 1);
                    result++;
                }
                return result;
            }
        }
    }
}