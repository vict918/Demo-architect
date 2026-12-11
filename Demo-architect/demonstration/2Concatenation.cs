using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _2Concatenation
    {
        public void DemoConcatenation()
        {
            // déclarations
            string nom = "inconnu";
            string age = "0";


            // indiquer à l'utilisateur ce que l'on désire
            Console.WriteLine("Entrez votre age");
            // récupération de valeur
            age = Console.ReadLine();

            Console.WriteLine("Entrez votre nom");
            nom = Console.ReadLine();


            // diverse concaténation
            string resultConcat = $" La valeur de nom est : {nom}  {age}";
            Console.WriteLine(resultConcat);

            string resultConcat2 = nom + " test " + age;
            Console.WriteLine(resultConcat2);

            string resultConcat3 = string.Concat("a", "b", "c");
            Console.WriteLine(resultConcat3);

            string message1 = "hello";
            string message2 = "world";
            string message3 = "!";

            string resultJoin = string.Join(" - ", [message1, message2, message3]);
            Console.WriteLine(resultJoin);
        }
    }
}
