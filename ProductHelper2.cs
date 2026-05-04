namespace Dsw2026Ej8

using System;

public partial class ProductHelper
{
	public static String preciotransformado(decimal price)
	{
		return price.ToString("C");
    }
}
