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
            public ListNode ReverseKGroup(ListNode head, int k)
            {
                ListNode prev = null;
                ListNode curr = head;
                ListNode newTail = head;
                ListNode headResult = null;
                while (curr != null)
                {
                    int i = 0;
                    while (newTail != null)
                    {
                        newTail = newTail.next;
                        i++;
                        if (i == k)
                            break;
                    }
                    if (i == k)
                    {
                        var (newHead, newTailReversed) = ReverseListK(curr, k);
                        if (prev != null)
                            prev.next = newHead;
                        prev = newTailReversed;
                        curr = newTail;
                        if (headResult == null)
                            headResult = newHead;
                    }
                    else
                    {
                        prev.next = curr;
                        break;
                    }
                }
                return headResult;
            }

            public (ListNode head, ListNode tail) ReverseListK(ListNode head, int k)
            {
                ListNode prev = new ListNode();
                ListNode curr = head;
                while (k > 0 && curr != null)
                {
                    ListNode nextTemp = curr.next;
                    curr.next = prev;
                    prev = curr;
                    curr = nextTemp;
                    k--;
                }
                return (prev, head);
            }
        }
    }
}