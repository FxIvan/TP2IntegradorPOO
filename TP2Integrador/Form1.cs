using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP2Integrador
{
    public partial class Form1 : Form
    {
        // Listas principales
        List<Inversor> inversores = new List<Inversor>();
        List<Accion> acciones = new List<Accion>();
        OperacionService operaciones = new OperacionService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar tipos de inversor
            cmbTipo.Items.Add("Comun");
            cmbTipo.Items.Add("Premium");
            cmbTipo.SelectedIndex = 0;

            // Inicialización
            ActualizarGrilla1();
            ActualizarGrilla3();
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        // -------------------------
        //   AGREGAR / MODIFICAR / ELIMINAR INVERSOR
        // -------------------------
        private void btnAgregarInversor_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLegajo.Text) ||
                    string.IsNullOrWhiteSpace(txtApellido.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtDni.Text))
                    throw new Exception("Todos los campos del inversor son obligatorios.");

                int legajo = int.Parse(txtLegajo.Text);

                if (inversores.Any(i => i.Legajo == legajo))
                    throw new Exception("Ya existe un inversor con ese legajo.");

                Inversor inv;
                if (cmbTipo.SelectedItem.ToString() == "Comun")
                    inv = new InversorComun();
                else
                    inv = new InversorPremium();

                inv.Legajo = legajo;
                inv.Apellido = txtApellido.Text;
                inv.Nombre = txtNombre.Text;
                inv.Dni = txtDni.Text;

                inversores.Add(inv);
                ActualizarGrilla1();
                LimpiarCamposInversor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificarInversor_Click_1(object sender, EventArgs e)
        {
            try
            {
                int legajo = int.Parse(txtLegajo.Text);
                var inv = inversores.FirstOrDefault(i => i.Legajo == legajo);
                if (inv == null)
                    throw new Exception("No se encontró un inversor con ese legajo.");

                inv.Apellido = txtApellido.Text;
                inv.Nombre = txtNombre.Text;
                inv.Dni = txtDni.Text;

                ActualizarGrilla1();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminarInversor_Click(object sender, EventArgs e)
        {
            int legajo = int.Parse(txtLegajo.Text);
            var index = inversores.FindIndex(i => i.Legajo == legajo);
            inversores.RemoveAt(index);

            LimpiarCamposInversor();
            ActualizarGrilla1();
        }

        private void LimpiarCamposInversor()
        {
            txtLegajo.Clear();
            txtApellido.Clear();
            txtNombre.Clear();
            txtDni.Clear();
        }

        // -------------------------
        //   AGREGAR / MODIFICAR / ELIMINAR ACCION
        // -------------------------
        private void btnAgregarAccion_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreDeAccion.Text) ||
                    string.IsNullOrWhiteSpace(txtCotizacion.Text) ||
                    string.IsNullOrWhiteSpace(txtCantidadDisponible.Text))
                    throw new Exception("Todos los campos de la acción son obligatorios.");

                Accion a = new Accion
                {
                    Empresa = txtNombreDeAccion.Text,
                    Cotizacion = decimal.Parse(txtCotizacion.Text),
                    CantidadDisponible = int.Parse(txtCantidadDisponible.Text)
                };

                acciones.Add(a);
                ActualizarGrilla3();
                LimpiarCamposAccion();
                ActualizarCombosOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificarAccion_Click_1(object sender, EventArgs e)
        {
            try
            {
                var acc = acciones.FirstOrDefault(a => a.Empresa == txtNombreDeAccion.Text);
                if (acc == null)
                    throw new Exception("No se encontró la acción.");

                acc.Cotizacion = decimal.Parse(txtCotizacion.Text);
                acc.CantidadDisponible = int.Parse(txtCantidadDisponible.Text);

                ActualizarGrilla3();
                ActualizarCombosOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminarAccion_Click(object sender, EventArgs e)
        {
            string accionNombre = txtNombreDeAccion.Text;
            var index = acciones.FindIndex(i => i.Empresa == accionNombre);
            acciones.RemoveAt(index);
            LimpiarCamposAccion();
            ActualizarGrilla3();
        }

        private void LimpiarCamposAccion()
        {
            txtNombreDeAccion.Clear();
            txtCotizacion.Clear();
            txtCantidadDisponible.Clear();
        }

        // -------------------------
        //   OPERACIONES
        // -------------------------
        private void btnComprar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbInversores.SelectedItem == null || cmbAccionesDisponibles.SelectedItem == null)
                    throw new Exception("Debe seleccionar un inversor y una acción.");

                var inversor = (Inversor)cmbInversores.SelectedItem;
                var accion = (Accion)cmbAccionesDisponibles.SelectedItem;
                int cantidad = int.Parse(txtCantidad.Text);

                operaciones.Comprar(inversor, accion, cantidad);

                ActualizarGrilla2(inversor);
                ActualizarGrilla3();
                ActualizarGanancias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVender_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbInversores.SelectedItem == null || cmbAccionesDisponibles.SelectedItem == null)
                    throw new Exception("Debe seleccionar un inversor y una acción.");

                var inversor = (Inversor)cmbInversores.SelectedItem;
                var accion = (Accion)cmbAccionesDisponibles.SelectedItem;
                int cantidad = int.Parse(txtCantidad.Text);

                operaciones.Vender(inversor, accion, cantidad);

                ActualizarGrilla2(inversor);
                ActualizarGrilla3();
                ActualizarGanancias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------------
        //   GRILLAS Y COMBOS
        // -------------------------
        private void ActualizarGrilla1()
        {
            dgrGrilla1.DataSource = null;
            dgrGrilla1.DataSource = inversores.Select(i => new
            {
                i.Legajo,
                Tipo = i is InversorComun ? "Comun" : "Premium",
                i.Apellido,
                i.Nombre,
                i.Dni
            }).ToList();

            ActualizarCombosOperacion();
        }

        private void ActualizarGrilla2(Inversor inv)
        {
            dgrGrilla2.DataSource = null;
            dgrGrilla2.DataSource = inv.Inversiones.Select(x => new
            {
                NombreAccion = x.Accion.Empresa,
                x.Cantidad,
                Cotizacion = x.Accion.Cotizacion,
                TotalInversion = x.Cantidad * x.Accion.Cotizacion
            }).ToList();
        }

        private void ActualizarGrilla3()
        {
            dgrGrilla3.DataSource = null;
            dgrGrilla3.DataSource = acciones.Select(a => new
            {
                Empresa = a.Empresa,
                CotizacionGrilla3 = a.Cotizacion,
                a.CantidadDisponible
            }).ToList();

            ActualizarCombosOperacion();
        }

        private void ActualizarCombosOperacion()
        {
            cmbInversores.DataSource = null;
            cmbInversores.DataSource = inversores;
            cmbInversores.DisplayMember = "Nombre";
            cmbInversores.ValueMember = "Legajo";

            cmbAccionesDisponibles.DataSource = null;
            cmbAccionesDisponibles.DataSource = acciones;
            cmbAccionesDisponibles.DisplayMember = "Empresa";
        }

        private void ActualizarGanancias()
        {
            txtTotalClientesComunes.Text = operaciones.TotalComunes.ToString("N2");
            txtTotalClientePremiumUnPorciento.Text = operaciones.TotalPremiumHasta20k.ToString("N2");
            txtTotalClientePremiumCeroCincoPorciento.Text = operaciones.TotalPremiumMas20k.ToString("N2");
            txtTotalGananciasBolsaDeComercio.Text = operaciones.TotalGeneral.ToString("N2");
        }

        // -------------------------
        //   EVENTOS DE GRILLAS
        // -------------------------
        private void dgrGrilla1_SelectionChanged(object sender, EventArgs e)
        {
            if (dgrGrilla1.CurrentRow != null && dgrGrilla1.CurrentRow.DataBoundItem != null)
            {
                try
                {
                    // Obtener el legajo de la fila seleccionada
                    int legajo = Convert.ToInt32(dgrGrilla1.CurrentRow.Cells["Legajo"].Value);

                    // Buscar el inversor original en la lista
                    var inversor = inversores.FirstOrDefault(i => i.Legajo == legajo);

                    if (inversor == null) return;

                    // Mostrar en los TextBox
                    txtLegajo.Text = inversor.Legajo.ToString();
                    txtApellido.Text = inversor.Apellido;
                    txtNombre.Text = inversor.Nombre;
                    txtDni.Text = inversor.Dni;
                    cmbTipo.SelectedItem = inversor is InversorComun ? "Comun" : "Premium";

                    // Mostrar las inversiones de ese inversor en la grilla 2
                    ActualizarGrilla2(inversor);
                }
                catch
                {
                    // Ignoramos errores de celdas vacías
                }
            }
        }

        private void dgrGrilla3_SelectionChanged(object sender, EventArgs e)
        {
            if (dgrGrilla3.CurrentRow != null && dgrGrilla3.CurrentRow.DataBoundItem != null)
            {
                try
                {
                    // Nombre de la empresa (clave de la acción)
                    string empresa = dgrGrilla3.CurrentRow.Cells["Empresa"].Value.ToString();

                    // Buscar la acción en la lista original
                    var accion = acciones.FirstOrDefault(a => a.Empresa == empresa);
                    if (accion == null) return;

                    // Cargar datos en los TextBox
                    txtNombreDeAccion.Text = accion.Empresa;
                    txtCotizacion.Text = accion.Cotizacion.ToString();
                    txtCantidadDisponible.Text = accion.CantidadDisponible.ToString();
                }
                catch
                {
                    // Si hay error, no hacemos nada
                }
            }
        }


        private void cmbOrdenarPorGrilla3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgrGrilla3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
