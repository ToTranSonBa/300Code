using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }

        public bool isBadVersion(int n)
        {
            return false;
        }

        public int FirstBadVersion(int n)
        {
            int left = 0;
            int right = n;
            int bad = 0; ;
            while (left < right)
            {
                int mid = left + (right - left) / 2;
                if (isBadVersion(mid))
                {
                    bad = mid;
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            return bad;
        }


    }
}