using System;

class Program
{
    static void Main()
    {
        Console.Write("Nechinchi Fibonachchi sonini topmoqchisiz (indeks 0 dan boshlanadi)? ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"{n}-Fibonachchi soni: {Fibonachchi(n)}");
    }

    static int Fibonachchi(int n)
    {
        if (n <= 0)
            return 0;
        if (n == 1)
            return 1;

        // Rekursiv chaqiruv: o'zidan oldingi ikkita sonning yig'indisi
        return Fibonachchi(n - 1) + Fibonachchi(n - 2);
    }
}
