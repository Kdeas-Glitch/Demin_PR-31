using System;

namespace Demin_PR_31_zd_5
{
    class Program
    {
        static void Main(string[] args)
        {
            string n = Console.ReadLine();
            string[] n2 = n.Split(' ');
            int price = Convert.ToInt32(n2[1]);
            int Hr = Convert.ToInt32(n2[0]);
            int[] reg = new int[Hr];
            int end = 0;
            for(int i = 0; i < Hr; i++)
            {
                reg[i] =Convert.ToInt32(Console.ReadLine());
            }
            Array.Sort(reg);
            int Hn =(Hr-(Hr/2));
            for(int i = 0; i < Hr; i++) {
                if (reg[i] % 2 != 0)
                end += price * (reg[i] - (reg[i] / 2));
                else
                    end += price * (reg[i]+1 - (reg[i] / 2));
            }

            Console.WriteLine($"{end}");
        }
    }
}
