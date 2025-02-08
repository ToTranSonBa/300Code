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

        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        //  Given an array nums containing n distinct numbers in the range [0, n], return the only number in the range that is missing from the array.

        public class Solution
        {
            public int MissingNumber(int[] nums)
            {
                bool[] num = new bool[nums.Length + 1];
                for (int i = 0; i <= nums.Length; i++)
                {
                    if (i == nums.Length)
                    {
                        break;
                    }
                    num[nums[i]] = true;
                }
                for (int i = 0; i <= num.Length; i++)
                {
                    if (!num[i])
                    {
                        return i;
                    }
                }
                return -1;
            }
        }
    }
}