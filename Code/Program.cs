using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListNode l1 = null;
            ListNode l2 = null;
            //List<int> li1 = new List<int> { 3, 4 };
            //List<int> li2 = new List<int> { 2, 4 };
            //var curNode1 = l1;
            //for (int i = 0; i < li1.Count(); i++)
            //{
            //    var nextNode = new ListNode(li1[i]);
            //    curNode1.next = nextNode;
            //    curNode1 = curNode1.next;
            //}
            //var curNode2 = l2;
            //for (int i = 0; i < li2.Count(); i++)
            //{
            //    var nextNode = new ListNode(li2[i]);
            //    curNode2.next = nextNode;
            //    curNode2 = curNode2.next;
            //}

            ListNode header = MergeTwoLists(l1, l2);
            while(header != null)
            {
                Console.WriteLine(header.val);
                header = header.next;
            }
            Console.ReadLine();
        }
        public static ListNode MergeTwoLists(ListNode list1, ListNode list2)
        {
            ListNode header;
            if (list1 == null && list2 == null) { return null; }
            else if (list1 == null)
            {
                return list2;
            }
            else if (list2 == null)
                return list1;
            if(list1.val < list2.val)
            {
                header = list1;
                list1 = list1.next;
            } 
            else
            {
                header = list2;
                list2 = list2.next;
            }
            var curNode = header;
            while (list1 != null || list2 != null)
            { 
                if(list1 == null)
                {
                    curNode.next = list2;
                    break;
                }
                if (list2 == null)
                {
                    curNode.next = list1;
                    break;
                }
                if (list1.val < list2.val)
                {
                    curNode.next = list1;
                    list1 = list1.next;
                }
                else
                {
                    curNode.next = list2;
                    list2 = list2.next;
                }
                curNode = curNode.next;
            }
            return header;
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

    }
}
