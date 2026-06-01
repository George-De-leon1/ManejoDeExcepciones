using System;

namespace ManejoDeExcepciones
{
    class Program
    {
        static void Main(string[] args)
        {
            string opcion = "";

            Console.WriteLine("=====================================");
            Console.WriteLine(" SISTEMA DE DIVISIONES CON EXCEPCIONES");
            Console.WriteLine(" Escriba 'salir' para finalizar.");
            Console.WriteLine("=====================================\n");

            while (opcion.ToLower() != "salir")
            {
                try
                {
                    Console.Write("Ingrese el primer número: ");
                    string entrada1 = Console.ReadLine();

                    if (entrada1.ToLower() == "salir")
                        break;

                    int num1 = Convert.ToInt32(entrada1);

                    Console.Write("Ingrese el segundo número: ");
                    string entrada2 = Console.ReadLine();

                    if (entrada2.ToLower() == "salir")
                        break;

                    int num2 = Convert.ToInt32(entrada2);

                    // Aquí puede producirse DivideByZeroException
                    int resultado = num1 / num2;

                    Console.WriteLine($"\n✅ Resultado de la división: {resultado}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n❌ ERROR DE FORMATO");
                    Console.WriteLine("Debe ingresar únicamente números enteros.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("\n❌ ERROR MATEMÁTICO");
                    Console.WriteLine("No se puede dividir entre cero.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\n❌ ERROR GENERAL");
                    Console.WriteLine("Ocurrió un error inesperado.");
                    Console.WriteLine("Detalle técnico: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine("\n-----------------------------------");
                    Console.WriteLine("Bloque FINALLY ejecutado.");
                    Console.WriteLine("La operación ha terminado.");
                    Console.WriteLine("-----------------------------------\n");
                }

                Console.WriteLine("Presione ENTER para continuar o escriba 'salir' para terminar.");
                opcion = Console.ReadLine();
                Console.WriteLine();
            }

            Console.WriteLine("\nPrograma finalizado correctamente.");
            Console.WriteLine("Gracias por utilizar el sistema.");
            Console.ReadKey();
        }
    }
}