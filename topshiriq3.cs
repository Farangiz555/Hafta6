using System;

class Program
{
    static void Main()
    {
        // Metodga xohlagancha son uzatish mumkin
        double ortacha1 = OrtachaHisobla(10, 20, 30);
        double ortacha2 = OrtachaHisobla(5, 8, 12, 20, 15);

        Console.WriteLine($"1-to'plam o'rtachasi: {ortacha1}");
        Console.WriteLine($"2-to'plam o'rtachasi: {ortacha2}");
    }

    static double OrtachaHisobla(params int[] sonlar)
    {
        if (sonlar.Length == 0)
            return 0;

        double yigindi = 0;
        foreach (int son in sonlar)
        {
            yigindi += son;
        }

        return yigindi / sonlar.Length;
    }
}
