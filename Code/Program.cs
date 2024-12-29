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
            int[] nums = { -1, 0, 3, 5, 9, 12 };
            int target = 9;

            Console.ReadLine();
        }

        public int[][] FloodFill(int[][] image, int sr, int sc, int color)
        {
            int rowLength = image.Length;
            int colLength = image[0].Length;
            int newColor = color;
            int oldColor = image[sr][sc];
            if (oldColor == newColor)
            {
                return image;
            }
            var map = new Queue<(int Row, int Col)>();
            map.Enqueue((sr, sc));

            var shifts = new List<(int, int)>() { (-1, 0), (0, -1), (1, 0), (0, 1) }; 

            while (map.Count > 0)
            {
                var pixel = map.Dequeue();
                image[pixel.Row][pixel.Col] = newColor;

                foreach(var p in shifts)
                {
                    int r = pixel.Row + p.Item1;
                    int c = pixel.Col + p.Item2;
                    if (r >= 0 && r < rowLength && c < colLength && c >= 0 && image[r][c] == oldColor)
                    {
                        map.Enqueue((r, c));
                    }    
                }
            }
            return image;
        }

    }
}