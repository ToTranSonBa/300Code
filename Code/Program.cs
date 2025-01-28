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
        public ListNode MiddleNode(ListNode head)
        {
            ListNode nodeOneStep = head;
            ListNode nodeTwoStep = head;
            while (true)
            {
                if (nodeTwoStep.next == null) return nodeOneStep;
                if (nodeTwoStep.next.next == null) return nodeOneStep.next;
                nodeOneStep = nodeOneStep.next;
                nodeTwoStep = nodeTwoStep.next.next;
            }
        }
    }
}