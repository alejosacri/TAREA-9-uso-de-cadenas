using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace TAREA_9_uso_de_cadenas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Introducir una cadena de caracteres e indicar si es un palíndromo o no. Un palíndromo es una palabra que se lee igual de izquierda a derecha que de derecha a izquierda. */
            /* Hacer un programa que le pida al ususario la fecha de nacimiento y nosostros le diremos que dia de la semana era. */

            string palabra, palabraInvertida = "";

            Console.Write("Ingrese una palabra: ");

            palabra = Console.ReadLine();

            foreach (char letra in palabra)
            {
                palabraInvertida = letra + palabraInvertida;
            }

            if (palabra.Equals(palabraInvertida, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"La palabra {palabra} es un palíndromo");
            }
            else
            {
                Console.WriteLine($"La palabra {palabra} no es un palíndromo");
            }        

            //-------------------------------------------------------------------------------------------------

            string fechaNacimiento;
            DateTime fecha;

            Console.Write("\nIngrese su fecha de nacimiento dd/mm/aaaa: \n");

            fechaNacimiento = Console.ReadLine();

            fecha = DateTime.Parse(fechaNacimiento);

            Console.WriteLine($"Usted nacio un {fecha.ToString("dddd")}");

            Console.WriteLine($"Usted nacion un {fecha.DayOfWeek}");  
            
        }
    }
}
