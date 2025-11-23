using System;
using System.Linq;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace proyecto_v1
{
    public partial class pagos_cobros : Form
    {
        public pagos_cobros()
        {
            InitializeComponent();
            CargarClientes();
            CargarDeudasPendientes();
        }

        private void CargarClientes()
        {
            var reqClientes = new ClientRequest { Comando = "GET_CLIENTES", Payload = "{}" };
            var respClientes = ServerClient.Send(reqClientes);
            if (respClientes.Exito)
            {
                var clientes = JArray.Parse(respClientes.Payload);
                cmbCliente.Items.Add(new { IdCliente = 0, Nombre = "TODOS" });
                foreach (var cliente in clientes)
                {
                    cmbCliente.Items.Add(cliente.ToObject<dynamic>());
                }
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.SelectedIndex = 0;
            }
        }

        private void CargarDeudasPendientes()
        {
            try
            {
                var req = new ClientRequest { Comando = "GET_DEUDAS_PENDIENTES", Payload = "{}" };
                var resp = ServerClient.Send(req);
                if (resp.Exito)
                {
                    var deudas = JArray.Parse(resp.Payload);
                    dgvDeudas.DataSource = deudas.ToObject<System.Collections.Generic.List<dynamic>>();
                    
                    try
                    {
                        // Configurar columnas visibles
                        if (dgvDeudas.Columns.Count > 0)
                        {
                            if (dgvDeudas.Columns.Contains("IdDeuda"))
                            {
                                dgvDeudas.Columns["IdDeuda"].HeaderText = "ID";
                                dgvDeudas.Columns["IdDeuda"].Width = 50;
                            }
                            if (dgvDeudas.Columns.Contains("ClienteNombre"))
                            {
                                dgvDeudas.Columns["ClienteNombre"].HeaderText = "CLIENTE";
                                dgvDeudas.Columns["ClienteNombre"].Width = 150;
                            }
                            if (dgvDeudas.Columns.Contains("NumeroFactura"))
                            {
                                dgvDeudas.Columns["NumeroFactura"].HeaderText = "FACTURA";
                                dgvDeudas.Columns["NumeroFactura"].Width = 100;
                            }
                            if (dgvDeudas.Columns.Contains("MontoDeuda"))
                            {
                                dgvDeudas.Columns["MontoDeuda"].HeaderText = "MONTO TOTAL";
                                dgvDeudas.Columns["MontoDeuda"].DefaultCellStyle.Format = "C2";
                            }
                            if (dgvDeudas.Columns.Contains("SaldoPendiente"))
                            {
                                dgvDeudas.Columns["SaldoPendiente"].HeaderText = "SALDO PENDIENTE";
                                dgvDeudas.Columns["SaldoPendiente"].DefaultCellStyle.Format = "C2";
                            }
                            if (dgvDeudas.Columns.Contains("FechaRegistro"))
                            {
                                dgvDeudas.Columns["FechaRegistro"].HeaderText = "FECHA";
                                dgvDeudas.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";
                            }
                            if (dgvDeudas.Columns.Contains("Descripcion"))
                            {
                                dgvDeudas.Columns["Descripcion"].HeaderText = "DESCRIPCIÓN";
                                dgvDeudas.Columns["Descripcion"].Width = 200;
                            }
                            
                            // Ocultar columnas no necesarias
                            if (dgvDeudas.Columns.Contains("IdCliente"))
                                dgvDeudas.Columns["IdCliente"].Visible = false;
                            if (dgvDeudas.Columns.Contains("IdCuenta"))
                                dgvDeudas.Columns["IdCuenta"].Visible = false;
                            if (dgvDeudas.Columns.Contains("Estado"))
                                dgvDeudas.Columns["Estado"].Visible = false;
                            if (dgvDeudas.Columns.Contains("NumeroCuenta"))
                                dgvDeudas.Columns["NumeroCuenta"].Visible = false;
                        }
                    }
                    catch
                    {
                        // Ignorar errores de formato de columnas, los datos ya están cargados
                    }
                }
                else
                {
                    MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar deudas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || Convert.ToInt32(cmbCliente.SelectedValue) == 0)
            {
                CargarDeudasPendientes();
            }
            else
            {
                int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                var req = new ClientRequest 
                { 
                    Comando = "GET_DEUDAS_POR_CLIENTE", 
                    Payload = JsonConvert.SerializeObject(new { IdCliente = idCliente }) 
                };
                var resp = ServerClient.Send(req);
                if (resp.Exito)
                {
                    var deudas = JArray.Parse(resp.Payload);
                    dgvDeudas.DataSource = deudas.ToObject<System.Collections.Generic.List<dynamic>>();
                }
                else
                {
                    MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDeudas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una deuda para cobrar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = dgvDeudas.SelectedRows[0];
                int idDeuda = Convert.ToInt32(row.Cells["IdDeuda"].Value);
                decimal saldoPendiente = Convert.ToDecimal(row.Cells["SaldoPendiente"].Value);
                int idCuenta = Convert.ToInt32(row.Cells["IdCuenta"].Value);
                string cliente = row.Cells["ClienteNombre"].Value?.ToString() ?? "Cliente";

                // Confirmar cobro total
                var confirmResult = MessageBox.Show(
                    $"¿Confirma el cobro total de {saldoPendiente:C2} del cliente {cliente}?",
                    "Confirmar Cobro",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                    return;

                // Enviar cobro al servidor (cobro total = saldo pendiente)
                var cobro = new
                {
                    IdDeuda = idDeuda,
                    IdCuenta = idCuenta,
                    MontoCobrado = saldoPendiente
                };

                var request = new ClientRequest
                {
                    Comando = "COBRAR_DEUDA",
                    Payload = JsonConvert.SerializeObject(cobro)
                };

                var resp = ServerClient.Send(request);
                if (resp.Exito)
                {
                    MessageBox.Show("Cobro registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDeudasPendientes();
                }
                else
                {
                    MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar cobro: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
