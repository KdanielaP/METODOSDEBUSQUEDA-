using System;
using System.Diagnostics;

namespace MetodosBusqueda
{
    class Program
    {
        // busqueda secuencial, revisa uno por uno
        static int BusquedaSecuencial(int[] arreglo, int numero)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i] == numero)
                    return i;
            }
            return -1;
        }

        // busqueda binaria, divide el arreglo a la mitad cada vez
        static int BusquedaBinaria(int[] arreglo, int numero)
        {
            int inicio = 0;
            int fin = arreglo.Length - 1;

            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;

                if (arreglo[medio] == numero)
                    return medio;
                else if (arreglo[medio] < numero)
                    inicio = medio + 1;
                else
                    fin = medio - 1;
            }
            return -1;
        }

        static void Main(string[] args)
        {
            int[] numeros = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

            Console.WriteLine("Arreglo: 5, 10, 15, 20, 25, 30, 35, 40, 45, 50");
            Console.Write("Ingresa el numero a buscar: ");
            int buscar = int.Parse(Console.ReadLine());

            // busqueda secuencial
            var sw1 = Stopwatch.StartNew();
            int resultadoS = BusquedaSecuencial(numeros, buscar);
            sw1.Stop();

            Console.WriteLine("\nBusqueda Secuencial:");
            if (resultadoS != -1)
                Console.WriteLine("Encontrado en la posicion " + resultadoS);
            else
                Console.WriteLine("No encontrado");
            Console.WriteLine("Tiempo: " + sw1.ElapsedTicks + " ticks");

            //  busqueda binaria
            var sw2 = Stopwatch.StartNew();
            int resultadoB = BusquedaBinaria(numeros, buscar);
            sw2.Stop();

            Console.WriteLine("\nBusqueda Binaria:");
            if (resultadoB != -1)
                Console.WriteLine("Encontrado en la posicion " + resultadoB);
            else
                Console.WriteLine("No encontrado");
            Console.WriteLine("Tiempo: " + sw2.ElapsedTicks + " ticks");

            Console.WriteLine("\nConclucion:");
            Console.WriteLine("La busqueda binaria es mas eficiente porque divide");
            Console.WriteLine("el arreglo a la mitad en cada paso (O log n).");
            Console.WriteLine("La secuencial revisa elemento por elemento (O n).");
            Console.ReadKey();
        }
    }
}
