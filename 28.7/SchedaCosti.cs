using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public static void StampaCosti(Prenotazione p)
    {
        Console.WriteLine("----- COSTI -----");
        Console.WriteLine($"Totale camera: {p.TotaleCamera():C}");
        Console.WriteLine($"Totale servizi: {p.TotaleServizi():C}");
        Console.WriteLine($"Totale: {p.Totale():C}");
        Console.WriteLine($"Caparra: {p.Caparra:C}");
        Console.WriteLine($"Saldo finale: {p.SaldoFinale():C}");
    }
}