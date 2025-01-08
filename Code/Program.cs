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
            ListNode curNode = head;
            ListNode preNode = null;
            ListNode nextNode = null;

            while (curNode != null)
            {
                nextNode = curNode.next;
                curNode.next = preNode;
                preNode = curNode;
                curNode = nextNode;
            }

            return preNode;
        }

    }
}