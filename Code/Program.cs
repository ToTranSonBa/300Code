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

        //  An integer is a palindrome when it reads the same forward and backward. and false otherwise.

        public class Solution
        {
            public bool IsPalindrome(int x)
            {
                string s = x.ToString();
                int i = 0;
                int j = s.Length - 1;
                while (i < j)
                {
                    if (s[i] != s[j])
                    {
                        return false;
                    }
                    i++;
                    j--;
                }
                return true;
            }
        }
    }
}