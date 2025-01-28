using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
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
            public int MaxDepth(TreeNode root)
            {
                return GetMaxHeight(root, 1);

            }
            public int GetMaxHeight(TreeNode root, int height)
            {
                if (root == null) return height;
                return Math.Max(GetMaxHeight(root.left, height + 1), GetMaxHeight(root.right, height + 1));
            }
        }
    }
}