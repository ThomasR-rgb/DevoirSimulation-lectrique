using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

internal class Program
{
    static void Main(string[] args)
    {
        // Paramètres fixes (proton dans un champ magnétique uniforme)
        double vitesseInitiale = 1.0e5;          // m/s
        double masse = 1.6726e-27;              // kg
        double charge = 1.602e-19;              // C
        double champMagnetique = 0.5;           // T (selon z)

        double rayonTheorique = CalculerRayonTheorique(vitesseInitiale, masse, charge, champMagnetique);
        double periode = (2.0 * Math.PI * masse) / (charge * champMagnetique);

        // Variable étudiée : nombre de pas par tour (de grossier à très précis)
        int[] pasParTourList = { 25, 50, 100, 250, 500, 1000, 2500, 5000, 10000, 25000 };

        // Chemin du CSV (à mentionner dans le rapport si tu le modifies)
        string cheminCsv = "resultats_pas_mrua.csv";
        var sb = new StringBuilder();
        sb.AppendLine("nb_pas_par_tour;dt_s;rayon_theorique_m;rayon_mrua_m;ecart_absolu_m;ecart_relatif_pct;temps_ms");

        Console.WriteLine($"Rayon théorique : {rayonTheorique:E6} m | Période : {periode:E3} s");
        Console.WriteLine("Pas/tour | dt (s)     | r MRUA (m)      | Écart (%) | Temps (ms)");

        foreach (int nbPas in pasParTourList)
        {
            double dt = periode / nbPas;

            var chrono = Stopwatch.StartNew();
            double rayonSimule = SimulerRayonMRUA(
                vitesseInitiale,
                masse,
                charge,
                champMagnetique,
                rayonTheorique,
                dt,
                nbPas
            );
            chrono.Stop();

            double ecartAbsolu = Math.Abs(rayonSimule - rayonTheorique);
            double ecartPct = ecartAbsolu / rayonTheorique * 100.0;
            double tempsMs = chrono.Elapsed.TotalMilliseconds;

            Console.WriteLine($"{nbPas,8} | {dt,10:E2} | {rayonSimule,15:E6} | {ecartPct,9:F4} | {tempsMs,10:F3}");

            sb.AppendLine(string.Format(
                CultureInfo.InvariantCulture,
                "{0};{1:E6};{2:E6};{3:E6};{4:E6};{5:F6};{6:F4}",
                nbPas, dt, rayonTheorique, rayonSimule, ecartAbsolu, ecartPct, tempsMs
            ));
        }

        File.WriteAllText(cheminCsv, sb.ToString());
        Console.WriteLine($"\nExport CSV terminé : {Path.GetFullPath(cheminCsv)}");
    }

    public static double CalculerRayonTheorique(double vitesse, double masse, double charge, double champMagnetique)
    {
        return (masse * vitesse) / (charge * champMagnetique);
    }

    public static double SimulerRayonMRUA(
        double v0,
        double masse,
        double charge,
        double B,
        double rayonTheorique,
        double dt,
        int nbPas)
    {
        // Position initiale (x, y) et vitesse initiale (vx, vy)
        double x = 0.0;
        double y = 0.0;
        double vx = v0;
        double vy = 0.0;

        // Centre de référence estimé au départ (q > 0, B > 0, v0 selon +x => force vers -y)
        double cx = 0.0;
        double cy = -rayonTheorique;

        double sommeRayons = 0.0;
        double facteurAccel = charge * B / masse;

        for (int i = 0; i < nbPas; i++)
        {
            double ax = facteurAccel * vy;
            double ay = -facteurAccel * vx;

            // MRUA : mise à jour de la position puis de la vitesse
            x += vx * dt + 0.5 * ax * dt * dt;
            y += vy * dt + 0.5 * ay * dt * dt;

            vx += ax * dt;
            vy += ay * dt;

            double distanceCentre = Math.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            sommeRayons += distanceCentre;
        }

        return sommeRayons / nbPas;
    }
}