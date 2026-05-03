using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema1
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            // Utilizamos string.Format junto con la constante definida en el otro archivo
            return string.Format(FormatoEtiqueta, code, description, price);
        }
    }
}