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

        //  Reverse bits of a given 32 bits unsigned integer.

        public class Solution
        {
            private bool IsSameTree(TreeNode p, TreeNode q)
            {
                if (p == null && q == null)
                {
                    return true;
                }
                if (p == null || q == null)
                {
                    return false;
                }
                if (p.val != q.val)
                {
                    return false;
                }
                return IsSameTree(p.left, q.left) && IsSameTree(p.right, q.right);
            }

            private bool Helper(TreeNode p, TreeNode q)
            {
                if (p == null)
                {
                    return false;
                }
                if (IsSameTree(p, q))
                {
                    return true;
                }
                return Helper(p.left, q) || Helper(p.right, q);
            }

            public bool IsSubtree(TreeNode root, TreeNode subRoot)
            {
                return Helper(root, subRoot);
            }
        }
    }
}