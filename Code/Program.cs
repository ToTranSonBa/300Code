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
        }

        public class Diameter
        {
            public int height;
            public int diameter;
        }
        public int DiameterOfBinaryTree(TreeNode root)
        {
            return Reslove(root, 0).diameter;
        }

        public Diameter Reslove(TreeNode root, int height)
        {
            if (root == null)
                return new Diameter() { diameter = 0, height = height };

            var left = Reslove(root.left, height + 1);

            var right = Reslove(root.right, height + 1);

            int returnHeight = Math.Max(left.height, right.height);
            int newDiameter = Math.Max(left.diameter, right.diameter);
            int returnDiameter = Math.Max(left.height + right.height - 2 * (height + 1), newDiameter);
            return new Diameter() { height = returnHeight, diameter = returnDiameter };

        }

    }
}