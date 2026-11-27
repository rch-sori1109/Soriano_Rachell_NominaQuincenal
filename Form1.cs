namespace Soriano_Rachell_NominaQuincenal
{
    public partial class FrmNomina : Form
    {

        private const int HORAS_LIMITE = 88;
        private const decimal FACTOR_EXTRA = 1.35m;
        private const decimal INCENTIVO = 1500m;
        private const decimal TASA_AFP = 0.0287m;
        private const decimal TASA_SFS = 0.0304m;

        private const decimal TARIFA_AUXILIAR = 180m;
        private const decimal TARIFA_TECNICO = 250m;
        private const decimal TARIFA_SUPERVISOR = 350m;
        private const decimal TARIFA_GERENTE = 500m;

        private int cantidadEmpleados = 0;
        private decimal totalBruto = 0m;
        private decimal totalDeducciones = 0m;
        private decimal totalNeto = 0m;

        public FrmNomina()
        {
            InitializeComponent();

            cmbCargo.Items.AddRange(new object[]
            {
                "Auxiliar",
                "Técnico",
                "Supervisor",
                "Gerente"
            });
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;

            lblEmpleados.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";

            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool datosValidos = true;

            string nombre = txtEmpleado.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Debe ingresar el nombre del empleado.");
                datosValidos = false;
            }

            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Debe seleccionar un tipo de contrato.");
                datosValidos = false;
            }

            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cargo.");
                datosValidos = false;
            }

            int horas = 0;
            bool horasCorrectas = int.TryParse(txtHoras.Text, out horas);

            if (!horasCorrectas || horas < 1 || horas > 120)
            {
                MessageBox.Show("Las horas deben ser un número entero entre 1 y 120.");
                datosValidos = false;
            }

            if (datosValidos)
            {
                string cargo = cmbCargo.SelectedItem.ToString();

                decimal tarifa = 0m;

                if (cargo == "Auxiliar")
                {
                    tarifa = TARIFA_AUXILIAR;
                }
                else if (cargo == "Técnico")
                {
                    tarifa = TARIFA_TECNICO;
                }
                else if (cargo == "Supervisor")
                {
                    tarifa = TARIFA_SUPERVISOR;
                }
                else if (cargo == "Gerente")
                {
                    tarifa = TARIFA_GERENTE;
                }

                int horasRegulares = horas;
                int horasExtra = 0;

                if (horas > HORAS_LIMITE)
                {
                    horasRegulares = HORAS_LIMITE;
                    horasExtra = horas - HORAS_LIMITE;
                }

                decimal salarioRegular = horasRegulares * tarifa;

                decimal salarioExtra = horasExtra * tarifa * FACTOR_EXTRA;

                decimal incentivo = 0m;

                if (chkTransporte.Checked)
                {
                    incentivo = INCENTIVO;
                }

                decimal bruto = salarioRegular + salarioExtra + incentivo;

                decimal afp = 0m;
                decimal sfs = 0m;

                if (rdbFijo.Checked)
                {
                    afp = (salarioRegular + salarioExtra) * TASA_AFP;
                    sfs = (salarioRegular + salarioExtra) * TASA_SFS;
                }

                decimal deducciones = afp + sfs;

                decimal neto = bruto - deducciones;

                string registro = nombre + " - " + cargo + " - RD$ " + neto.ToString("N2");

                lstNomina.Items.Add(registro);

                cantidadEmpleados++;
                totalBruto += bruto;
                totalDeducciones += deducciones;
                totalNeto += neto;

                MessageBox.Show("Empleado registrado correctamente.");

                txtEmpleado.Clear();
                txtHoras.Clear();
                cmbCargo.SelectedIndex = -1;
                rdbFijo.Checked = false;
                rdbTemporal.Checked = false;
                chkTransporte.Checked = false;

                txtEmpleado.Focus();
            }
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (cantidadEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados.");
            }
            else
            {
                lblEmpleados.Text = cantidadEmpleados.ToString();

                lblBruto.Text = "RD$ " + totalBruto.ToString("N2");

                lblDeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");

                lblNeto.Text = "RD$ " + totalNeto.ToString("N2");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEmpleado.Clear();
            txtHoras.Clear();

            cmbCargo.SelectedIndex = -1;

            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;

            chkTransporte.Checked = false;

            lstNomina.Items.Clear();

            cantidadEmpleados = 0;
            totalBruto = 0m;
            totalDeducciones = 0m;
            totalNeto = 0m;

            lblEmpleados.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";

            txtEmpleado.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void FrmNomina_Load(object sender, EventArgs e)
        {

        }
    }
}