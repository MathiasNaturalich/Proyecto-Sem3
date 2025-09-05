using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Sem3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //que lea e imprima los nombres, edad y estatura
            //de un alumno y determine su año de nacimiento

            //Entrada (declarar variables)
            string nombres;      // a-z 1-9 $"!$#!
            int edad;               // 18
            float estatura;         // 1.74
            int anio;

            //Proceso (logica)
            Console.WriteLine("Ingrese sus nombres: ");
            nombres = Console.ReadLine();
            Console.Beep(800, 700);
            Console.WriteLine("Ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 900);
            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1000, 800);
            anio = 2025 - edad;

            //Salida (imprimir los resultados)
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombres+" tu edad es:"+edad+" años");
            Console.WriteLine("y tu año de nacimiento es " + anio);
        }
    }
}
