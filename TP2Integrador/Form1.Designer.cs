namespace TP2Integrador
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgrGrilla1 = new System.Windows.Forms.DataGridView();
            this.dgrGrilla2 = new System.Windows.Forms.DataGridView();
            this.dgrGrilla3 = new System.Windows.Forms.DataGridView();
            this.cmbOrdenarPorGrilla1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbOrdenarPorGrilla3 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtLegajo = new System.Windows.Forms.TextBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnAgregarInversor = new System.Windows.Forms.Button();
            this.btnModificarInversor = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNombreDeAccion = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCantidadDisponible = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtCotizacion = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnAgregarAccion = new System.Windows.Forms.Button();
            this.btnModificarAccion = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbInversores = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cmbAccionesDisponibles = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnComprar = new System.Windows.Forms.Button();
            this.btnVender = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtTotalClientesComunes = new System.Windows.Forms.TextBox();
            this.txtTotalClientePremiumUnPorciento = new System.Windows.Forms.TextBox();
            this.txtTotalClientePremiumCeroCincoPorciento = new System.Windows.Forms.TextBox();
            this.txtTotalGananciasBolsaDeComercio = new System.Windows.Forms.TextBox();
            this.btnEliminarInversor = new System.Windows.Forms.Button();
            this.btnEliminarAccion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla3)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgrGrilla1
            // 
            this.dgrGrilla1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrGrilla1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrGrilla1.Location = new System.Drawing.Point(12, 63);
            this.dgrGrilla1.Name = "dgrGrilla1";
            this.dgrGrilla1.Size = new System.Drawing.Size(478, 202);
            this.dgrGrilla1.TabIndex = 0;
            this.dgrGrilla1.SelectionChanged += new System.EventHandler(this.dgrGrilla1_SelectionChanged);
            // 
            // dgrGrilla2
            // 
            this.dgrGrilla2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrGrilla2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrGrilla2.Location = new System.Drawing.Point(528, 63);
            this.dgrGrilla2.Name = "dgrGrilla2";
            this.dgrGrilla2.Size = new System.Drawing.Size(516, 202);
            this.dgrGrilla2.TabIndex = 1;
            // 
            // dgrGrilla3
            // 
            this.dgrGrilla3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrGrilla3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrGrilla3.Location = new System.Drawing.Point(12, 325);
            this.dgrGrilla3.Name = "dgrGrilla3";
            this.dgrGrilla3.Size = new System.Drawing.Size(478, 202);
            this.dgrGrilla3.TabIndex = 2;
            this.dgrGrilla3.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrGrilla3_CellContentClick);
            this.dgrGrilla3.SelectionChanged += new System.EventHandler(this.dgrGrilla3_SelectionChanged);
            // 
            // cmbOrdenarPorGrilla1
            // 
            this.cmbOrdenarPorGrilla1.FormattingEnabled = true;
            this.cmbOrdenarPorGrilla1.Items.AddRange(new object[] {
            "Legajo",
            "Tipo",
            "Apellido",
            "Nombre",
            "DNI"});
            this.cmbOrdenarPorGrilla1.Location = new System.Drawing.Point(371, 36);
            this.cmbOrdenarPorGrilla1.Name = "cmbOrdenarPorGrilla1";
            this.cmbOrdenarPorGrilla1.Size = new System.Drawing.Size(119, 21);
            this.cmbOrdenarPorGrilla1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(296, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ordenar por: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(296, 301);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Ordenar por: ";
            // 
            // cmbOrdenarPorGrilla3
            // 
            this.cmbOrdenarPorGrilla3.FormattingEnabled = true;
            this.cmbOrdenarPorGrilla3.Items.AddRange(new object[] {
            "Empresa",
            "Cotizacion",
            "Cantidad disponible"});
            this.cmbOrdenarPorGrilla3.Location = new System.Drawing.Point(371, 298);
            this.cmbOrdenarPorGrilla3.Name = "cmbOrdenarPorGrilla3";
            this.cmbOrdenarPorGrilla3.Size = new System.Drawing.Size(119, 21);
            this.cmbOrdenarPorGrilla3.TabIndex = 5;
            this.cmbOrdenarPorGrilla3.SelectedIndexChanged += new System.EventHandler(this.cmbOrdenarPorGrilla3_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 37);
            this.label3.TabIndex = 7;
            this.label3.Text = "Grilla 1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(530, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 37);
            this.label4.TabIndex = 8;
            this.label4.Text = "Grilla 2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 283);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 37);
            this.label5.TabIndex = 9;
            this.label5.Text = "Grilla 3";
            // 
            // txtLegajo
            // 
            this.txtLegajo.Location = new System.Drawing.Point(9, 29);
            this.txtLegajo.Name = "txtLegajo";
            this.txtLegajo.Size = new System.Drawing.Size(133, 20);
            this.txtLegajo.TabIndex = 10;
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(9, 73);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(133, 21);
            this.cmbTipo.TabIndex = 11;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(9, 113);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(133, 20);
            this.txtApellido.TabIndex = 12;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(9, 152);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(133, 20);
            this.txtNombre.TabIndex = 13;
            // 
            // txtDni
            // 
            this.txtDni.Location = new System.Drawing.Point(9, 196);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(133, 20);
            this.txtDni.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Legajo";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(83, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Tipo de inversor";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 97);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "Apellido";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "Nombre";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 180);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(26, 13);
            this.label10.TabIndex = 19;
            this.label10.Text = "DNI";
            // 
            // btnAgregarInversor
            // 
            this.btnAgregarInversor.Location = new System.Drawing.Point(9, 224);
            this.btnAgregarInversor.Name = "btnAgregarInversor";
            this.btnAgregarInversor.Size = new System.Drawing.Size(133, 23);
            this.btnAgregarInversor.TabIndex = 20;
            this.btnAgregarInversor.Text = "Agregar inversor";
            this.btnAgregarInversor.UseVisualStyleBackColor = true;
            this.btnAgregarInversor.Click += new System.EventHandler(this.btnAgregarInversor_Click);
            // 
            // btnModificarInversor
            // 
            this.btnModificarInversor.Location = new System.Drawing.Point(9, 253);
            this.btnModificarInversor.Name = "btnModificarInversor";
            this.btnModificarInversor.Size = new System.Drawing.Size(133, 23);
            this.btnModificarInversor.TabIndex = 21;
            this.btnModificarInversor.Text = "Modificar inversor";
            this.btnModificarInversor.UseVisualStyleBackColor = true;
            this.btnModificarInversor.Click += new System.EventHandler(this.btnModificarInversor_Click_1);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEliminarInversor);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.btnModificarInversor);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.btnAgregarInversor);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtDni);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.txtApellido);
            this.groupBox1.Controls.Add(this.cmbTipo);
            this.groupBox1.Controls.Add(this.txtLegajo);
            this.groupBox1.Location = new System.Drawing.Point(519, 315);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(154, 312);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Inversor";
            // 
            // txtNombreDeAccion
            // 
            this.txtNombreDeAccion.Location = new System.Drawing.Point(7, 32);
            this.txtNombreDeAccion.Name = "txtNombreDeAccion";
            this.txtNombreDeAccion.Size = new System.Drawing.Size(133, 20);
            this.txtNombreDeAccion.TabIndex = 22;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(4, 16);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 13);
            this.label11.TabIndex = 22;
            this.label11.Text = "Nombre de accion";
            // 
            // txtCantidadDisponible
            // 
            this.txtCantidadDisponible.Location = new System.Drawing.Point(7, 71);
            this.txtCantidadDisponible.Name = "txtCantidadDisponible";
            this.txtCantidadDisponible.Size = new System.Drawing.Size(133, 20);
            this.txtCantidadDisponible.TabIndex = 23;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(4, 55);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 13);
            this.label12.TabIndex = 24;
            this.label12.Text = "Cantidad disponible";
            // 
            // txtCotizacion
            // 
            this.txtCotizacion.Location = new System.Drawing.Point(7, 110);
            this.txtCotizacion.Name = "txtCotizacion";
            this.txtCotizacion.Size = new System.Drawing.Size(133, 20);
            this.txtCotizacion.TabIndex = 25;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(4, 94);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 13);
            this.label13.TabIndex = 26;
            this.label13.Text = "Cotizacion";
            // 
            // btnAgregarAccion
            // 
            this.btnAgregarAccion.Location = new System.Drawing.Point(7, 139);
            this.btnAgregarAccion.Name = "btnAgregarAccion";
            this.btnAgregarAccion.Size = new System.Drawing.Size(133, 23);
            this.btnAgregarAccion.TabIndex = 22;
            this.btnAgregarAccion.Text = "Agregar accion";
            this.btnAgregarAccion.UseVisualStyleBackColor = true;
            this.btnAgregarAccion.Click += new System.EventHandler(this.btnAgregarAccion_Click_1);
            // 
            // btnModificarAccion
            // 
            this.btnModificarAccion.Location = new System.Drawing.Point(7, 168);
            this.btnModificarAccion.Name = "btnModificarAccion";
            this.btnModificarAccion.Size = new System.Drawing.Size(133, 23);
            this.btnModificarAccion.TabIndex = 27;
            this.btnModificarAccion.Text = "Modificar accion";
            this.btnModificarAccion.UseVisualStyleBackColor = true;
            this.btnModificarAccion.Click += new System.EventHandler(this.btnModificarAccion_Click_1);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEliminarAccion);
            this.groupBox2.Controls.Add(this.btnModificarAccion);
            this.groupBox2.Controls.Add(this.btnAgregarAccion);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txtCotizacion);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtCantidadDisponible);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtNombreDeAccion);
            this.groupBox2.Location = new System.Drawing.Point(690, 315);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(149, 232);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Agregar accion";
            // 
            // cmbInversores
            // 
            this.cmbInversores.FormattingEnabled = true;
            this.cmbInversores.Location = new System.Drawing.Point(3, 30);
            this.cmbInversores.Name = "cmbInversores";
            this.cmbInversores.Size = new System.Drawing.Size(133, 21);
            this.cmbInversores.TabIndex = 22;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(0, 14);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 13);
            this.label14.TabIndex = 28;
            this.label14.Text = "Inversores";
            // 
            // cmbAccionesDisponibles
            // 
            this.cmbAccionesDisponibles.FormattingEnabled = true;
            this.cmbAccionesDisponibles.Location = new System.Drawing.Point(3, 69);
            this.cmbAccionesDisponibles.Name = "cmbAccionesDisponibles";
            this.cmbAccionesDisponibles.Size = new System.Drawing.Size(133, 21);
            this.cmbAccionesDisponibles.TabIndex = 29;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(0, 53);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(106, 13);
            this.label15.TabIndex = 30;
            this.label15.Text = "Acciones disponibles";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(0, 93);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(49, 13);
            this.label16.TabIndex = 31;
            this.label16.Text = "Cantidad";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(3, 108);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(133, 20);
            this.txtCantidad.TabIndex = 28;
            // 
            // btnComprar
            // 
            this.btnComprar.Location = new System.Drawing.Point(3, 141);
            this.btnComprar.Name = "btnComprar";
            this.btnComprar.Size = new System.Drawing.Size(133, 29);
            this.btnComprar.TabIndex = 32;
            this.btnComprar.Text = "Comprar";
            this.btnComprar.UseVisualStyleBackColor = true;
            this.btnComprar.Click += new System.EventHandler(this.btnComprar_Click_1);
            // 
            // btnVender
            // 
            this.btnVender.Location = new System.Drawing.Point(3, 181);
            this.btnVender.Name = "btnVender";
            this.btnVender.Size = new System.Drawing.Size(133, 29);
            this.btnVender.TabIndex = 33;
            this.btnVender.Text = "Vender";
            this.btnVender.UseVisualStyleBackColor = true;
            this.btnVender.Click += new System.EventHandler(this.btnVender_Click_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnVender);
            this.groupBox3.Controls.Add(this.btnComprar);
            this.groupBox3.Controls.Add(this.txtCantidad);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.cmbAccionesDisponibles);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.cmbInversores);
            this.groupBox3.Location = new System.Drawing.Point(862, 315);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(143, 222);
            this.groupBox3.TabIndex = 34;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Operaciones";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(9, 558);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(147, 13);
            this.label17.TabIndex = 35;
            this.label17.Text = "Ganancias bolsa de comercio";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(9, 578);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(82, 13);
            this.label18.TabIndex = 36;
            this.label18.Text = "Recaudaciones";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(9, 603);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(90, 13);
            this.label19.TabIndex = 37;
            this.label19.Text = "Clientes comunes";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(9, 636);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(103, 13);
            this.label20.TabIndex = 38;
            this.label20.Text = "Clientes premium 1%";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(9, 665);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(112, 13);
            this.label21.TabIndex = 39;
            this.label21.Text = "Clientes premium 0.5%";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(9, 692);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(31, 13);
            this.label22.TabIndex = 40;
            this.label22.Text = "Total";
            this.label22.Click += new System.EventHandler(this.label22_Click);
            // 
            // txtTotalClientesComunes
            // 
            this.txtTotalClientesComunes.Location = new System.Drawing.Point(148, 600);
            this.txtTotalClientesComunes.Name = "txtTotalClientesComunes";
            this.txtTotalClientesComunes.Size = new System.Drawing.Size(139, 20);
            this.txtTotalClientesComunes.TabIndex = 41;
            // 
            // txtTotalClientePremiumUnPorciento
            // 
            this.txtTotalClientePremiumUnPorciento.Location = new System.Drawing.Point(148, 633);
            this.txtTotalClientePremiumUnPorciento.Name = "txtTotalClientePremiumUnPorciento";
            this.txtTotalClientePremiumUnPorciento.Size = new System.Drawing.Size(139, 20);
            this.txtTotalClientePremiumUnPorciento.TabIndex = 42;
            // 
            // txtTotalClientePremiumCeroCincoPorciento
            // 
            this.txtTotalClientePremiumCeroCincoPorciento.Location = new System.Drawing.Point(148, 665);
            this.txtTotalClientePremiumCeroCincoPorciento.Name = "txtTotalClientePremiumCeroCincoPorciento";
            this.txtTotalClientePremiumCeroCincoPorciento.Size = new System.Drawing.Size(139, 20);
            this.txtTotalClientePremiumCeroCincoPorciento.TabIndex = 43;
            // 
            // txtTotalGananciasBolsaDeComercio
            // 
            this.txtTotalGananciasBolsaDeComercio.Location = new System.Drawing.Point(148, 692);
            this.txtTotalGananciasBolsaDeComercio.Name = "txtTotalGananciasBolsaDeComercio";
            this.txtTotalGananciasBolsaDeComercio.Size = new System.Drawing.Size(139, 20);
            this.txtTotalGananciasBolsaDeComercio.TabIndex = 44;
            // 
            // btnEliminarInversor
            // 
            this.btnEliminarInversor.Location = new System.Drawing.Point(9, 282);
            this.btnEliminarInversor.Name = "btnEliminarInversor";
            this.btnEliminarInversor.Size = new System.Drawing.Size(133, 23);
            this.btnEliminarInversor.TabIndex = 22;
            this.btnEliminarInversor.Text = "Eliminar inversor";
            this.btnEliminarInversor.UseVisualStyleBackColor = true;
            this.btnEliminarInversor.Click += new System.EventHandler(this.btnEliminarInversor_Click);
            // 
            // btnEliminarAccion
            // 
            this.btnEliminarAccion.Location = new System.Drawing.Point(7, 199);
            this.btnEliminarAccion.Name = "btnEliminarAccion";
            this.btnEliminarAccion.Size = new System.Drawing.Size(133, 23);
            this.btnEliminarAccion.TabIndex = 23;
            this.btnEliminarAccion.Text = "Eliminar accion";
            this.btnEliminarAccion.UseVisualStyleBackColor = true;
            this.btnEliminarAccion.Click += new System.EventHandler(this.btnEliminarAccion_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 724);
            this.Controls.Add(this.txtTotalGananciasBolsaDeComercio);
            this.Controls.Add(this.txtTotalClientePremiumCeroCincoPorciento);
            this.Controls.Add(this.txtTotalClientePremiumUnPorciento);
            this.Controls.Add(this.txtTotalClientesComunes);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbOrdenarPorGrilla3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbOrdenarPorGrilla1);
            this.Controls.Add(this.dgrGrilla3);
            this.Controls.Add(this.dgrGrilla2);
            this.Controls.Add(this.dgrGrilla1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrGrilla3)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgrGrilla1;
        private System.Windows.Forms.DataGridView dgrGrilla2;
        private System.Windows.Forms.DataGridView dgrGrilla3;
        private System.Windows.Forms.ComboBox cmbOrdenarPorGrilla1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbOrdenarPorGrilla3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtLegajo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnAgregarInversor;
        private System.Windows.Forms.Button btnModificarInversor;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNombreDeAccion;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCantidadDisponible;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtCotizacion;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnAgregarAccion;
        private System.Windows.Forms.Button btnModificarAccion;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbInversores;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbAccionesDisponibles;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnComprar;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtTotalClientesComunes;
        private System.Windows.Forms.TextBox txtTotalClientePremiumUnPorciento;
        private System.Windows.Forms.TextBox txtTotalClientePremiumCeroCincoPorciento;
        private System.Windows.Forms.TextBox txtTotalGananciasBolsaDeComercio;
        private System.Windows.Forms.Button btnEliminarInversor;
        private System.Windows.Forms.Button btnEliminarAccion;
    }
}

