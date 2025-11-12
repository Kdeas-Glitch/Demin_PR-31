using System;

namespace Demin_PR_31_zd_4
{
    class Program
    {
        static void Main(string[] args)
        {
            string n = Console.ReadLine();
            string[] n2 = n.Split(' ');
            string mes = Console.ReadLine();
            string mag = Console.ReadLine();
            string[] mes_ = mes.Split(' ');
            string[] mag_ = mag.Split(' ');
            int i = 0;
            while (true)
            {
                if (i != mes_.Length)
                {
                    if (mag.Contains(mes_[i]))
                    {
                        mag=mag.Remove(mes.IndexOf(mes_[i]),mes_[i].Length);

                    }
                    else
                    {
                        Console.WriteLine($"{mes_[i]}");
                        break;
                    }
                    i++;
                }
                else
                {
                    Console.WriteLine("GOOD NOTE");
                    break;
                }
            }
        }
    }
}
