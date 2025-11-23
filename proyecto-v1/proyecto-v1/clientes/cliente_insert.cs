using Newtonsoft.Json;
using proyecto_v1.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1.clientes
{
    public partial class cliente_insert : Form
    {
        private int? _idEdicion = null;
        public cliente_insert()
        {
            InitializeComponent();
        }

        public cliente_insert(Cliente clienteAEditar) : this()
        {
            if (clienteAEditar != null)
            {
                _idEdicion = clienteAEditar.IdCliente;

                txtCedula.Text = clienteAEditar.CedulaRuc;
                txtNombre.Text = clienteAEditar.Nombre;
                txtDireccion.Text = clienteAEditar.Direccion;
                txtTelefono.Text = clienteAEditar.Telefono;
                txtEmail.Text = clienteAEditar.Email;
                cmbEstado.SelectedItem = clienteAEditar.Estado;

                this.Text = "Editar Cliente";
            }
        }

        private void cliente_insert_Load(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtCedula.Focus();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("La Cédula/RUC y el Nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cliente clienteObj = new Cliente
                {
                    IdCliente = _idEdicion ?? 0,
                    CedulaRuc = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Estado = cmbEstado.SelectedItem.ToString()
                };

                string comando = _idEdicion.HasValue ? "UPDATE_CLIENTE" : "INSERT_CLIENTE";

                ClientRequest request = new ClientRequest
                {
                    Comando = comando,
                    Payload = JsonConvert.SerializeObject(clienteObj)
                };

                string jsonRequest = JsonConvert.SerializeObject(request);

                // D. CONEXIÓN TCP (Usando ConfiguracionApp)
                string ip = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    // Enviar datos
                    writer.WriteLine(jsonRequest);

                    // Recibir respuesta
                    string jsonResponse = reader.ReadLine();

                    if (string.IsNullOrEmpty(jsonResponse))
                    {
                        MessageBox.Show("El servidor no devolvió respuesta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // E. PROCESAR RESPUESTA
                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);

                    if (response.Exito)
                    {
                        MessageBox.Show(response.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK; // Esto le avisa al formulario padre que actualice la lista
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error del servidor: " + response.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SocketException)
            {
                MessageBox.Show("No se pudo conectar al servidor. Verifique que esté encendido.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
