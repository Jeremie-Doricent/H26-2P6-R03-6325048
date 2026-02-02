using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCompteurHydro
{
    internal class Program
    {
        static void Main(string[] args)
        {
             CompteurHydro m_compteur = new CompteurHydro();

            bool quitter = false;

            while (!quitter)
            {
              

                Console.WriteLine("=== Menu Principal ===");
                Console.WriteLine("1 - Consommer une quantité de Kw/h");
                string valeur = Console.ReadLine();
               double somme = int.Parse(valeur);
                Console.WriteLine(m_compteur.ConsommationActuelle +somme);
                
                Console.WriteLine("3 - Afficher le coût de la consommation" +  CompteurHydro.PRIX_KWH * somme);
                Console.WriteLine("Q - Quitter");

                Console.WriteLine("=======================");
                Console.Write("Veuillez sélectionner une option : ");
            }
        }
    }
}
