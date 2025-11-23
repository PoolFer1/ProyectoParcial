using System;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class cuentas_insert : Form
    {
        private int? _editingId = null;

        public cuentas_insert()
        {
            InitializeComponent();
        }

        public cuentas_insert(System.Collections.Generic.IDictionary<string, object> cuenta) : this()
        {
            if (cuenta.ContainsKey("IdCuenta"))
            {
                if (int.TryParse(cuenta["IdCuenta"]?.ToString(), out var id)) _editingId = id;
            }
            // Prefill fields from dictionary
            if (cuenta.ContainsKey("NumeroCuenta")) txtNumero.Text = cuenta["NumeroCuenta"]?.ToString() ?? string.Empty;
            if (cuenta.ContainsKey("Cliente")) txtCliente.Text = cuenta["Cliente"]?.ToString() ?? string.Empty;
            if (cuenta.ContainsKey("Descripcion")) txtDescripcion.Text = cuenta["Descripcion"]?.ToString() ?? string.Empty;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumero.Text = string.Empty;
            txtCliente.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_editingId.HasValue)
            {
                // UPDATE
                var updateObj = new {
                    IdCuenta = _editingId.Value,
                    NumeroCuenta = txtNumero.Text.Trim(),
                    Cliente = txtCliente.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Moneda = "USD",
                    Saldo = 0m
                };

                var creq = new ClientRequest { Comando = "UPDATE_BANK_ACCOUNT", Payload = JsonConvert.SerializeObject(updateObj) };
                var resp = ServerClient.Send(creq);
                MessageBox.Show(resp.Mensaje, resp.Exito ? "Éxito" : "Error", MessageBoxButtons.OK, resp.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (resp.Exito)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                // INSERT
                var insertObj = new {
                    NumeroCuenta = txtNumero.Text.Trim(),
                    Cliente = txtCliente.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Moneda = "USD"
                };

                var creq = new ClientRequest { Comando = "INSERT_BANK_ACCOUNT", Payload = JsonConvert.SerializeObject(insertObj) };
                var resp = ServerClient.Send(creq);
                MessageBox.Show(resp.Mensaje, resp.Exito ? "Éxito" : "Error", MessageBoxButtons.OK, resp.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (resp.Exito)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}
