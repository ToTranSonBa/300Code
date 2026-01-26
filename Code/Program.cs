using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 1, 2, 0 };
            var result = newSolution.FirstMissingPositive(nums);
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
            public int FirstMissingPositive(int[] nums)
            {
                int n = nums.Length;

                // Bước 1: đưa số về đúng vị trí
                for (int i = 0; i < n; i++)
                {
                    while (
                        nums[i] >= 1 &&
                        nums[i] <= n &&
                        nums[nums[i] - 1] != nums[i]
                    )
                    {
                        Swap(nums, i, nums[i] - 1);
                    }
                }

                // Bước 2: tìm số đầu tiên sai vị trí
                for (int i = 0; i < n; i++)
                {
                    if (nums[i] != i + 1)
                        return i + 1;
                }

                return n + 1;
            }

            private void Swap(int[] nums, int i, int j)
            {
                int temp = nums[i];
                nums[i] = nums[j];
                nums[j] = temp;
            }
        }

    }
}