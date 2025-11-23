using System;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class cobradores_insert : Form
    {
        private int? _editingId = null;

        public cobradores_insert()
        {
            InitializeComponent();
        }

        public cobradores_insert(System.Collections.Generic.IDictionary<string, object> cobrador) : this()
        {
            if (cobrador.ContainsKey("IdCobrador"))
            {
                if (int.TryParse(cobrador["IdCobrador"]?.ToString(), out var id)) _editingId = id;
            }
            if (cobrador.ContainsKey("Cedula")) txtCedula.Text = cobrador["Cedula"]?.ToString() ?? string.Empty;
            if (cobrador.ContainsKey("Nombre")) txtNombre.Text = cobrador["Nombre"]?.ToString() ?? string.Empty;
            if (cobrador.ContainsKey("Direccion")) txtDireccion.Text = cobrador["Direccion"]?.ToString() ?? string.Empty;
            if (cobrador.ContainsKey("Telefono")) txtTelefono.Text = cobrador["Telefono"]?.ToString() ?? string.Empty;
            if (cobrador.ContainsKey("Email")) txtEmail.Text = cobrador["Email"]?.ToString() ?? string.Empty;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCedula.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtEmail.Text = string.Empty;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_editingId.HasValue)
            {
                var updateObj = new {
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                var creq = new ClientRequest { Comando = "CC_COBRADOR_ACTUALIZAR", Payload = JsonConvert.SerializeObject(new { id = _editingId.Value, cobrador = updateObj }) };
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
                var insertObj = new {
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                var creq = new ClientRequest { Comando = "CC_COBRADOR_INSERTAR", Payload = JsonConvert.SerializeObject(insertObj) };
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
