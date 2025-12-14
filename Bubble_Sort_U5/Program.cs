using System;
using Bubble_Sort_U5;

namespace Bubble_Sort_U5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] datos = { 5, 3, 8, 4, 2 };

            BubbleSort.bubbleSort(datos);

            Console.WriteLine("Arreglo ordenado (Burbuja):");
            foreach (int n in datos)
                Console.Write(n + " ");
        }
    }
}
