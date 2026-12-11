// namespace : nom du projet 
using Demo_architect.demonstration;
using Microsoft.VisualBasic;
using System.Text;

namespace Demo_architect
{
    // Classe : Commence par une majuscule 
    // une classe par fichier 
    internal class Program
    {
        // Program.cs : point d'entré de l'application
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;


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

            int resultTryParseInt = 0;

            bool resultTryParseBool = int.TryParse(valueTryParse, out resultTryParseInt);

            Console.WriteLine($"Résultat de la conversion : {resultTryParseBool}");

            Console.WriteLine($"Valeur de resultTryParseInt : {resultTryParseInt}");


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


            //string nom;
            //string age;
            //string salaire;

            //Console.WriteLine("Entrez votre nom");
            //nom = Console.ReadLine();


            //Console.WriteLine("Entrez votre age");
            //age = Console.ReadLine();

            //Console.WriteLine("Entrez votre salaire");
            //salaire = Console.ReadLine();

            //Console.WriteLine($"Je suis {nom} et j'ai {age}  mais mon rêve est un salaire de {salaire}");
        }
    }
}


