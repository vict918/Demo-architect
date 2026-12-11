using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class IntroVariable
    {

        public void Demo()
        {
            // les accolades définissent la portée d'un bloc


            // les commentaires sur une ligne

            /*
             des commentaires
            sur 
            plusieurs lignes
             */


            #region Exemple De Code
            /// <summary>
            /// Exemple de code à commenter
            /// </summary>
            Console.WriteLine("test");
            Console.WriteLine("test");
            Console.WriteLine("test");
            Console.WriteLine("test");
            #endregion

            // -----------------------------------------

            // Les variables et types 

            // language fortement typé :
            // type nom = valeur

            int a; // déclarations

            a = 1; // affectations

            int b = 2; // déclaration et affectation


            // Bool : vrai ou faux
            bool isTrue = true;

            // Entier
            int age = 37;

            // double : valeur décimale
            double montant = 10.99;

            // float : valeur décimale
            float taille = 1.77F;

            // decimale : 
            decimal ammount = 12.99M;

            // string : chaine de caractères 
            string message = "hello world";

            // char : caractère ( simple apostrophe )
            char lettre = 'a';

            // byte : 0 à 255
            byte octet = 255;

            // autre type numériques

            // short : entier de -32 768 à 32 767
            short lowValue = 32_000;

            // long : -9 223 372 036 854 775 808 à 9 223 372 036 854 775 807
            long highValue = 1_000_000_000;

            // uint : 0 à ~4 milliards
            uint entierNonSigne = 4_000_000_000;

            // ulong
            ulong longNonSigne = 1_000_000_000_000_000_000;

            // var : typage dynamique déduit à la compilation
            var maValeur1 = "hello";
            var maValeur2 = 1123;
            var maValeur3 = true;

            // ----------------------------------------------------------
            // type nullable

            string? messageNullable = Console.ReadLine();

            messageNullable = null;


            string? nom = null;


            // ----------------------------------

            string valeur_texte = "message ";

            int valeur = 15;

            double ammountTest = 10.56;

            bool isCorrect = false;

            // Lire et Ecrire

            // effectue un retour à la ligne
            Console.WriteLine();

            Console.Write("valeur obligatoire");

            // Lire une information
            string result = Console.ReadLine();


            // Afficher le type d'une variable
            Type typeOfResult = result.GetType();


            // -------------------------------------
            // Constante
            // variable dont la valeur ne changera pas pendant l'execution
            const double PI = 3.14;


            // --------------------------------------
            // type valeur : Travaille avec la valeur 

            int nb1 = 1;
            int nb2 = nb1;

            // type référence : travaille avec la référence
            object o = new();

            Object o2 = o;



        }

    }
}
