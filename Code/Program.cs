using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }

        //public class ListNode
        //{
        //    public int val;
        //    public ListNode next;
        //    public ListNode(int val = 0, ListNode next = null)
        //    {
        //        this.val = val;
        //        this.next = next;
        //    }
        //}

        //  Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.
        //  Note that you must do this in-place without making a copy of the array.
        public class Solution
        {
            public void MoveZeroes(int[] nums)
            {
                int zeroCount = 0;
                for (int i = 0; i < nums.Length; i++)
                {
                    if (nums[i] == 0)
                    {
                        zeroCount++;
                    }
                    else
                    {
                        nums[i - zeroCount] = nums[i];
                    }
                }
                for (int i = nums.Length - zeroCount; i < nums.Length; i++)
                {
                    nums[i] = 0;
                }
            }
        }
    }
}