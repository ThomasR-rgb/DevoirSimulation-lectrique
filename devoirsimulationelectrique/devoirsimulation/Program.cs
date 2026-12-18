using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace devoirsimulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // r = mv/qB    (théorie)

            // Variables
            double vitesse = 4; // en m/s    // le truc qui est modifiable....
            double rayon = 0; // résultat en mètres

            // constantes
            double masse = 2; // en kg
            double charge = 1.6 * Math.Pow(10, -19); // charge élémentaire
            double champMagnetique = 5; // en Tesla

            // el code
            Console.WriteLine("Rayon théorique:");
            rayon = CalculerRayonTheorique(vitesse, masse, charge, champMagnetique);
            Console.WriteLine(rayon);

        }

        public static double CalculerRayonTheorique(double vitesse, double masse, double charge, double champMagnetique)
        {
            // r = mv/qB
            double rayon = (masse * vitesse) / (charge * champMagnetique);
            return rayon;
        }
    }
}
