using System;
using System.Linq;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace proyecto_v1
{
    public partial class deudas_insert : Form
    {
        public deudas_insert()
        {
            InitializeComponent();
            CargarComboBoxes();
        }

        private void CargarComboBoxes()
        {
            // Cargar clientes
            var reqClientes = new ClientRequest { Comando = "GET_CLIENTES", Payload = "{}" };
            var respClientes = ServerClient.Send(reqClientes);
            if (respClientes.Exito)
            {
                var clientes = JArray.Parse(respClientes.Payload);
                cmbCliente.DataSource = clientes.ToObject<System.Collections.Generic.List<dynamic>>();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";
            }

            // Cargar cuentas bancarias
            var reqCuentas = new ClientRequest { Comando = "GET_BANK_ACCOUNTS", Payload = "{}" };
            var respCuentas = ServerClient.Send(reqCuentas);
            if (respCuentas.Exito)
            {
                var cuentas = JArray.Parse(respCuentas.Payload);
                cmbCuenta.DataSource = cuentas.ToObject<System.Collections.Generic.List<dynamic>>();
                cmbCuenta.DisplayMember = "NumeroCuenta";
                cmbCuenta.ValueMember = "IdCuenta";
            }

            // Cargar facturas
            var reqFacturas = new ClientRequest { Comando = "GET_FACTURAS", Payload = "{}" };
            var respFacturas = ServerClient.Send(reqFacturas);
            if (respFacturas.Exito)
            {
                var facturas = JArray.Parse(respFacturas.Payload);
                cmbFactura.DataSource = facturas.ToObject<System.Collections.Generic.List<dynamic>>();
                cmbFactura.DisplayMember = "NumeroFactura";
                cmbFactura.ValueMember = "NumeroFactura";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbCuenta.SelectedValue == null || cmbFactura.SelectedValue == null || string.IsNullOrWhiteSpace(txtMonto.Text))
            {
                MessageBox.Show("Por favor complete todos los campos obligatorios (Cliente, Cuenta, Factura y Monto)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var deuda = new
            {
                IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                IdCuenta = Convert.ToInt32(cmbCuenta.SelectedValue),
                NumeroFactura = cmbFactura.Text.Trim(),
                MontoDeuda = decimal.Parse(txtMonto.Text.Trim()),
                Descripcion = txtDescripcion.Text.Trim()
            };

            var request = new ClientRequest
            {
                Comando = "INSERT_DEUDA",
                Payload = JsonConvert.SerializeObject(deuda)
            };

            var resp = ServerClient.Send(request);
            if (resp.Exito)
            {
                MessageBox.Show(resp.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbCliente.SelectedIndex = -1;
            cmbCuenta.SelectedIndex = -1;
            cmbFactura.SelectedIndex = -1;
            txtMonto.Clear();
            txtDescripcion.Clear();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
