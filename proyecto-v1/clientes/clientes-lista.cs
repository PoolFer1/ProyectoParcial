using Newtonsoft.Json;
using proyecto_v1.clientes;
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

namespace proyecto_v1
{
    public partial class clientes_lista : Form

    {
        private List<Cliente> listaTotalClientes = new List<Cliente>();
        public clientes_lista()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cliente_insert frm = new cliente_insert();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        private void clientes_lista_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarClientes();
        }
        private void ConfigurarGrid()
        {
            // Evitar que genere columnas automáticas feas si usas DataSource directo
            // dgvClientes.AutoGenerateColumns = false; // Descomenta si prefieres crearlas manual
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarClientes()
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest { Comando = "GET_CLIENTES" };
                string jsonRequest = JsonConvert.SerializeObject(request);

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(jsonRequest);
                    string jsonResponse = reader.ReadLine();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);

                        if (response.Exito)
                        {
                            listaTotalClientes = JsonConvert.DeserializeObject<List<Cliente>>(response.Payload);
                            List<Cliente> lista = JsonConvert.DeserializeObject<List<Cliente>>(response.Payload);
                            dgvClientes.DataSource = lista;

                            // Ocultar ID y formatear cabeceras
                            if (dgvClientes.Columns["IdCliente"] != null) dgvClientes.Columns["IdCliente"].Visible = false;
                            if (dgvClientes.Columns["CedulaRuc"] != null) dgvClientes.Columns["CedulaRuc"].HeaderText = "CÉDULA/RUC";
                            if (dgvClientes.Columns["Nombre"] != null) dgvClientes.Columns["Nombre"].HeaderText = "RAZÓN SOCIAL";
                        }
                        else
                        {
                            MessageBox.Show("Error al cargar: " + response.Mensaje);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtenemos el objeto Cliente de la fila seleccionada
            Cliente clienteSeleccionado = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;

            // Abrimos el form insert pasándole el cliente
            cliente_insert frm = new cliente_insert(clienteSeleccionado);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) return;

            Cliente clienteSeleccionado = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show($"¿Está seguro de eliminar a {clienteSeleccionado.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                EliminarClienteServidor(clienteSeleccionado.IdCliente);
            }
        }
        private void EliminarClienteServidor(int id)
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "DELETE_CLIENTE",
                    Payload = id.ToString() // Enviamos solo el ID
                };

                string jsonRequest = JsonConvert.SerializeObject(request);

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(jsonRequest);
                    string jsonResponse = reader.ReadLine();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);

                        MessageBox.Show(response.Mensaje, response.Exito ? "Éxito" : "Error", MessageBoxButtons.OK, response.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                        if (response.Exito)
                        {
                            CargarClientes(); // Recargar lista
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (listaTotalClientes.Count > 0)
            {
                if (string.IsNullOrEmpty(filtro))
                {
                    // Si está vacío, mostramos todo
                    dgvClientes.DataSource = listaTotalClientes;
                }
                else
                {
                    // Filtramos usando LINQ
                    // Buscamos coincidencias en el NOMBRE o en la CÉDULA
                    var listaFiltrada = listaTotalClientes
                        .Where(c => c.Nombre.ToLower().Contains(filtro) ||
                                    c.CedulaRuc.Contains(filtro))
                        .ToList();

                    dgvClientes.DataSource = listaFiltrada;
                }
            }
        }
    }
}
