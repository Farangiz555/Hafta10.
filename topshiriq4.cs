using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Nechta talaba bor? ");
        int soni;
        while (!int.TryParse(Console.ReadLine(), out soni) || soni <= 0)
        {
            Console.Write("Nechta talaba bor? ");
        }

       int[] ballar = { 85, 92, 78, 95 };
Array.Sort(ballar);
Array.Reverse(ballar);
foreach (int b in ballar)
{
    Console.WriteLine(b);
    }
}
}
