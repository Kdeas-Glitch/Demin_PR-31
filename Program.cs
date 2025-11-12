using System;

namespace Demin_PR_31_zd_1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] s2=s.Split(' ');
            int k = Convert.ToInt32(s2[0]);
            int n = Convert.ToInt32(s2[1]);
            Console.WriteLine($"{n/k}");

        }
    }
}
