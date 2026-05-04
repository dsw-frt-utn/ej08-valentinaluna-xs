using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public static class Extensions
    {
        public static String ToProductCode(this String code) {

            if (code == null) return "SIN-CODIGO";
            return code.Trim()                
                       .ToUpper()             
                       .Replace(" ", "-");
        } 
    }
}
