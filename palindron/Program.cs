using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace palindron
{
    internal class Program
    {
        static void Main(string[] args)
        {
             string odwrocTekst(string text)
            {
                int textLength = text.Length;

                string odwroconyTekst = "";

                for (int i = textLength - 1; i >= 0; i--)
                {
                    odwroconyTekst += text[i];
                }

                return odwroconyTekst;
            }


            Console.WriteLine("Podaj tekst do sprawdzenia czy jest palindromem:");
            string inputText = Console.ReadLine();
            string odwroconyInputText = odwrocTekst(inputText);

            if (inputText.ToLower() == odwroconyInputText.ToLower())
            {
                Console.WriteLine("Podany tekst jest palindromem: "+odwroconyInputText);
            
            } else
            {
                Console.WriteLine("Podany tekst: "+inputText+"nie jest palindromem: " + odwroconyInputText);
            }

        }
    }
}
