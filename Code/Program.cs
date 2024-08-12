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
            int[] nums = { -1, 0, 3, 5, 9, 12 };
            int target = 9;
            int result = Search(nums, target);
            Console.WriteLine(result);
            Console.ReadLine();
        }

        static int Search(int[] nums, int target)
        {

            int cur_idx = nums.Count() / 2;
            int left = 0;
            int right = nums.Count() - 1;


            while (left <= right)
            {

                Console.WriteLine($"{left} {right}");

                if (target > nums[cur_idx])
                {

                    left = cur_idx + 1;

                }
                else if (target < nums[cur_idx])
                {

                    right = cur_idx - 1;

                }
                else
                {
                    return cur_idx;
                }

                cur_idx = (right + left) / 2;

            }

            return -1;

        }
    }
}