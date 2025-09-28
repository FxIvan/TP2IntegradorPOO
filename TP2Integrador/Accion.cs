using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2Integrador
{
    public class Accion : IDisposable
    {
        public string Codigo { get; set; }
        public string Empresa { get; set; }
        public decimal Cotizacion { get; set; }
        public int CantidadDisponible { get; set; }

        // Evento cuando cambia cotización
        public event EventHandler<decimal> CotizacionCambiada;

        public void CambiarCotizacion(decimal nuevaCotizacion)
        {
            Cotizacion = nuevaCotizacion;
            CotizacionCambiada?.Invoke(this, Cotizacion);
        }

        public void Dispose() { }
    }

}
