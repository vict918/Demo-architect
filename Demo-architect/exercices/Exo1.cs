using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo1
    {

        public static void Exercice1()
        {
            Console.OutputEncoding = Encoding.UTF8;

            /*
             Déclarer les variables :

            marque - Chevaux - couleur - prix

            afficher le message : LA voiture de marque ... de couleur ... à ... ch et coute ...
             */
            string marque = "golf";
            string chevaux = "160";
            string couleur = "noir";
            string prix = "12999";


            Console.WriteLine($"LA voiture de marque {marque} de couleur {couleur} à {chevaux} ch et coute {prix} €");

            /*

            Déclarer les variables sans les initialiser :

            nom - ville - age - salaire - pays

            Récupérer les valeurs avec la console

            afficher : Je suis ... et j'ai ... j'habite à ... mais mon rêve est d'habiter ... avec un salaire de ...
             */

            string nom;
            string ville;
            string age;
            string salaire;
            string pays;

            Console.WriteLine("Entrez votre nom");
            nom = Console.ReadLine();

            Console.WriteLine("Entrez votre ville");
            ville = Console.ReadLine();

            Console.WriteLine("Entrez votre age");
            age = Console.ReadLine();

            Console.WriteLine("Entrez votre salaire");
            salaire = Console.ReadLine();

            Console.WriteLine("Entrez votre pays");
            pays = Console.ReadLine();

            Console.WriteLine($"Je suis {nom} et j'ai {age} j'habite à {ville} mais mon rêve est d'habiter {pays} avec un salaire de {salaire}");
        }
    }
}
