using System;
using System.Collections;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }

        /**
         * Your MyQueue object will be instantiated and called as such:
         * MyQueue obj = new MyQueue();
         * obj.Push(x);
         * int param_2 = obj.Pop();
         * int param_3 = obj.Peek();
         * bool param_4 = obj.Empty();
         */


        public class MyQueue
        {
            private Stack _stack_1;
            private Stack _stack_2;
            public MyQueue()
            {
                _stack_1 = new Stack();
                _stack_2 = new Stack();
            }

            public void Push(int x)
            {
                for (int i = 0, n = _stack_1.Count; i < n; i++)
                {
                    _stack_2.Push(_stack_1.Pop());
                }
                _stack_1.Push(x);
                for (int i = 0, n = _stack_2.Count; i < n; i++)
                {
                    _stack_1.Push(_stack_2.Pop());
                }

            }
            public int Pop()
            {
                return (int)_stack_1.Pop();
            }

            public int Peek()
            {
                return (int)_stack_1.Peek();
            }

            public bool Empty()
            {
                return _stack_1.Count == 0;
            }
        }

    }
}