using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 4, 5, 6, 7, 8, 1, 2, 3 };
            var result = newSolution.Search(nums, 8);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result);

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
            public int Search(int[] nums, int target)
            {
                int left = 0;
                int right = nums.Length - 1;

                while (left <= right)
                {
                    int mid = left + (right - left) / 2;

                    // Tìm thấy luôn
                    if (nums[mid] == target)
                        return mid;

                    // NỬA TRÁI ĐANG SORT
                    if (nums[left] <= nums[mid])
                    {
                        // target nằm trong đoạn sorted này?
                        if (nums[left] <= target && target < nums[mid])
                        {
                            right = mid - 1; // bỏ nửa phải
                        }
                        else
                        {
                            left = mid + 1; // bỏ nửa trái
                        }
                    }
                    // NỬA PHẢI ĐANG SORT
                    else
                    {
                        // target nằm trong đoạn sorted này?
                        if (nums[mid] < target && target <= nums[right])
                        {
                            left = mid + 1; // bỏ nửa trái
                        }
                        else
                        {
                            right = mid - 1; // bỏ nửa phải
                        }
                    }
                }

                return -1;
            }

        }
    }
}