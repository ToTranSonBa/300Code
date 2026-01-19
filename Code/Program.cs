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
            public ListNode SwapPairs(ListNode head)
            {
                if (head == null || head.next == null)
                {
                    return head;
                }
                ListNode newHead = head.next;
                ListNode current = head;
                ListNode prev = null;
                while (current != null && current.next != null)
                {
                    ListNode first = current;
                    ListNode second = current.next;
                    first.next = second.next;
                    second.next = first;
                    if (prev != null)
                    {
                        prev.next = second;
                    }
                    prev = first;
                    current = first.next;
                }
                return newHead;
            }
        }
    }
}