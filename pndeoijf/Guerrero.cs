using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PixelQuest
{
    public class Guerrero : Personaje
    {
        public int Fuerza { get; set; }

        public Guerrero(string nombre, int fuerza) : base(nombre)
        {
            Fuerza = fuerza;
        }

        public override string Atacar()
        {
            return Nombre + " golpea con su espada causando " + Fuerza + " puntos de daño.";
        }
    }
}