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
            public int MyAtoi(string s)
            {
                int sign = 0;
                string integer = "";
                s = s.Trim();
                for (int i = 0; i < s.Length; i++)
                {

                    if (s[i] == '+' && integer.Length == 0 && sign == 0)
                    {
                        sign = 1;
                    }
                    else if (s[i] == '-' && integer.Length == 0 && sign == 0)
                    {
                        sign = -1;
                    }
                    else if (integer.Length == 0 && s[i] == '0' && sign != 0)
                    {
                        continue;
                    }
                    else if (s[i] <= '9' && s[i] >= '0')
                    {
                        integer += s[i];
                    }
                    else
                    {
                        break;
                    }
                }
                if (integer.Length == 0)
                    return 0;
                long result = 0;
                if (sign == 0)
                    sign = 1;
                Console.WriteLine($"sign: {sign}, integer: {integer}");

                bool isInt = long.TryParse(integer, out result);

                if (!isInt)
                {
                    if (sign == 1)
                        return int.MaxValue;
                    else
                        return int.MinValue;
                }

                if (sign * result > int.MaxValue)
                    return int.MaxValue;
                else if (sign * result < int.MinValue)
                    return int.MinValue;
                else
                    return (int)(sign * result);

            }

        }
    }
}