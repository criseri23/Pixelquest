using System;

namespace PixelQuest
{
    public class Personaje
    {
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    nombre = value;
                }
                else
                {
                    nombre = "Sin Nombre";
                }
            }
        }

        public Personaje(string nombre)
        {
            Nombre = nombre;
        }

        public virtual string Atacar()
        {
            return Nombre + " realiza un ataque.";
        }
    }
}