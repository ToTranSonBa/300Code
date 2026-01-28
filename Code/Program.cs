using System;
using System.Text;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1 };
            int[] nums2 = new int[] { 4, 2, 0, 3, 2, 5 };
            Console.WriteLine("Test case 1");

            var result = newSolution.Trap(nums);
            //foreach (var word in nums)
            //    Console.WriteLine(word);
            Console.WriteLine(result);
            Console.WriteLine("Test case 2");

            result = newSolution.Trap(nums2);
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
            public string Multiply(string num1, string num2)
            {
                if (num1 == "0" || num2 == "0") return "0";

                int n = num1.Length;
                int m = num2.Length;
                int[] res = new int[n + m];

                for (int i = n - 1; i >= 0; i--)
                {
                    for (int j = m - 1; j >= 0; j--)
                    {
                        int mul = (num1[i] - '0') * (num2[j] - '0');
                        int sum = mul + res[i + j + 1];

                        res[i + j + 1] = sum % 10;
                        res[i + j] += sum / 10;
                    }
                }

                // build result string (skip leading zeros)
                var sb = new StringBuilder();
                foreach (int digit in res)
                {
                    if (sb.Length == 0 && digit == 0) continue;
                    sb.Append(digit);
                }

                return sb.ToString();
            }
        }

    }
}