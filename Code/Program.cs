using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
        // có thể thay thế dictionary thành 1 mảng int[26] lưu số ký tự của 26 ký tự trong bảng chữ cái
        public int ClimbStairs(int n)
        {
            if (n <= 2) return n;
            int[] arr = new int[n + 1];
            arr[1] = 1;
            arr[2] = 2;
            for (int i = 3; i <= n; i++)
            {
                arr[i] = arr[i - 1] + arr[i - 2];
            }
            return arr[n];
        }

    }
}