using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_evaluación_de_estudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string continuar;

            do
            {
                Console.Write("Nombre del estudiante: ");
                string nombre = Console.ReadLine();

                string[] evaluaciones = { "T1", "T2", "T3", "Evaluación Final" };
                double[] pesos = { 0.10, 0.20, 0.30, 0.40 };
                double[] notas = new double[4];

                for (int i = 0; i < notas.Length; i++)
                {
                    notas[i] = SistemaEvaluacion.LeerNota(evaluaciones[i]);
                }

                double promedio = SistemaEvaluacion.CalcularPromedio(notas, pesos);

                string condicion = SistemaEvaluacion.DeterminarCondicion(promedio);

                SistemaEvaluacion.MostrarReporte(
                    nombre,
                    evaluaciones,
                    pesos,
                    notas,
                    promedio,
                    condicion
                );

                Console.Write("\n¿Evaluar otro estudiante? (S/N): ");
                continuar = Console.ReadLine().ToUpper();

            } while (continuar == "S");
        }
    }
}