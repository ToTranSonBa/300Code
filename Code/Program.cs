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

        //  Given an integer array nums sorted in non-decreasing order, return an array of the squares of each number sorted in non-decreasing order.

        public class Solution
        {
            public int[] SortedSquares(int[] nums)
            {
                int length = nums.Length;
                if (nums[0] > 0)
                {
                    for (int k = 0; k < length; k++)
                    {
                        nums[k] = nums[k] * nums[k];
                    }
                    return nums;
                }

                if (nums[length - 1] < 0)
                {
                    int[] result1 = new int[length];
                    for (int k = length - 1; k >= 0; k--)
                    {
                        result1[length - 1 - k] = nums[k] * nums[k];
                    }
                    return result1;
                }

                int i = 0;
                while (nums[i] < 0)
                {
                    i++;
                }

                int j = i - 1;
                int[] result = new int[length];
                int index = 0;
                while (j >= 0 || i < length)
                {
                    if (j < 0)
                    {
                        result[index] = nums[i] * nums[i];
                        i++;
                        index++;
                        continue;
                    }
                    if (i >= length)
                    {
                        result[index] = nums[j] * nums[j];
                        j--;
                        index++;
                        continue;
                    }
                    if (nums[j] * nums[j] < nums[i] * nums[i])
                    {
                        result[index] = nums[j] * nums[j];
                        j--;
                    }
                    else
                    {
                        result[index] = nums[i] * nums[i];
                        i++;
                    }
                    index++;
                }
                return result;
            }
        }
    }
}