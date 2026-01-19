using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var result = newSolution.MergeKLists(null);
            Console.WriteLine(result.val);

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
        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
        }
        public class Solution
        {
            public ListNode MergeKLists(ListNode[] lists)
            {
                if (lists == null || lists.Length == 0) return null;
                return MergeList(lists, 0, lists.Length - 1, (0 + lists.Length - 1) / 2);
            }
            public ListNode MergeList(ListNode[] lists, int left, int right, int mid)
            {
                if (left >= right) return lists[left];
                var leftList = MergeList(lists, left, mid, (left + mid) / 2);
                var rightList = MergeList(lists, mid + 1, right, (mid + 1 + right) / 2);
                return MergeTwoLists(leftList, rightList);
            }
            public ListNode MergeTwoLists(ListNode l1, ListNode l2)
            {
                if (l1 == null) return l2;
                if (l2 == null) return l1;
                if (l1.val < l2.val)
                {
                    l1.next = MergeTwoLists(l1.next, l2);
                    return l1;
                }
                else
                {
                    l2.next = MergeTwoLists(l1, l2.next);
                    return l2;
                }
            }
        }
    }
}