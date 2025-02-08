using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {

            uint n = 00000010100101000001111010011100;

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
            public uint reverseBits(uint n)
            {
                uint result = 0;
                for (int i = 0; i < 32; i++)
                {
                    result <<= 1;
                    result += n & 1;
                    n >>= 1;
                }
                return result;
            }
        }
    }
}