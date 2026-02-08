using _28._7;
using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public static void StampaPrenotazioni(Prenotazione p)
    {
        Console.WriteLine("----- PRENOTAZIONE -----");
        Console.WriteLine($"Numero: {p.Numero}/{p.Anno}");
        Console.WriteLine($"Cliente: {p.Cliente.Cognome} {p.Cliente.Nome}");
        Console.WriteLine($"Camera: {p.Camera.Numero} ({p.Camera.Tipo})");
        Console.WriteLine($"Soggiorno: {p.Dal:d} - {p.Al:d}");
        Console.WriteLine($"Tariffa giornaliera: {p.TariffaGiornaliera:C}");
    }
}
