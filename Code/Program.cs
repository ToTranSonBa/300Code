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
            int[] nums = new int[] { 2, 3, 6, 7 };
            var result = newSolution.CombinationSum(nums, 7);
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
            public IList<IList<int>> CombinationSum(int[] candidates, int target)
            {
                Array.Sort(candidates);
                List<IList<int>> list = new List<IList<int>>();
                List<int> path = new List<int>();
                FindSum(candidates, target, 0, list, path);
                foreach (var lint in list)
                {
                    foreach (var item in lint)
                    {
                        Console.Write(item);
                    }
                    Console.WriteLine();
                }
                return list;
            }

            public void FindSum(int[] candidates, int target, int start, List<IList<int>> list, List<int> path)
            {
                if (target == 0)
                {
                    list.Add(new List<int>(path));
                    return;
                }
                int l = path.Count;

                for (int i = start; i < candidates.Length; i++)
                {
                    if (candidates[i] <= target)
                    {
                        path.Add(candidates[i]);
                        FindSum(candidates, target - candidates[i], i, list, path);
                        path.RemoveAt(l);
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
    }
}