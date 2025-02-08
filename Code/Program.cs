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

        //  Given the root of a binary tree, check whether it is a mirror of itself (i.e., symmetric around its center).

        public class Solution
        {
            public bool IsSymmetric(TreeNode root)
            {
                return IsSymmetric(root.left, root.right);
            }

            public bool IsSymmetric(TreeNode left, TreeNode right)
            {
                if (left == null && right == null)
                {
                    return true;
                }
                else if (left == null || right == null)
                {
                    return false;
                }
                else if (left.val != right.val)
                {
                    return false;
                }
                return IsSymmetric(left.right, right.left) && IsSymmetric(left.left, right.right);
            }
        }
    }
}