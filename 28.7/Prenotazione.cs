using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public class Prenotazione
    {
        public int Numero { get; set; }
        public int Anno { get; set; }
        public DateTime DataPrenotazione { get; set; }
        public DateTime Dal { get; set; }
        public DateTime Al { get; set; }

        public Cliente Cliente { get; set; }
        public Camera Camera { get; set; }

        public decimal TariffaGiornaliera { get; set; }
        public decimal Caparra { get; set; }

        public List<Servizio> Servizi { get; set; } = new List<Servizio>();

        public int GiorniSoggiorno()
        {
            return (Al - Dal).Days;
        }

        public decimal TotaleCamera()
        {
            return GiorniSoggiorno() * TariffaGiornaliera;
        }

        public decimal TotaleServizi()
        {
            return Servizi.Sum(s => s.Totale());
        }

        public decimal Totale()
        {
            return TotaleCamera() + TotaleServizi();
        }

        public decimal SaldoFinale()
        {
            return Totale() - Caparra;
        }
    }
}