using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2Integrador
{
    public class OperacionService
    {
        public decimal TotalComunes { get; private set; }
        public decimal TotalPremiumHasta20k { get; private set; }
        public decimal TotalPremiumMas20k { get; private set; }

        public void Comprar(Inversor inversor, Accion accion, int cantidad)
        {
            if (accion.CantidadDisponible < cantidad)
                throw new Exception("No hay suficiente cantidad disponible de la acción.");

            decimal montoOperacion = accion.Cotizacion * cantidad;
            decimal comision = inversor.CalcularComision(montoOperacion);

            // Registrar inversión
            var existente = inversor.Inversiones.Find(i => i.Accion == accion);
            if (existente != null)
                existente.Cantidad += cantidad;
            else
                inversor.Inversiones.Add(new Inversion { Accion = accion, Cantidad = cantidad });

            accion.CantidadDisponible -= cantidad;

            RegistrarComision(inversor, montoOperacion, comision);
        }

        public void Vender(Inversor inversor, Accion accion, int cantidad)
        {
            var inversion = inversor.Inversiones.Find(i => i.Accion == accion);
            if (inversion == null || inversion.Cantidad < cantidad)
                throw new Exception("No tiene suficientes acciones para vender.");

            decimal montoOperacion = accion.Cotizacion * cantidad;
            decimal comision = inversor.CalcularComision(montoOperacion);

            inversion.Cantidad -= cantidad;
            accion.CantidadDisponible += cantidad;

            if (inversion.Cantidad == 0)
                inversor.Inversiones.Remove(inversion);

            RegistrarComision(inversor, montoOperacion, comision);
        }

        private void RegistrarComision(Inversor inversor, decimal monto, decimal comision)
        {
            if (inversor is InversorComun)
                TotalComunes += comision;
            else if (inversor is InversorPremium)
            {
                if (monto <= 20000)
                    TotalPremiumHasta20k += comision;
                else
                {
                    decimal hasta20k = 20000 * 0.01m;
                    decimal resto = (monto - 20000) * 0.005m;
                    TotalPremiumHasta20k += hasta20k;
                    TotalPremiumMas20k += resto;
                }
            }
        }

        public decimal TotalGeneral =>
            TotalComunes + TotalPremiumHasta20k + TotalPremiumMas20k;
    }
}
