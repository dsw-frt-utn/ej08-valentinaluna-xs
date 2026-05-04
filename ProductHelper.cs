namespace Dsw2026Ej8

using System;

public partial class ProductHelper

{
	
		public static string ObtenerEtiquetaProducto(long code, string description, decimal price)
	{
		string prciomoneda = preciotransformado(price);
		return $"[{code}{description} - {prciomoneda}]"

    }

    
}
