using System;

namespace Demin_PR_31_zd_2
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            string[] words=new string[n];
            for(int i = 0; i < n; i++)
            {
                string word = Console.ReadLine();
                words[i] = word.ToUpper();
            }
            for (int i = 0; i < n; i++)
            {
                bool pol=true;
                for(int j = 0; j < words[i].Length; j++)
                {
                    if (!(words[i][j] == words[i][words[i].Length - j-1]))
                    {
                        pol = false;
                        break;
                    }
                }
                if (pol)
                {
                    Console.WriteLine("YES");
                }
                else
                {
                    Console.WriteLine("NO");
                }
            }
        }
    }
}
