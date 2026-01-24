using System;
using System.Collections.Generic;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 1, 3, 2 };
            var result = newSolution.LongestValidParentheses("(()()");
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
            public int LongestValidParentheses(string s)
            {
                int maxLen = 0;

                // Stack lưu index
                Stack<int> stack = new Stack<int>();

                // Mốc trước vị trí bắt đầu hợp lệ
                // rất quan trọng
                stack.Push(-1);

                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '(')
                    {
                        // Gặp '(' → lưu index
                        stack.Push(i);
                    }
                    else // s[i] == ')'
                    {
                        // Pop '(' tương ứng
                        stack.Pop();

                        if (stack.Count == 0)
                        {
                            // Không còn '(' để match
                            // set mốc mới
                            stack.Push(i);
                        }
                        else
                        {
                            // Độ dài = i - index đỉnh stack
                            maxLen = Math.Max(maxLen, i - stack.Peek());
                        }
                    }
                }

                return maxLen;
            }

        }
    }
}