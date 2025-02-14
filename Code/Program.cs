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

        //public class ListNode
        //{
        //    public int val;
        //    public ListNode next;
        //    public ListNode(int val = 0, ListNode next = null)
        //    {
        //        this.val = val;
        //        this.next = next;
        //    }
        //}

        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        //  Insert newInterval
        public class Solution
        {
            public int[][] UpdateMatrix(int[][] mat)
            {
                int m = mat.Length;
                int n = mat[0].Length;
                int[][] result = new int[m][];
                for (int i = 0; i < m; i++)
                {
                    result[i] = new int[n];
                    for (int j = 0; j < n; j++)
                    {
                        result[i][j] = int.MaxValue - 100000; // Sử dụng giá trị lớn để tránh tràn số nguyên
                    }
                }

                Queue<(int, int)> queue = new Queue<(int, int)>();

                // Thêm tất cả các ô có giá trị 0 vào hàng đợi và đặt khoảng cách của chúng là 0
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (mat[i][j] == 0)
                        {
                            queue.Enqueue((i, j));
                            result[i][j] = 0;
                        }
                    }
                }

                // Các hướng di chuyển: lên, xuống, trái, phải
                int[][] directions = new int[][]
                {
            new int[] { -1, 0 },
            new int[] { 1, 0 },
            new int[] { 0, -1 },
            new int[] { 0, 1 }
                };

                // BFS
                while (queue.Count > 0)
                {
                    var (x, y) = queue.Dequeue();
                    foreach (var dir in directions)
                    {
                        int newX = x + dir[0];
                        int newY = y + dir[1];
                        if (newX >= 0 && newX < m && newY >= 0 && newY < n)
                        {
                            if (result[newX][newY] > result[x][y] + 1)
                            {
                                result[newX][newY] = result[x][y] + 1;
                                queue.Enqueue((newX, newY));
                            }
                        }
                    }
                }

                return result;
            }
        }

    }
}