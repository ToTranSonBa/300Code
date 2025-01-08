using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;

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

        public ListNode ReverseList(ListNode head)
        {
            ListNode curNode = head.next;
            if (curNode == null) return head;
            ListNode preNode = head;
            preNode.next = null;
            ListNode nextNode = curNode.next;
            curNode.next = preNode;

            while (nextNode != null)
            {
                preNode = curNode;
                curNode = nextNode;
                nextNode = nextNode.next;

                curNode.next = preNode;
            }

            return curNode;
        }

    }
}