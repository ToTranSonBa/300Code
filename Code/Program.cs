using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1 };
            int[] nums2 = new int[] { 4, 2, 0, 3, 2, 5 };
            Console.WriteLine("Test case 1");

            var result = newSolution.Trap(nums);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result);
            Console.WriteLine("Test case 2");

            result = newSolution.Trap(nums2);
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
            public int Trap(int[] height)
            {
                int n = height.Length;
                int left = 0, right = n - 1;
                int leftMax = 0, rightMax = 0;
                int water = 0;

                while (left < right)
                {
                    if (height[left] < height[right])
                    {
                        leftMax = Math.Max(leftMax, height[left]);
                        water += leftMax - height[left];
                        left++;
                    }
                    else
                    {
                        rightMax = Math.Max(rightMax, height[right]);
                        water += rightMax - height[right];
                        right--;
                    }
                }

                return water;
            }
        }


    }
}