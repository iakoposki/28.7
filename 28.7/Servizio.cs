using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public class Servizio
    {
        public string Descrizione { get; set; }
        public DateTime Data { get; set; }
        public int Quantita { get; set; }
        public decimal PrezzoUnitario { get; set; }

        public decimal Totale()
        {
            return Quantita * PrezzoUnitario;
        }
    }
}