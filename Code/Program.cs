using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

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
        public TreeNode InvertTree(TreeNode root)
        {
            if(root == null) return null;
            var left = root.left;
            var right = root.right;
            root.left = right;
            root.right = left;
            InvertTree(root.right);
            InvertTree(root.left);
            return root;
        }

    }
}
