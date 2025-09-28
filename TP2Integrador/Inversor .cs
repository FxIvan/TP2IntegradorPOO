using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TP2Integrador.BolsaDeComercio;

namespace TP2Integrador
{
    public abstract class Inversor : IDisposable, IComparable<Inversor>
    {
        public int Legajo { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public string Dni { get; set; }

        public List<Inversion> Inversiones { get; private set; } = new List<Inversion>();

        public abstract decimal CalcularComision(decimal montoOperacion);

        public decimal CalcularTotalInvertido()
        {
            decimal total = 0;
            foreach (var inv in Inversiones)
                total += inv.Cantidad * inv.Accion.Cotizacion;
            return total;
        }

        public void Dispose() { }

        public int CompareTo(Inversor other)
        {
            return this.Legajo.CompareTo(other.Legajo);
        }
    }

    public class InversorComun : Inversor
    {
        public override decimal CalcularComision(decimal montoOperacion)
        {
            return montoOperacion * 0.01m;
        }
    }

    public class InversorPremium : Inversor
    {
        public override decimal CalcularComision(decimal montoOperacion)
        {
            if (montoOperacion <= 20000)
                return montoOperacion * 0.01m;
            else
                return (20000 * 0.01m) + ((montoOperacion - 20000) * 0.005m);
        }
    }

}
