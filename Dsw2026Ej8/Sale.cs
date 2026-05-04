using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Sale
    {



        public decimal Amount { get; set; }

        
        public virtual decimal CalculateTotal()
        {
            return Amount;
        }
        public class RetailSale : Sale
        {
            public override decimal CalculateTotal()
            {
                return Amount;
            }
        }

        public class WholesaleSale : Sale
        {
            public override decimal CalculateTotal()
            {
                // Aplica un descuento del 10%
                return Amount * 0.9m;
            }
        }

    }
}
