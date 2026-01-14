using System;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            int[] nums = new int[] { -100, -98, -2, -1 };
            var result = newSolution.ThreeSumClosest(nums, -101);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public int ThreeSumClosest(int[] nums, int target)
            {
                nums = nums.OrderBy(n => n).ToArray();
                int closest = nums[0] + nums[1] + nums[2];

                for (int i = 0; i < nums.Length - 2; i++)
                {
                    int left = i + 1;
                    int right = nums.Length - 1;
                    while (left < right)
                    {
                        int sum = nums[i] + nums[left] + nums[right];
                        if (Math.Abs(target - sum) < Math.Abs(target - closest))
                        {
                            closest = sum;
                        }
                        if (sum < target)
                        {
                            left++;
                        }
                        else if (sum > target)
                        {
                            right--;
                        }
                        else
                        {
                            return sum;
                        }
                    }
                }
                return closest;
            }

        }
    }
}