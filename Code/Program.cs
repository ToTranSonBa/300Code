using System;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 5, 7, 7, 8, 8, 10 };
            var result = newSolution.SearchRange(nums, 8);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result.ToArray());

        }

        /**
         * Definition for singly-linked list.
         * public class ListNode {
         *     public int val;
         *     public ListNode next;
         *     public ListNode(int val=0, ListNode next=null) {
         *         this.val = val;
         *         this.next = next;
         *     }
         * }
         */
        public class Solution
        {
            public int[] SearchRange(int[] nums, int target)
            {
                int left = 0;
                int right = nums.Length - 1;
                int indexOfTaget = -1;
                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    if (target == nums[mid])
                    {
                        indexOfTaget = mid;
                        break;
                    }
                    if (nums[mid] < target)
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                }
                if (indexOfTaget < 0)
                    return new int[] { -1, -1 };

                left = indexOfTaget;
                while (left > 0 && nums[left - 1] == nums[left]) left--;
                right = indexOfTaget;
                while (right < nums.Length - 1 && nums[right] == nums[right + 1]) right++;
                return new int[] { left, right };

            }
        }
    }
}