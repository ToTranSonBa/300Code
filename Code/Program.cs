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
            string s = "()";
            Console.WriteLine(IsValid(s));
            Console.WriteLine(s);
            Console.ReadLine();
        }
        public static bool IsValid(string s)
        {
            int i = 0;
            Stack<char> stack = new Stack<char>();
            while (s.Length > i)
            {
                if (s[i] == '{' || s[i] == '(' || s[i] == '[')
                    stack.Push(s[i]);
                else if(stack.Count == 0)
                {
                    return false;
                }
                if (s[i] == '}')
                {
                    var character = stack.Pop();
                    if(character != '{')
                    {
                        return false;
                    }
                }
                if (s[i] == ')')
                {
                    var character = stack.Pop();
                    if (character != '(')
                    {
                        return false;
                    }
                }
                if (s[i] == ']')
                {
                    var character = stack.Pop();
                    if (character != '[')
                    {
                        return false;
                    }
                }
                i++;
            }
            if (stack.Count > 0)
                return false;
            return true;
        }
    }
}
