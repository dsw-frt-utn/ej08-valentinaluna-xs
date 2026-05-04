using static Dsw2026Ej8.Sale;

namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main()
        {
            // string resultado = ProductHelper.ObtenerEtiquetaProducto(123, "Notebook", 150000);
            // Console.WriteLine(resultado);


            // string resultado2 = Problema2.CrearResumenVenta(123, "Notebook", 2, 150000);
            // Console.WriteLine(resultado2);


            // Problema4 p4 = new Problema4();
            //double res1 = p4.CalcularPromedio(8, null, 10);
            //Console.WriteLine($"Prueba 1 (8, null, 10): {res1}");


            // Problema5 p5 = new Problema5();
            // Sale venta1 = new RetailSale { Amount = 1000 };
            // Sale venta2 = new WholesaleSale { Amount = 1000 };
            // Console.WriteLine($"Resultado Retail: {p5.ObtenerImporteFinal(venta1)}");   
            // Console.WriteLine($"Resultado Wholesale: {p5.ObtenerImporteFinal(venta2)}");

            Problema6 p6 = new Problema6();

            string ejemplo = " ab 123 x ";
            string resultado = p6.NormalizarCodigoProducto(ejemplo);
            Console.WriteLine($"Original: '{ejemplo}'");
            Console.WriteLine($"Normalizado: {resultado}");
            Console.WriteLine($"Prueba Null: {p6.NormalizarCodigoProducto(null)}");

        }

       
    }
}
