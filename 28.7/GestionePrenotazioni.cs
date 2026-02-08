using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public class GestionePrenotazioni
    {
        private List<Prenotazione> prenotazioni = new List<Prenotazione>();

        public void AggiungiPrenotazione(Prenotazione p)
        {
            prenotazioni.Add(p);
        }

        public Prenotazione CercaPerNumeroAnno(int numero, int anno)
        {
            return prenotazioni.FirstOrDefault(p => p.Numero == numero && p.Anno == anno);
        }

        public List<Prenotazione> CercaPerCliente(string cognome, string nome = "")
        {
            return prenotazioni.Where(p =>
                p.Cliente.Cognome.ToLower().Contains(cognome.ToLower()) && (nome == "" || p.Cliente.Nome.ToLower().Contains(nome.ToLower())) ).ToList();
        }

        public List<Prenotazione> CercaPerData(DateTime data)
        {
            return prenotazioni
                .Where(p => p.DataPrenotazione.Date == data.Date).ToList();
        }
    }
}