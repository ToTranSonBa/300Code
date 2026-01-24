using System;
using System.Collections.Generic;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 5, 7, 7, 8, 8, 10 };
            var result = newSolution.SearchRange(nums, 8);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result.ToArray());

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
            public bool IsValidSudoku(char[][] board)
            {
                HashSet<char>[] rows = new HashSet<char>[9];
                HashSet<char>[] cols = new HashSet<char>[9];
                HashSet<char>[] boxes = new HashSet<char>[9];
                for (int i = 0; i < 9; i++)
                {
                    rows[i] = new HashSet<char>();
                    cols[i] = new HashSet<char>();
                    boxes[i] = new HashSet<char>();
                }
                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        char c = board[i][j];

                        if (c == '.')
                            continue;
                        int boxIdx = (i / 3) * 3 + (j / 3);
                        if (rows[i].Contains(c) || cols[i].Contains(c) || boxes[boxIdx].Contains(c))
                        {
                            return false;
                        }
                        rows[i].Add(c);
                        cols[i].Add(c);
                        boxes[boxIdx].Add(c);
                    }
                }
                return true;
            }
        }
    }
}