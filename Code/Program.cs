using System;
using System.Linq;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            int[] nums = new int[] { -496, -487, -446, -421, -420, -411, -409, -400, -374, -353, -322, -317, -293, -290, -289, -279, -278, -260, -258, -257, -253, -247, -226, -198, -192, -182, -178, -174, -170, -163, -150, -145, -140, -115, -69, -58, -50, -40, -21, -16, -13, 5, 5, 39, 39, 43, 45, 83, 83, 94, 106, 107, 117, 143, 166, 174, 178, 185, 185, 210, 228, 231, 239, 246, 247, 262, 300, 338, 340, 342, 344, 352, 353, 359, 362, 363, 372, 375, 395, 400, 412, 414, 420, 429, 430, 431, 440, 441, 486 };
            var result = newSolution.FourSum(nums, -2468);
            Console.WriteLine(result.Count());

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
            public ListNode RemoveNthFromEnd(ListNode head, int n)
            {
                int i = 0;
                int countNode = 0;
                ListNode cur = head;
                while (cur != null)
                {
                    cur = cur.next;
                    countNode++;
                }
                Console.WriteLine(countNode);
                cur = head;
                ListNode pre = null;
                i = 0;
                while (cur != null)
                {
                    if (i >= countNode - n)
                    {
                        if (pre == null)
                        {
                            head = head.next;
                            break;
                        }
                        pre.next = cur.next;
                        break;
                    }
                    pre = cur;
                    cur = cur.next;
                    i++;
                    Console.WriteLine(countNode - n + 1);
                    Console.WriteLine(i);
                }
                return head;
            }
        }
    }
}