using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Matn kiriting: ");
        string matn = Console.ReadLine() ?? "";

        int unlilarSoni = UnlilarniHisobla(matn);
        Console.WriteLine($"Kiritilgan matnda {unlilarSoni} ta unli harf bor.");
    }

    static int UnlilarniHisobla(string satr)
    {
        int sanoq = 0;
        string unlilar = "aeiouаеёиоуўэюя";
        string kichikSatr = satr.ToLower();

        foreach (char belgi in kichikSatr)
        {
            if (unlilar.Contains(belgi))
            {
                sanoq++;
            }
        }

        return sanoq;
    }
}
