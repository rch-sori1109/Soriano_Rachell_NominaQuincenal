namespace Soriano_Rachell_NominaQuincenal
{
    partial class FrmNomina
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRegistrar = new Button();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            chkTransporte = new CheckBox();
            cmbCargo = new ComboBox();
            groupBox1 = new GroupBox();
            rdbTemporal = new RadioButton();
            rdbFijo = new RadioButton();
            txtEmpleado = new TextBox();
            lblNombre = new Label();
            lblDatos = new Label();
            lblContrato = new Label();
            lblRegistro = new Label();
            lblCargo = new Label();
            lblHorasTrabajadas = new Label();
            lblResumen = new Label();
            lblTituloEmpleados = new Label();
            groupBox2 = new GroupBox();
            txtHoras = new TextBox();
            groupBox3 = new GroupBox();
            lstNomina = new ListBox();
            lblNominaRegistrada = new Label();
            groupBox4 = new GroupBox();
            lblNeto = new Label();
            lblDeducciones = new Label();
            lblBruto = new Label();
            lblEmpleados = new Label();
            lblTituloNeto = new Label();
            lblTituloDeducciones = new Label();
            lblTituloBruto = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(15, 249);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(405, 34);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar Empleado";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(31, 551);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(308, 34);
            btnResumen.TabIndex = 1;
            btnResumen.Text = "Mostrar Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(345, 551);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(308, 34);
            btnLimpiar.TabIndex = 2;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(659, 551);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(308, 34);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // chkTransporte
            // 
            chkTransporte.AutoSize = true;
            chkTransporte.Location = new Point(15, 197);
            chkTransporte.Name = "chkTransporte";
            chkTransporte.Size = new Size(279, 29);
            chkTransporte.TabIndex = 4;
            chkTransporte.Text = "Recibe Incentivo de Transporte";
            chkTransporte.UseVisualStyleBackColor = true;
            // 
            // cmbCargo
            // 
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Location = new Point(111, 46);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(309, 33);
            cmbCargo.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbTemporal);
            groupBox1.Controls.Add(rdbFijo);
            groupBox1.Controls.Add(txtEmpleado);
            groupBox1.Controls.Add(lblNombre);
            groupBox1.Controls.Add(lblDatos);
            groupBox1.Controls.Add(lblContrato);
            groupBox1.Location = new Point(31, 22);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(437, 191);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // rdbTemporal
            // 
            rdbTemporal.AutoSize = true;
            rdbTemporal.Location = new Point(213, 116);
            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Size = new Size(110, 29);
            rdbTemporal.TabIndex = 16;
            rdbTemporal.TabStop = true;
            rdbTemporal.Text = "Temporal";
            rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // rdbFijo
            // 
            rdbFijo.AutoSize = true;
            rdbFijo.Location = new Point(123, 116);
            rdbFijo.Name = "rdbFijo";
            rdbFijo.Size = new Size(65, 29);
            rdbFijo.TabIndex = 15;
            rdbFijo.TabStop = true;
            rdbFijo.Text = "Fijo";
            rdbFijo.UseVisualStyleBackColor = true;
            // 
            // txtEmpleado
            // 
            txtEmpleado.Location = new Point(111, 59);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.Size = new Size(317, 31);
            txtEmpleado.TabIndex = 17;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 59);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 8;
            lblNombre.Text = "Nombre:";
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Location = new Point(15, 0);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(173, 25);
            lblDatos.TabIndex = 7;
            lblDatos.Text = "Datos del Empleado";
            // 
            // lblContrato
            // 
            lblContrato.AutoSize = true;
            lblContrato.Location = new Point(15, 118);
            lblContrato.Name = "lblContrato";
            lblContrato.Size = new Size(86, 25);
            lblContrato.TabIndex = 9;
            lblContrato.Text = "Contrato:";
            // 
            // lblRegistro
            // 
            lblRegistro.AutoSize = true;
            lblRegistro.Location = new Point(15, 0);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.Size = new Size(147, 25);
            lblRegistro.TabIndex = 10;
            lblRegistro.Text = "Registro de Pago";
            lblRegistro.Click += label4_Click;
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Location = new Point(15, 46);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(64, 25);
            lblCargo.TabIndex = 11;
            lblCargo.Text = "Cargo:";
            // 
            // lblHorasTrabajadas
            // 
            lblHorasTrabajadas.AutoSize = true;
            lblHorasTrabajadas.Location = new Point(15, 103);
            lblHorasTrabajadas.Name = "lblHorasTrabajadas";
            lblHorasTrabajadas.Size = new Size(272, 25);
            lblHorasTrabajadas.TabIndex = 12;
            lblHorasTrabajadas.Text = "Horas Trabajadas en la Quincena:";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(12, 0);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(84, 25);
            lblResumen.TabIndex = 13;
            lblResumen.Text = "Resumen";
            // 
            // lblTituloEmpleados
            // 
            lblTituloEmpleados.AutoSize = true;
            lblTituloEmpleados.Location = new Point(17, 52);
            lblTituloEmpleados.Name = "lblTituloEmpleados";
            lblTituloEmpleados.Size = new Size(202, 25);
            lblTituloEmpleados.TabIndex = 14;
            lblTituloEmpleados.Text = "Empleados Registrados:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtHoras);
            groupBox2.Controls.Add(lblRegistro);
            groupBox2.Controls.Add(lblCargo);
            groupBox2.Controls.Add(cmbCargo);
            groupBox2.Controls.Add(chkTransporte);
            groupBox2.Controls.Add(lblHorasTrabajadas);
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Location = new Point(31, 228);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(437, 308);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(15, 143);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(194, 31);
            txtHoras.TabIndex = 18;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstNomina);
            groupBox3.Controls.Add(lblNominaRegistrada);
            groupBox3.Location = new Point(526, 22);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(437, 231);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            // 
            // lstNomina
            // 
            lstNomina.BackColor = SystemColors.Window;
            lstNomina.FormattingEnabled = true;
            lstNomina.Location = new Point(20, 41);
            lstNomina.Name = "lstNomina";
            lstNomina.Size = new Size(399, 179);
            lstNomina.TabIndex = 8;
            // 
            // lblNominaRegistrada
            // 
            lblNominaRegistrada.AutoSize = true;
            lblNominaRegistrada.Location = new Point(15, 0);
            lblNominaRegistrada.Name = "lblNominaRegistrada";
            lblNominaRegistrada.Size = new Size(163, 25);
            lblNominaRegistrada.TabIndex = 7;
            lblNominaRegistrada.Text = "Nomina Registrada";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblNeto);
            groupBox4.Controls.Add(lblDeducciones);
            groupBox4.Controls.Add(lblBruto);
            groupBox4.Controls.Add(lblEmpleados);
            groupBox4.Controls.Add(lblTituloNeto);
            groupBox4.Controls.Add(lblTituloDeducciones);
            groupBox4.Controls.Add(lblTituloBruto);
            groupBox4.Controls.Add(lblResumen);
            groupBox4.Controls.Add(lblTituloEmpleados);
            groupBox4.Location = new Point(529, 290);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(434, 221);
            groupBox4.TabIndex = 19;
            groupBox4.TabStop = false;
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Location = new Point(336, 177);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(80, 25);
            lblNeto.TabIndex = 21;
            lblNeto.Text = "RD$0.00";
            // 
            // lblDeducciones
            // 
            lblDeducciones.AutoSize = true;
            lblDeducciones.Location = new Point(336, 135);
            lblDeducciones.Name = "lblDeducciones";
            lblDeducciones.Size = new Size(80, 25);
            lblDeducciones.TabIndex = 20;
            lblDeducciones.Text = "RD$0.00";
            // 
            // lblBruto
            // 
            lblBruto.AutoSize = true;
            lblBruto.Location = new Point(336, 97);
            lblBruto.Name = "lblBruto";
            lblBruto.Size = new Size(80, 25);
            lblBruto.TabIndex = 19;
            lblBruto.Text = "RD$0.00";
            // 
            // lblEmpleados
            // 
            lblEmpleados.AutoSize = true;
            lblEmpleados.Location = new Point(394, 52);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new Size(22, 25);
            lblEmpleados.TabIndex = 18;
            lblEmpleados.Text = "0";
            // 
            // lblTituloNeto
            // 
            lblTituloNeto.AutoSize = true;
            lblTituloNeto.Location = new Point(17, 177);
            lblTituloNeto.Name = "lblTituloNeto";
            lblTituloNeto.Size = new Size(97, 25);
            lblTituloNeto.TabIndex = 17;
            lblTituloNeto.Text = "Total Neto:";
            // 
            // lblTituloDeducciones
            // 
            lblTituloDeducciones.AutoSize = true;
            lblTituloDeducciones.Location = new Point(17, 139);
            lblTituloDeducciones.Name = "lblTituloDeducciones";
            lblTituloDeducciones.Size = new Size(159, 25);
            lblTituloDeducciones.TabIndex = 16;
            lblTituloDeducciones.Text = "Total Deducciones:";
            // 
            // lblTituloBruto
            // 
            lblTituloBruto.AutoSize = true;
            lblTituloBruto.Location = new Point(17, 97);
            lblTituloBruto.Name = "lblTituloBruto";
            lblTituloBruto.Size = new Size(101, 25);
            lblTituloBruto.TabIndex = 15;
            lblTituloBruto.Text = "Total Bruto:";
            // 
            // FrmNomina
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(996, 611);
            Controls.Add(groupBox3);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Name = "FrmNomina";
            Text = "Nomina Quincenal";
            Load += FrmNomina_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegistrar;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private CheckBox chkTransporte;
        private ComboBox cmbCargo;
        private GroupBox groupBox1;
        private Label lblDatos;
        private Label lblNombre;
        private Label lblContrato;
        private Label lblRegistro;
        private Label lblCargo;
        private Label lblHorasTrabajadas;
        private Label lblResumen;
        private Label lblTituloEmpleados;
        private RadioButton rdbFijo;
        private RadioButton rdbTemporal;
        private TextBox txtEmpleado;
        private GroupBox groupBox2;
        private TextBox txtHoras;
        private GroupBox groupBox3;
        private ListBox lstNomina;
        private Label lblNominaRegistrada;
        private GroupBox groupBox4;
        private Label lblNeto;
        private Label lblDeducciones;
        private Label lblBruto;
        private Label lblEmpleados;
        private Label lblTituloNeto;
        private Label lblTituloDeducciones;
        private Label lblTituloBruto;
    }
}
