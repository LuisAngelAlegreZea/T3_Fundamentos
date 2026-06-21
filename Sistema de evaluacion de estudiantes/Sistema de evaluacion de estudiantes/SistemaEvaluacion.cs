using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_evaluación_de_estudiantes
{
    internal class SistemaEvaluacion
    {
        public const double NOTA_MINIMA = 11;

        public static double LeerNota(string evaluacion)
        {
            double nota;

            do
            {
                Console.Write($"Ingrese la nota de {evaluacion}: ");

                while (!double.TryParse(Console.ReadLine(), out nota))
                {
                    Console.Write("Error. Ingrese un número válido: ");
                }

                if (nota < 0 || nota > 20)
                {
                    Console.WriteLine("La nota debe estar entre 0 y 20.");
                }

            } while (nota < 0 || nota > 20);

            return nota;
        }

        public static double CalcularPromedio(double[] notas, double[] pesos)
        {
            double promedio = 0;

            for (int i = 0; i < notas.Length; i++)
            {
                promedio += notas[i] * pesos[i];
            }

            return promedio;
        }

        public static string DeterminarCondicion(double promedio)
        {
            if (promedio >= NOTA_MINIMA)
            {
                return "APROBADO";
            }
            else
            {
                return "DESAPROBADO";
            }
        }

        public static void MostrarReporte(
            string nombre,
            string[] evaluaciones,
            double[] pesos,
            double[] notas,
            double promedio,
            string condicion)
        {
            Console.WriteLine("\n============================");
            Console.WriteLine("          REPORTE           ");
            Console.WriteLine("============================");
            Console.WriteLine($"Estudiante: {nombre}\n");

            for (int i = 0; i < evaluaciones.Length; i++)
            {
                double aporte = notas[i] * pesos[i];

                Console.WriteLine(
                    $"{evaluaciones[i]} | Nota: {notas[i]} | Peso: {pesos[i] * 100}% | Aporte: {aporte:F2}"
                );
            }

            Console.WriteLine($"\nPromedio Final: {promedio:F2}");
            Console.WriteLine($"Condición: {condicion}");
        }
    }
}