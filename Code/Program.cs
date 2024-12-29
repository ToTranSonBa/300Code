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
            public TreeNode(int x) { val = x; }
        }

        public bool IsBalanced(TreeNode root)
        {
            if (root == null) return true;

            int leftLevel = FindMaxLevel(root.left, 0);
            int rightLevel = FindMaxLevel(root.right, 0);

            if (Math.Abs(leftLevel - rightLevel) > 1)
                return false;
            else
                return IsBalanced(root.left) && IsBalanced(root.right);

        }

        public int FindMaxLevel(TreeNode root, int level)
        {
            if (root == null)
            {
                return level;
            }

            int leftLevel = FindMaxLevel(root.left, level + 1);

            int rightLevel = FindMaxLevel(root.right, level + 1);

            return leftLevel > rightLevel ? leftLevel : rightLevel;
        }

    }
}