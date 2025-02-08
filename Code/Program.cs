using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }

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
            public bool IsPalindrome(ListNode head)
            {
                if (head == null && head.next == null)
                {
                    return true;
                }

                ListNode oneStep = head;
                ListNode twoStep = head;
                while (twoStep != null && twoStep.next != null)
                {
                    oneStep = oneStep.next;
                    twoStep = twoStep.next.next;
                }

                ListNode reverseList = ReverseLinkedList(oneStep);

                while (reverseList != null && head != null)
                {
                    if (head.val != reverseList.val)
                    {
                        return false;
                    }
                    head = head.next;
                    reverseList = reverseList.next;
                }
                return true;
            }

            public ListNode ReverseLinkedList(ListNode head)
            {
                ListNode prev = null;
                ListNode current = head;
                while (current != null)
                {
                    ListNode next = current.next;
                    current.next = prev;
                    prev = current;
                    current = next;
                }
                return prev;
            }
        }
    }
}