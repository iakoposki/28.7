using System;
using System.Collections.Generic;
using System.Text;

namespace _28._7
{
    public enum TipoCamera
    {
        Singola,
        Doppia
    }

    public class Camera
    {
        public int Numero { get; set; }
        public string Descrizione { get; set; }
        public TipoCamera Tipo { get; set; }
    }

}
