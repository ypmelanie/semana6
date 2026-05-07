using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double suma = 0;
            int contador = 0;
            double mayor = 0;
            double menor = double.MaxValue;

            Console.Write("Ingrese nota (-1 para terminar): ");
            double nota = double.Parse(Console.ReadLine());

            while (nota != -1)
            {
                if (nota < 0 || nota > 20)
                {
                    Console.WriteLine("Nota inválida. Debe estar entre 0 y 20.");
                }
                else
                {
                    suma = suma + nota;
                    contador = contador + 1;

                    if (nota > mayor)
                    {
                        mayor = nota;
                    }

                    // Actualizar la nota menor si corresponde
                    if (nota < menor)
                    {
                        menor = nota;
                    }
                }

                // Nueva lectura para que la condición del while pueda cambiar
                Console.Write("Ingrese nota (-1 para terminar): ");
                nota = double.Parse(Console.ReadLine());
            }

            // Se verifica que exista al menos una nota válida antes de dividir
            if (contador > 0)
            {
                double promedio = suma / contador;

                Console.WriteLine($"Notas ingresadas: {contador}");
                Console.WriteLine($"Nota más alta: {mayor}");
                Console.WriteLine($"Nota más baja: {menor}");
                Console.WriteLine($"Promedio: {promedio:F2}");
            }
            else
            {
                Console.WriteLine("No se ingresaron notas válidas.");
            }
        }
    }
}
