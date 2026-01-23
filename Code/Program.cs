using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string[] words = new string[] { "c", "b", "a", "c", "a", "a", "a", "b", "c" };
            int[] nums = new int[] { 1, 3, 2 };
            newSolution.NextPermutation(nums);
            foreach (var word in nums)
                Console.WriteLine(word);
            //Console.WriteLine(nums);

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
            public void NextPermutation(int[] nums)
            {
                int n = nums.Length;

                // 1️⃣ Tìm pivot: vị trí i sao cho nums[i] < nums[i+1]
                int i = n - 2;
                while (i >= 0 && nums[i] >= nums[i + 1])
                    i--;

                // Nếu tìm được pivot
                if (i >= 0)
                {
                    // 2️⃣ Tìm phần tử nhỏ nhất > nums[i] ở bên phải
                    int j = n - 1;
                    while (nums[j] <= nums[i])
                        j--;

                    // 3️⃣ Swap pivot với phần tử vừa tìm
                    Swap(nums, i, j);
                }

                // 4️⃣ Reverse phần đuôi để có hoán vị nhỏ nhất
                Reverse(nums, i + 1, n - 1);
            }

            // Hoán đổi 2 phần tử
            void Swap(int[] nums, int i, int j)
            {
                int tmp = nums[i];
                nums[i] = nums[j];
                nums[j] = tmp;
            }

            // Đảo ngược mảng từ l đến r
            void Reverse(int[] nums, int l, int r)
            {
                while (l < r)
                {
                    Swap(nums, l, r);
                    l++;
                    r--;
                }
            }

        }
    }
}