using System;

namespace Demin_PR_31_zd_3
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            int[] Snowman = new int[n*2];
            string snows = Console.ReadLine();
            string[] mans = snows.Split(' ');
            for(int i = 0; i < mans.Length; i++)
            {
                Snowman[i] = Convert.ToInt32(mans[i]);
            }
            Array.Sort(Snowman);
            Array.Reverse(Snowman);
            int c=0;
            for (int j = 0; j < Snowman.Length; j++)
            {
                for (int i = 0; i < Snowman.Length; i++)
                {
                    if (Snowman[j].ToString() == mans[i])
                    {
                        Console.Write($"{i+1} ");
                        c++;
                    }
                    if (c == 2)
                    {
                        Console.WriteLine();
                        c = 0;
                    }
                }
                
            }
        }
    }
}
