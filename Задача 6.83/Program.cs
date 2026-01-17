
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        string n = Console.ReadLine();

        bool h = true, f = true;
        for (int i = 1; i < n.Length; i++)
        {

            if (n[i] <= n[i - 1]) h = false;
            if (n[i] >= n[i - 1]) f = false;
        }
        bool m = h || f;
        if (m)
            Console.WriteLine($"{(h ? "vozrastayushaya" : "ubivayushaya")}");
    }
}