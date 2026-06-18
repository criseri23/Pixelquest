using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PixelQuest
{
    public class Mago : Personaje
    {
        public int Mana { get; set; }

        public Mago(string nombre, int mana) : base(nombre)
        {
            Mana = mana;
        }

        public override string Atacar()
        {
            return Nombre + " lanza una bola de fuego utilizando " + Mana + " puntos de maná.";
        }
    }
}
