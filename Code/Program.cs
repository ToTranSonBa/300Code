using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            var str = "-91283472332";
            var result = newSolution.MyAtoi(str);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public int MaxArea(int[] height)
            {
                int maxArea = 0;
                int left = 0;
                int right = height.Length - 1;
                while (left < right)
                {
                    int currentHeight = Math.Min(height[left], height[right]);
                    int currentWidth = right - left;
                    int currentArea = currentHeight * currentWidth;
                    maxArea = Math.Max(maxArea, currentArea);
                    if (height[left] < height[right])
                    {
                        left++;
                    }
                    else
                    {
                        right--;
                    }
                }
                return maxArea;
            }

        }
    }
}