using System;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
        public class Solution
        {
            public int CalcScale(char c, char a1, char a2)
            {
                return (c == a1 || c == a2) ? -1 : 1;
            }
            public int RomanToInt(string s)
            {
                int result = 0;
                for (int i = 0; i < s.Length; i++)
                {
                    char nextChar = (i + 1) < s.Length ? s[i + 1] : '0';
                    switch (s[i])
                    {
                        case 'I':
                            result += 1 * CalcScale(nextChar, 'V', 'X'); break;
                        case 'V':
                            result += 5; break;
                        case 'X':
                            result += 10 * CalcScale(nextChar, 'L', 'C'); break;
                        case 'L':
                            result += 50; break;
                        case 'C':
                            result += 100 * CalcScale(nextChar, 'D', 'M'); break;
                        case 'D':
                            result += 500; break;
                        case 'M':
                            result += 1000; break;
                    }
                }
                return result;
            }
        }
    }
}