using System;
using System.Collections.Generic;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
        // có thể thay thế dictionary thành 1 mảng int[26] lưu số ký tự của 26 ký tự trong bảng chữ cái
        public bool CanConstruct(string ransomNote, string magazine)
        {
            var container = new Dictionary<char, int>();
            foreach (char c in magazine)
            {
                if (!container.ContainsKey(c))
                {
                    container[c] = 1;
                }
                else
                {
                    container[c]++;
                }
            }
            foreach (char c in ransomNote)
            {
                if (!container.ContainsKey(c))
                {
                    return false;
                }
                else if (container[c] > 1)
                {
                    container[c]--;
                }
                else
                {
                    container.Remove(c);
                }
            }
            return true;
        }

    }
}