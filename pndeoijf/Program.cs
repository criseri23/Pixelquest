using System;
using System.Collections.Generic;

namespace PixelQuest
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Personaje> equipo = new List<Personaje>();

            equipo.Add(new Guerrero("Arthur", 80));
            equipo.Add(new Mago("Merlín", 120));
            equipo.Add(new Guerrero("Leon", 95));
            equipo.Add(new Mago("Luna", 150));

            Console.WriteLine("=== BATALLA PIXELQUEST ===");
            Console.WriteLine();

            foreach (Personaje personaje in equipo)
            {
                Console.WriteLine(personaje.Atacar());
            }

            Console.ReadKey();
        }
    }
}