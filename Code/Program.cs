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
                    int idx = 0;
                    while (idx < s.Length)
                    {
                        int j = idx + 1;
                        int count = 1;
                        while (j < s.Length && s[idx] == s[j]) { j++; count++; }
                        newStr = string.Concat(newStr, count, s[idx]);
                        idx = j;
                    }
                    s = newStr;
                    i++;
                }
                return s;
            }
        }
    }
}