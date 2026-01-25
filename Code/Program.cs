using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 5, 7, 7, 8, 8, 10 };
            var result = newSolution.CountAndSay(5);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result);

        }

        /**
         * Definition for singly-linked list.
         * public class ListNode {
         *     public int val;
         *     public ListNode next;
         *     public ListNode(int val=0, ListNode next=null) {
         *         this.val = val;
         *         this.next = next;
         *     }
         * }
         */
        public class Solution
        {
            public string CountAndSay(int n)
            {
                if (n == 1) return "1";
                string s = "1";
                int i = 2;
                while (i <= n)
                {
                    string newStr = "";
                    while (s.Length > 0)
                    {
                        int j = 1;
                        while (j < s.Length && s[0] == s[j]) { j++; }
                        newStr = string.Concat(newStr, j, s[0]);
                        s = s.Remove(0, j);
                    }
                    s = newStr;
                    i++;
                }
                return s;
            }
        }
    }
}