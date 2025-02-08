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

        //  Given an integer array nums where the elements are sorted in ascending order, convert it to a  height-balanced binary search tree.

        public class Solution
        {
            public TreeNode SortedArrayToBST(int[] nums)
            {
                return SortedArrayToBST(nums, 0, nums.Length - 1);
            }

            public TreeNode SortedArrayToBST(int[] nums, int left, int right)
            {
                if (left > right)
                {
                    return null;
                }
                int mid = left + (right - left) / 2;
                TreeNode node = new TreeNode(nums[mid]);
                node.left = SortedArrayToBST(nums, left, mid - 1);
                node.right = SortedArrayToBST(nums, mid + 1, right);
                return node;
            }
        }
    }
}