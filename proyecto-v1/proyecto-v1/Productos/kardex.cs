using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using proyecto_v1.Modelos;
using System.Data;
using System.Net.Sockets;
using System.Text;

namespace proyecto_v1
{

    public partial class kardex : Form
    {
        private List<Kardex> listaTotalKardex = new List<Kardex>();
        public kardex()
        {
            InitializeComponent();
        }

        private void kardex_Load(object sender, EventArgs e)
        {
            dtpFecha.ShowCheckBox = true;
            dtpFecha.Checked = false;
            dataGridView1.ActivarDobleBuffer(true);
            CargarKardex();
        }

        private void CargarKardex()
        {
            string ipServidor = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_KARDEX",
                    Payload = null
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (TcpClient client = new TcpClient(ipServidor, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(requestJson);

                    string responseJson = reader.ReadLine();
                    if (string.IsNullOrEmpty(responseJson)) return;
                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(responseJson);

                    if (response.Exito)
                    {
                        // 3. Deserializar la lista
                        List<Kardex> lista = JsonConvert.DeserializeObject<List<Kardex>>(response.Payload);

                        listaTotalKardex = lista;

                        dataGridView1.SuspendLayout();

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = lista;

                        if (dataGridView1.Columns.Contains("IdKardex")) dataGridView1.Columns["IdKardex"].Visible = false;
                        if (dataGridView1.Columns.Contains("IdProd")) dataGridView1.Columns["IdProd"].Visible = false;
                        if (dataGridView1.Columns.Contains("IdUsuario")) dataGridView1.Columns["IdUsuario"].Visible = false;

                        if (dataGridView1.Columns.Contains("FechaKardex"))
                        {
                            dataGridView1.Columns["FechaKardex"].HeaderText = "FECHA";
                            dataGridView1.Columns["FechaKardex"].DefaultCellStyle.Format = "g";
                        }
                        if (dataGridView1.Columns.Contains("NombreProducto"))
                        {
                            dataGridView1.Columns["NombreProducto"].HeaderText = "PRODUCTO";
                        }
                        if (dataGridView1.Columns.Contains("TipoMovimiento"))
                        {
                            dataGridView1.Columns["TipoMovimiento"].HeaderText = "TIPO";
                        }
                        if (dataGridView1.Columns.Contains("DetalleMovimiento"))
                        {
                            dataGridView1.Columns["DetalleMovimiento"].HeaderText = "DETALLE";
                        }

                        if (dataGridView1.Columns.Contains("Cantidad"))
                        {
                            dataGridView1.Columns["Cantidad"].HeaderText = "CANTIDAD";
                            dataGridView1.Columns["Cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dataGridView1.Columns["Cantidad"].DefaultCellStyle.Format = "N2";
                        }
                        if (dataGridView1.Columns.Contains("PrecioUnitario"))
                        {
                            dataGridView1.Columns["PrecioUnitario"].HeaderText = "PRECIO U.";
                            dataGridView1.Columns["PrecioUnitario"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dataGridView1.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
                        }
                        if (dataGridView1.Columns.Contains("SaldoAnterior"))
                        {
                            dataGridView1.Columns["SaldoAnterior"].HeaderText = "S. ANTERIOR";
                            dataGridView1.Columns["SaldoAnterior"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dataGridView1.Columns["SaldoAnterior"].DefaultCellStyle.Format = "N2";
                        }
                        if (dataGridView1.Columns.Contains("SaldoActual"))
                        {
                            dataGridView1.Columns["SaldoActual"].HeaderText = "SALDO ACTUAL";
                            dataGridView1.Columns["SaldoActual"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dataGridView1.Columns["SaldoActual"].DefaultCellStyle.Format = "N2";
                            dataGridView1.Columns["SaldoActual"].DefaultCellStyle.BackColor = Color.LightYellow; // Resaltar
                            dataGridView1.Columns["SaldoActual"].DefaultCellStyle.Font = new System.Drawing.Font(dataGridView1.Font, FontStyle.Bold);
                        }

                        // F. Ajuste de columnas RÁPIDO (DisplayedCells es mucho más rápido que AllCells)
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                        // G. Reanudar el pintado (Se muestra todo de golpe)
                        dataGridView1.ResumeLayout();
                    }
                    else
                    {
                        MessageBox.Show("El servidor respondió con error: " + response.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SocketException)
            {
                MessageBox.Show("No se pudo conectar con el servidor. Verifique que esté encendido.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //filtros
        private void AplicarFiltros()
        {
            if (listaTotalKardex == null) return;

            var resultado = listaTotalKardex.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                resultado = resultado.Where(k => k.NombreProducto.ToLower().Contains(txtProducto.Text.ToLower()));
            }

            if (dtpFecha.Checked)
            {
                resultado = resultado.Where(k => k.FechaKardex.Date == dtpFecha.Value.Date);
            }

            dataGridView1.DataSource = resultado.ToList();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtProducto.Clear();
            dtpFecha.Checked = false;
            CargarKardex();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;

            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = $"Reporte_Kardex_{DateTime.Now:ddMMyyyy}.pdf";
            savefile.Filter = "PDF Files|*.pdf";

            if (savefile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Document pdfDoc = new Document(PageSize.LETTER.Rotate(), 10, 10, 10, 10);
                    PdfWriter.GetInstance(pdfDoc, new FileStream(savefile.FileName, FileMode.Create));
                    pdfDoc.Open();

                    // Título
                    Paragraph titulo = new Paragraph("MOVIMIENTOS DE KARDEX", FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD));
                    titulo.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(titulo);
                    pdfDoc.Add(new Paragraph(" ")); // Espacio

                    // Tabla
                    PdfPTable pdfTable = new PdfPTable(dataGridView1.Columns.GetColumnCount(DataGridViewElementStates.Visible));
                    pdfTable.WidthPercentage = 100;

                    // Encabezados
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (!col.Visible) continue;
                        PdfPCell cell = new PdfPCell(new Phrase(col.HeaderText, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                        cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        pdfTable.AddCell(cell);
                    }

                    // Datos
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (!cell.OwningColumn.Visible) continue;
                            string valor = cell.Value?.ToString() ?? "";

                            // Alineación derecha para números
                            int alineacion = Element.ALIGN_LEFT;
                            if (decimal.TryParse(valor, out _)) alineacion = Element.ALIGN_RIGHT;

                            PdfPCell pdfCell = new PdfPCell(new Phrase(valor, FontFactory.GetFont("Arial", 8)));
                            pdfCell.HorizontalAlignment = alineacion;
                            pdfTable.AddCell(pdfCell);
                        }
                    }

                    pdfDoc.Add(pdfTable);
                    pdfDoc.Close();
                    MessageBox.Show("PDF Generado con éxito.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message);
                }
            }
        }

        private void txtProducto_TextChanged_1(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpFecha_ValueChanged_1(object sender, EventArgs e)
        {
            AplicarFiltros();
        }


    }
}
