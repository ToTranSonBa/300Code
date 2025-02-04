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
            public int[] CountBits(int n)
            {
                int[] result = new int[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    result[i] = CountBit1(i);
                }
                return result;
            }
            public int CountBit1(int n)
            {
                int bit1 = 0;
                while (n > 0)
                {
                    if (n % 2 == 1) bit1++;
                    n /= 2;
                }
                return bit1;
            }
        }
    }
}