using System;
namespace TareaArrays2
{
    class Program
    {
        static void Main(string[] args)
        {

            int valorMax = int.MinValue;
            int valorMin = int.MaxValue;

            int filaMax = 0;
            int columnaMax = 0;

            int filaMin = 0;
            int columnaMin = 0;

            Console.WriteLine("Ingrese el numero de columnas");
            int columnas = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese el numero de filas");
            int filas = int.Parse(Console.ReadLine()!);

            int[,] matriz = new int[filas, columnas];

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.WriteLine($"Agregue el valor para la posicion [{i}] , [{j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine()!);
                }

            }

            Console.WriteLine("\n----- Matriz Completa-----\n");
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    if (matriz[i, j] > valorMax)
                    {
                        valorMax = matriz[i, j];
                        filaMax = i;
                        columnaMax = j;
                    }
                    if (matriz[i, j] < valorMin)
                    {
                        valorMin = matriz[i, j];
                        filaMin = i;
                        columnaMin = j;
                    }
                    Console.Write(matriz[i, j] + "\t");

                }
                Console.WriteLine();
            }
            Console.WriteLine(" ");

            Console.WriteLine($"El valor maximo es: {valorMax} en la posicion [{filaMax},{columnaMax}]");
            Console.WriteLine($"El valor minomo es: {valorMin} en la posicion [{filaMin},{columnaMin}]");
        }
    }
}