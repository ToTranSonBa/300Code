using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;

namespace Code
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.ReadLine();
        }
        public int MajorityElement(int[] nums)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            foreach (int num in nums) {
                if (!map.ContainsKey(num)) map[num] = 0;
                else map[num] = 1;
            }
            int length = nums.Length;
            foreach (var i in map) { 
                if(i.Value >= length / 2) return i.Key;
            }
            return 0;
        }

    }
}