using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var nums1 = new int[] { };
            var nums2 = new int[] { 1 };
            var result = newSolution.FindMedianSortedArrays(nums1, nums2);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public double FindMedianSortedArrays(int[] nums1, int[] nums2)
            {
                int L1 = 0, L2 = 0;
                int R1 = nums1.Length - 1, R2 = nums2.Length - 1;
                //Console.WriteLine($"L1: {nums1[L1]}, R1: {nums1[R1]}, L2: {nums2[L2]}, R2: {nums2[R2]}");
                int left = 0, right = 0;
                while (L1 <= R1 || L2 <= R2)
                {
                    Console.WriteLine($"Left: {left}, Right: {right}");
                    if (L1 > R1 && L2 > R2)
                        break;

                    if (L1 > R1 || nums1.Length == 0)
                    {
                        left = nums2[L2];
                        right = nums2[R2];
                        L2++;
                        R2--;
                        continue;
                    }
                    if (L2 > R2 || nums2.Length == 0)
                    {
                        left = nums1[L1];
                        right = nums1[R1];
                        L1++;
                        R1--;
                        continue;
                    }
                    if (nums1[L1] <= nums2[L2])
                    {
                        left = nums1[L1];
                        L1++;
                    }
                    else
                    {
                        left = nums2[L2];
                        L2++;
                    }
                    if (nums1[R1] >= nums2[R2])
                    {
                        right = nums1[R1];
                        R1--;
                    }
                    else
                    {
                        right = nums2[R2];
                        R2--;
                    }
                    //Console.WriteLine($"L1: {nums1[L1]}, R1: {nums1[R1]}, L2: {nums2[L2]}, R2: {nums2[R2]}");

                }
                //Console.WriteLine($"Final L1: {nums1[L1]}, Final L2: {nums2[L2]}");
                if ((nums1.Length + nums2.Length) % 2 == 1)
                {
                    return left;
                }
                else
                    return ((double)left + (double)right) / 2;
            }
        }

    }
}