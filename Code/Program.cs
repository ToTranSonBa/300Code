using System;
using System.Collections.Generic;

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

        //  Insert newInterval

        public class Solution
        {
            public int[][] Insert(int[][] intervals, int[] newInterval)
            {
                if (intervals.Length == 0)
                {
                    return new int[][] { newInterval };
                }
                List<int[]> result = new List<int[]>();
                int i = 0;
                int[] mergedInterval = new int[2];
                mergedInterval[0] = newInterval[0];
                while (i < intervals.Length)
                {
                    if (newInterval[0] > intervals[i][1])
                    {
                        result.Add(intervals[i]);
                        i++;
                        continue;
                    }
                    if (newInterval[0] > intervals[i][0])
                    {
                        mergedInterval[0] = intervals[i][0];
                        break;
                    }
                    else
                    {
                        mergedInterval[0] = newInterval[0];
                        break;
                    }
                }
                mergedInterval[1] = newInterval[1];
                while (i < intervals.Length)
                {
                    if (intervals[i][0] > newInterval[1])
                    {
                        mergedInterval[1] = newInterval[1];
                        break;
                    }
                    if (intervals[i][1] > newInterval[1])
                    {
                        mergedInterval[1] = intervals[i][1];
                        i++;
                        break;
                    }
                    else
                    {
                        i++;
                    }
                }
                result.Add(mergedInterval);
                while (i < intervals.Length)
                {
                    result.Add(intervals[i]);
                    i++;
                }
                return result.ToArray();
            }
        }
    }
}