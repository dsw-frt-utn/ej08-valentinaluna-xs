using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public partial class ProductHelper
    {
        public static string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            string prciomoneda =preciotransformado(price);
            return $"[{code}]{description} - {prciomoneda}";

    }

    }
}

//Problema 1