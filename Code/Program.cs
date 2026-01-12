using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var newSolution = new Solution();
            string s = "PAYPALISHIRING";
            var nums2 = new int[] { 1 };
            var result = newSolution.Convert(s, 3);
            Console.WriteLine(result);

        }

        //  Insert newInterval
        public class Solution
        {
            public string Convert(string s, int numRows)
            {
                string result = "";
                if (numRows == 1)
                    return s;
                if (numRows < 1)
                    return "";
                for (int i = 0; i < numRows; i++)
                {
                    int column = 0;
                    while (true)
                    {
                        if (i == 0 || i == numRows - 1)
                        {
                            int index = i + column * (numRows - 1) * 2;
                            if (index < s.Length)
                            {
                                result += s[index];
                            }
                            else
                            {
                                break;
                            }
                        }
                        else
                        {
                            int index1 = i + 2 * column * (numRows - 1);
                            if (index1 < s.Length)
                            {
                                result += s[index1];
                            }
                            else
                            {
                                break;
                            }
                            int index2 = 2 * (column + 1) * (numRows - 1) - i;
                            if (index2 < s.Length)
                            {
                                result += s[index2];
                            }
                        }
                        if (column > s.Length / (2 * (numRows - 1)) + 1)
                            break;

                        column++;
                    }
                }
                return result;
            }

        }

    }
}