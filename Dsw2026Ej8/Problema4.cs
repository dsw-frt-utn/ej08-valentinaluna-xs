using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            int?[] notas = { nota1, nota2, nota3 };

            double suma = 0;
            int contador = 0;

            foreach (int? nota in notas)
            {
                if (nota != null && nota >= 0 && nota <= 10)
                {
                    suma = suma + (double)nota; 
                    contador = contador + 1;
                }
            }
            if (contador == 0)
            {
                return 0;
            }

            return suma / contador;
        }
    }
}
