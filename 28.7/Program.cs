using _28._7;
using System;


class Program
{
    static void Main()
    {
        GestionePrenotazioni gestione = new GestionePrenotazioni();

        Cliente c = new Cliente
        {
            CodiceFiscale = "RSSMRA80A01H501Z",
            Cognome = "Rossi",
            Nome = "Mario"
        };

        Camera cam = new Camera
        {
            Numero = 101,
            Tipo = TipoCamera.Doppia,
            Descrizione = "Vista mare"
        };

        Prenotazione p = new Prenotazione
        {
            Numero = 1,
            Anno = 2026,
            Cliente = c,
            Camera = cam,
            DataPrenotazione = DateTime.Today,
            Dal = new DateTime(2026, 6, 10),
            Al = new DateTime(2026, 6, 15),
            TariffaGiornaliera = 120,
            Caparra = 200
        };

        p.Servizi.Add(new Servizio
        {
            Descrizione = "Mini bar",
            Data = DateTime.Today,
            Quantita = 2,
            PrezzoUnitario = 15
        });

        gestione.AggiungiPrenotazione(p);

        StampaPrenotazione(p);
        StampaCosti(p);
    }

    private static void StampaPrenotazione(Prenotazione p)
    {
        throw new NotImplementedException();
    }

    private static void StampaCosti(Prenotazione p)
    {
        throw new NotImplementedException();
    }
}