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


        public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
        {
            if (root == null) return null;

            // Nếu cả hai nút nhỏ hơn root, tiếp tục tìm ở cây con bên trái
            if (p.val < root.val && q.val < root.val)
                return LowestCommonAncestor(root.left, p, q);

            // Nếu cả hai nút lớn hơn root, tiếp tục tìm ở cây con bên phải
            if (p.val > root.val && q.val > root.val)
                return LowestCommonAncestor(root.right, p, q);

            // Nếu một nút ở bên trái và một nút ở bên phải, root chính là LCA
            return root;
        }


    }
}