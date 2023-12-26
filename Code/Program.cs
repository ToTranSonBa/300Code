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
            string s = "Marge, let's \"[went].\" I await {news} telegram.";
            var b = IsPalindrome(s);
            Console.WriteLine(b);
            Console.ReadLine();
        }
        public void abc()
        {

        }
        public static bool IsNumberOrCharacter(char  c)
        {
            if (c >= 48 && c <= 57) return true;
            if(c >= 97 && c <= 122) return true;
            return false;
        }
        public static bool IsSymmetry(string s)
        {
            int i = 0, j = s.Length - 1;
            while(i < j)
            {
                if (s[i] != s[j])
                    return false;
                i++; j--;
            }
            return true;
        }
        public static bool IsPalindrome(string s)
        {
            s = s.ToLower();
            int i = 0;
            string a = "";
            while(i < s.Length)
            {
                if (IsNumberOrCharacter(s[i]))
                {
                    a += s[i];
                }
                i++;
            }
            return IsSymmetry(a);
        }
    }
}
