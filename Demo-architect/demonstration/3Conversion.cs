using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _3Conversion
    {
        public static void Demo()
        {
            // conversion implicite
            int a = 10;

            double aDouble = a;

            // -------------------

            // Conversion explicite
            double b = 10.99;

            string value = "10";


            // int.parse : avec les chaines de caractères
            int valueInt = int.Parse(value);

            // Conversion vers Int
            int bInt = (int)b;

            int bToInt = Convert.ToInt32(b);

            // --------------------------------------

            //Conversion d'autres types avec Parse 
            // Parse peut renvoyer une erreur ( et bloquer l'application ) 

            string valueToConvert = "10";

            double valueDouble = double.Parse(valueToConvert);

            long valueLong = long.Parse(valueToConvert);

            short valueShort = short.Parse(valueToConvert);

            // ----------------------------------------------------

            // tryparse
            // renvoie un booléen et effectue la conversion sans risque d'erreur


            string valueTryParse = "500";

            //int resultTryParseInt = 0; // il est possible de déclarer la variable dans le tryPArse avec le type de l'instance

            bool resultTryParseBool = int.TryParse(valueTryParse, out int resultTryParseInt);

            Console.WriteLine($"Résultat de la conversion : {resultTryParseBool}");

            Console.WriteLine($"Valeur de resultTryParseInt : {resultTryParseInt}");


            // ----------------------------------------------------
            // Convert 
            // la classe Convert nous donne accès au methode de conversion
            // renvoie une erreur si la conversion ne peut pas être fait

            int resultConvert = Convert.ToInt32("54");



            // ----------------------------------------------------

            //. toString() : permet de faire une conversion en string

            int yearResult = 18;

            yearResult.ToString(); // renvoie une chaine de caractère


            // ----------------------------------------------------
            // conversion en booléen 

            string isCorrect = "true";

            bool valueBool = bool.Parse(isCorrect);
            Console.WriteLine(valueBool);

            int nb1 = 0;
            int nb2 = 1;

            bool resultNb1 = Convert.ToBoolean(nb1);
            bool resultNb2 = Convert.ToBoolean(nb2);

            Console.WriteLine(resultNb1);
            Console.WriteLine(resultNb2);


            // ----------------------------------------------------------------


            string nom;
            int age;
            double salaire;

            Console.WriteLine("Entrez votre nom");
            nom = Console.ReadLine();


            Console.WriteLine("Entrez votre age");
            string? ageStr = Console.ReadLine();

            age = int.Parse(ageStr);



            Console.WriteLine("Entrez votre salaire");
            string? salaireStr = Console.ReadLine();

            salaire = double.Parse(salaireStr);



            Console.WriteLine($"Je suis {nom} et j'ai {age}  mais mon rêve est un salaire de {salaire}");


        }
    }
}
