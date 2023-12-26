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
            int[] a = { 7, 1, 5, 3, 6, 4 };
            var b = MaxProfit(a);
            Console.WriteLine(b);
            Console.ReadLine();
        }
        public static int MaxProfit(int[] l)
        {
            int maxProfit = 0;
            int j = 1, i = 0;
            var length = l.Length;
            while(j < l.Count())
            {
                if (l[i] > l[j])
                {
                    i += 1;
                    if(i == j)
                    {
                        j++;
                    }
                }
                else
                {
                    int profit = l[j] - l[i];
                    if(profit > maxProfit)
                        maxProfit = profit;
                    j++;
                }
            }
            return maxProfit;
        }
    }
}
