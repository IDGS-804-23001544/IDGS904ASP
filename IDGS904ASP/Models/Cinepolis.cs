using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IDGS904ASP.Models
{
    public class Cinepolis
    {
        public string Nombre { get; set; }
        public int CantidadCompradores { get; set; }
        public int CantidadBoletos { get; set; }
        public bool TarjetaCineco { get; set; }

        public double TotalPagar { get; set; }

        public void CalcularTotal()
        {
            double precioBoleto = 12;
            double subtotal = CantidadBoletos * precioBoleto;
            double descuento = 0;

            int maximoBoletos = CantidadCompradores * 7;

            if (CantidadBoletos > maximoBoletos)
            {
                TotalPagar = -1;
                return;
            }

            
            if (CantidadBoletos > 5)
            {
                descuento = subtotal * 0.15;
            }
            else if (CantidadBoletos >= 3 && CantidadBoletos <= 5)
            {
                descuento = subtotal * 0.10;
            }

            subtotal -= descuento;

            if (TarjetaCineco)
            {
                subtotal -= subtotal * 0.10;
            }

            TotalPagar = subtotal;
        }
    }
}