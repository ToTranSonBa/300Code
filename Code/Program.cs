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

        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int x)
            {
                val = x;
                next = null;
            }
        }

        public bool HasCycle(ListNode head)
        {
            // có thể tham khảo thuật toán Floyd’s Cycle Detection Algorithm
            if (head == null) return false;
            List<ListNode> list = new List<ListNode>();
            list.Add(head);
            var curNode = head.next;
            while (curNode != null)
            {
                if (list.Contains(curNode))
                {
                    return true;
                }
                list.Add(curNode);
                curNode = curNode.next;
            }
            return false;
        }

    }
}