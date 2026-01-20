using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var result = newSolution.Divide(1000000000, 1);
            Console.WriteLine(result);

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
        public class Solution
        {
            public int Divide(int dividend, int divisor)
            {
                if (divisor == 1)
                    return dividend;
                if (divisor == -1)
                    return dividend == int.MinValue ? int.MaxValue : -dividend;

                long quotient = 0;
                bool sign = (dividend < 0) ^ (divisor < 0);
                long lDividend = dividend > 0 ? dividend : -(long)dividend;
                long lDivisor = divisor > 0 ? divisor : -(long)divisor;
                while (lDividend >= lDivisor)
                {
                    lDividend -= lDivisor;
                    quotient++;
                }
                if (!sign)
                {
                    return quotient > int.MaxValue ? int.MaxValue : (int)quotient;
                }
                else
                {
                    return -quotient < int.MinValue ? int.MaxValue : -(int)quotient;

                }
            }
        }
    }
}