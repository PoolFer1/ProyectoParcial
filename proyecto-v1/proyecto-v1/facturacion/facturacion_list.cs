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

using iText = iTextSharp.text;
using iTextPdf = iTextSharp.text.pdf;
using iTextDraw = iTextSharp.text.pdf.draw;

namespace proyecto_v1.facturacion
{
    public partial class facturacion_list : Form
    {
        public facturacion_list()
        {
            InitializeComponent();
        }

        private void facturacion_list_Load(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Now;
            dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
            dtpHasta.Value = hoy;

            ConfigurarGrid();
            CargarFacturas();
            CargarCombos(); // <--- NUEVO: Cargar filtros
        }

        private void CargarCombos()
        {
            // 1. CARGAR FORMAS DE PAGO
            cmbFormaPago.Items.Clear();
            cmbFormaPago.Items.Add("TODAS");
            cmbFormaPago.Items.Add("Efectivo");
            cmbFormaPago.Items.Add("Credito");
            cmbFormaPago.Items.Add("Transferencia");
            cmbFormaPago.Items.Add("Tarjeta");
            cmbFormaPago.SelectedIndex = 0; // Seleccionar 'TODAS'

            // 2. CARGAR CLIENTES (Necesitas tener un comando GET_CLIENTES en el server)
            // Si no lo tienes, tendrás que crearlo, o por ahora probamos solo con pagos.
            CargarClientesServidor();
        }

        private void CargarClientesServidor()
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                // Enviamos el comando para obtener solo clientes con historial de compras
                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_CLIENTES_COMBO",
                    Payload = ""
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
                        var response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);

                        if (response.Exito)
                        {
                            // A. Deserializamos la lista de clientes
                            // Usamos la clase auxiliar 'ClienteComboItem' definida abajo
                            var lista = JsonConvert.DeserializeObject<List<ClienteComboItem>>(response.Payload);

                            // B. Insertamos la opción "TODOS" al inicio (ID = 0)
                            lista.Insert(0, new ClienteComboItem
                            {
                                IdCliente = 0,
                                Nombre = "TODOS LOS CLIENTES"
                            });

                            // C. Asignamos al ComboBox
                            cmbCliente.DataSource = lista;
                            cmbCliente.DisplayMember = "Nombre";    // Lo que ve el usuario
                            cmbCliente.ValueMember = "IdCliente";   // El valor real (ID)

                            // Seleccionamos "TODOS" por defecto
                            cmbCliente.SelectedIndex = 0;
                        }
                        else
                        {
                            MessageBox.Show("Error cargando clientes: " + response.Mensaje);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar para cargar clientes: " + ex.Message);
            }
        }

        private void ConfigurarGrid()
        {
            // 1. Configuración visual básica para que se vea limpio
            dgvFacturas.AutoGenerateColumns = false;
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.ReadOnly = true;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 2. Limpiamos columnas anteriores por seguridad
            dgvFacturas.Columns.Clear();

            // ==========================================================
            // DEFINICIÓN DE COLUMNAS (IMPORTANTE: Propiedad Name)
            // ==========================================================

            // 1. ID (Oculto pero vital para Anular/Eliminar)
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdFactura",
                Name = "IdFactura",   // <--- OBLIGATORIO para que Cells["IdFactura"] funcione
                Visible = false
            });

            // 2. NÚMERO
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Numero",
                Name = "Numero",
                HeaderText = "N° Factura",
                Width = 100
            });

            // 3. CLIENTE
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cliente",
                Name = "Cliente",
                HeaderText = "Cliente",
                Width = 200
            });

            // 4. FECHA
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",
                Name = "Fecha",
                HeaderText = "Fecha",
                Width = 80
            });

            // 5. FORMA DE PAGO
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FormaPago",
                Name = "FormaPago",
                HeaderText = "Pago",
                Width = 80
            });

            // 6. ESTADO (Para validar si ya está anulada)
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                Name = "Estado",      // <--- OBLIGATORIO para validar Cells["Estado"]
                HeaderText = "Estado",
                Width = 70
            });

            // 7. TOTAL (Para sumar el Label)
            var colTotal = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Total",
                Name = "Total",       // <--- OBLIGATORIO para Cells["Total"]
                HeaderText = "Total",
                Width = 80
            };
            colTotal.DefaultCellStyle.Format = "C2"; // Formato Moneda
            dgvFacturas.Columns.Add(colTotal);
        }

        private void CargarFacturas()
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                // RECUPERAR FILTROS
                int idClienteFiltro = 0;

                // Si usas DataSource con objetos Cliente:
                if (cmbCliente.SelectedValue != null && int.TryParse(cmbCliente.SelectedValue.ToString(), out int id))
                {
                    idClienteFiltro = id;
                }
                // Si el combo está vacío o es texto simple, mandamos 0 (Todos)

                string pagoFiltro = cmbFormaPago.Text;
                if (pagoFiltro == "") pagoFiltro = "TODAS";

                // PREPARAR PAYLOAD CON 4 DATOS
                var payloadObj = new
                {
                    Desde = dtpDesde.Value,
                    Hasta = dtpHasta.Value,
                    IdCliente = idClienteFiltro,
                    FormaPago = pagoFiltro
                };

                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_FACTURAS_REPORTE",
                    Payload = JsonConvert.SerializeObject(payloadObj)
                };

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(JsonConvert.SerializeObject(request));
                    string jsonResponse = reader.ReadLine();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        var response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);
                        if (response.Exito)
                        {
                            var lista = JsonConvert.DeserializeObject<List<dynamic>>(response.Payload);
                            dgvFacturas.DataSource = lista;
                            CalcularTotalVisual();

                            if (lista.Count == 0) MessageBox.Show("No se encontraron registros.");
                        }
                        else { MessageBox.Show(response.Mensaje); }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void CalcularTotalVisual()
        {
            decimal totalSuma = 0;

            foreach (DataGridViewRow row in dgvFacturas.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    totalSuma += Convert.ToDecimal(row.Cells["Total"].Value);
                }
            }

            lblTotalReporte.Text = totalSuma.ToString("C2");
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            facturacion_insert frm = new facturacion_insert();
            frm.ShowDialog();
            CargarFacturas();
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0) return;
            MessageBox.Show("Funcionalidad de anular pendiente de implementar.");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 1. Validar selección
            if (dgvFacturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una factura para anular.");
                return;
            }
            int idFactura = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["IdFactura"].Value);
            string estado = dgvFacturas.SelectedRows[0].Cells["Estado"].Value.ToString();

            if (estado == "Anulada")
            {
                MessageBox.Show("Esta factura ya está anulada.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de anular esta factura? \nSe devolverán los productos al stock.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                AnularFacturaServidor(idFactura);
            }
        }

        private void AnularFacturaServidor(int id)
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "ANULAR_FACTURA",
                    Payload = id.ToString()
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
                        var response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);
                        MessageBox.Show(response.Mensaje);

                        if (response.Exito)
                        {
                            CargarFacturas(); // Refrescar la lista para ver el cambio de estado
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al anular: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la lista para exportar.");
                return;
            }

            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = "Reporte_Ventas_" + DateTime.Now.ToString("ddMMyyyy") + ".pdf";
            savefile.Filter = "PDF Files|*.pdf";

            if (savefile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Crear Documento Horizontal (A4 Rotate) para que quepan las columnas
                    iText.Document doc = new iText.Document(iText.PageSize.A4.Rotate(), 10, 10, 10, 10);
                    iTextPdf.PdfWriter.GetInstance(doc, new FileStream(savefile.FileName, FileMode.Create));
                    doc.Open();

                    // Títulos
                    iText.Font fontTitulo = iText.FontFactory.GetFont(iText.FontFactory.HELVETICA_BOLD, 16);
                    iText.Font fontNormal = iText.FontFactory.GetFont(iText.FontFactory.HELVETICA, 9);

                    doc.Add(new iText.Paragraph("REPORTE GENERAL DE VENTAS", fontTitulo) { Alignment = iText.Element.ALIGN_CENTER });
                    doc.Add(new iText.Paragraph($"Desde: {dtpDesde.Value.ToShortDateString()}  Hasta: {dtpHasta.Value.ToShortDateString()}", fontNormal) { Alignment = iText.Element.ALIGN_CENTER });
                    doc.Add(new iText.Chunk("\n"));

                    // Tabla PDF (Contamos las columnas visibles del Grid)
                    iTextPdf.PdfPTable pdfTable = new iTextPdf.PdfPTable(dgvFacturas.Columns.Count - 1); // Restamos 1 si IdFactura está oculto
                    pdfTable.WidthPercentage = 100;

                    // Cabeceras
                    foreach (DataGridViewColumn column in dgvFacturas.Columns)
                    {
                        if (column.Visible) // Solo exportamos lo visible
                        {
                            iTextPdf.PdfPCell cell = new iTextPdf.PdfPCell(new iText.Phrase(column.HeaderText, fontNormal));
                            cell.BackgroundColor = new iText.BaseColor(240, 240, 240);
                            pdfTable.AddCell(cell);
                        }
                    }

                    // Filas
                    foreach (DataGridViewRow row in dgvFacturas.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvFacturas.Columns[cell.ColumnIndex].Visible)
                            {
                                string valor = cell.Value == null ? "" : cell.Value.ToString();
                                // Si es la columna total, usamos FormattedValue para el signo $
                                if (dgvFacturas.Columns[cell.ColumnIndex].Name == "Total")
                                    valor = cell.FormattedValue.ToString();

                                pdfTable.AddCell(new iText.Phrase(valor, fontNormal));
                            }
                        }
                    }

                    doc.Add(pdfTable);

                    // Total Final
                    doc.Add(new iText.Chunk("\n"));
                    doc.Add(new iText.Paragraph("TOTAL VENTAS: " + lblTotalReporte.Text, fontTitulo) { Alignment = iText.Element.ALIGN_RIGHT });

                    doc.Close();
                    MessageBox.Show("Reporte generado exitosamente.");
                    System.Diagnostics.Process.Start(savefile.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar PDF: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una factura para ver detalle.");
                return;
            }

            try
            {
                int idFactura = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["IdFactura"].Value);
                string numero = dgvFacturas.SelectedRows[0].Cells["Numero"].Value.ToString();

                string cliente = dgvFacturas.SelectedRows[0].Cells["Cliente"].Value.ToString();
                string fecha = dgvFacturas.SelectedRows[0].Cells["Fecha"].Value.ToString();
                string pago = dgvFacturas.SelectedRows[0].Cells["FormaPago"].Value.ToString(); // Ojo: revisa si tu columna se llama "FormaPago" o "Pago"

                string total = dgvFacturas.SelectedRows[0].Cells["Total"].FormattedValue.ToString();

                VerDetalleServidor(idFactura, numero, cliente, fecha, pago, total);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error leyendo datos de la tabla. Verifique los nombres de las columnas.\n" + ex.Message);
            }
        }

        private void VerDetalleServidor(int id, string num, string cli, string fec, string pag, string tot)
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_DETALLE_FACTURA",
                    Payload = id.ToString() // Al servidor solo le importa el ID para buscar productos
                };

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(JsonConvert.SerializeObject(request));
                    string jsonResponse = reader.ReadLine();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        var response = JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);

                        if (response.Exito)
                        {
                            var listaDetalles = JsonConvert.DeserializeObject<List<dynamic>>(response.Payload);

                            // 3. ABRIR FORMULARIO PASANDO TODOS LOS DATOS
                            factura_detalle frm = new factura_detalle(num, cli, fec, pag, tot, listaDetalles);
                            frm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Error: " + response.Mensaje);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
        private void dgvFacturas_DoubleClick(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una factura para ver detalle.");
                return;
            }

            try
            {
                int idFactura = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["IdFactura"].Value);
                string numero = dgvFacturas.SelectedRows[0].Cells["Numero"].Value.ToString();

                string cliente = dgvFacturas.SelectedRows[0].Cells["Cliente"].Value.ToString();
                string fecha = dgvFacturas.SelectedRows[0].Cells["Fecha"].Value.ToString();
                string pago = dgvFacturas.SelectedRows[0].Cells["FormaPago"].Value.ToString(); // Ojo: revisa si tu columna se llama "FormaPago" o "Pago"

                string total = dgvFacturas.SelectedRows[0].Cells["Total"].FormattedValue.ToString();

                VerDetalleServidor(idFactura, numero, cliente, fecha, pago, total);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error leyendo datos de la tabla. Verifique los nombres de las columnas.\n" + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CargarFacturas();
            CargarCombos();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarFacturas();
        }

        private void cmbFormaPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarFacturas();
        }
    }
}
public class ClienteComboItem
{
    public int IdCliente { get; set; }
    public string Nombre { get; set; } // Este nombre debe coincidir con lo que envía el DAL
}