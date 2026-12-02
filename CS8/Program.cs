using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesion 26: Funciones recursivas
            // Ejemplo funcion recursiva; Potencia
            int Funcion(int a, int b)
            {
                if (b == 0)
                {
                    return 1;
                }
                else
                {
                    return a*Funcion(a, b-1);
                }
            }
            Console.WriteLine($"Devolucion: {Funcion(3, 4)}");
            
            // Sesion 27
            // Ejemplo 2:
            int m = 8;
            int FuncionR(int m, int i)
            {
                if (i == 0) // Caso Base
                {
                    return 1;
                }
                else // Caso Recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }

            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");

            /*
            Invocaciones         Devoluciones            Evaluaciones
            FuncionR(8, 8)       1 + FuncionR(8, 7)       1 + (4) = 5
            FuncionR(8, 7)       0 + FuncionR(8, 6)       0 + (4) = 4
            FuncionR(8, 6)       0 + FuncionR(8, 5)       0 + (4) = 4
            FuncionR(8, 5)       1 + FuncionR(8, 4)       0 + (4) = 5
            FuncionR(8, 4)       1 + FuncionR(8, 3)       1 + (3) = 4
            FuncionR(8, 3)       0 + FuncionR(8, 2)       0 + (3) = 3
            FuncionR(8, 2)       1 + FuncionR(8, 1)       1 + (2) = 3
            FuncionR(8, 1)       1 + FuncionR(8, 0)       1 + 1 = 2
            FuncionR(8, 0)       1          
            */

        }
    }
}