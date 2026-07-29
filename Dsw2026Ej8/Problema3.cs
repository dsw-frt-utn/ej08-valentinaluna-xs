using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public static String CompararCopias(int originalValue, Product product)
        {
            int valorCopia = originalValue;
            valorCopia++;

            Product productocopiado= product;
            productocopiado.SetDescripcion("Descripcion modificada");
            return $"{originalValue}-{valorCopia}-{product.Descripcion}";
        }
    }
}
