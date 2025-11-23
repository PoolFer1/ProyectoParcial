using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using proyecto_v1.Networking;
using Newtonsoft.Json;
using proyecto_v1.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;

namespace proyecto_v1
{
    public partial class asiento_contable_list : Form
    {
        public asiento_contable_list()
        {
            InitializeComponent();
        }

        private void asiento_contable_list_Load(object sender, EventArgs e)
        {
            CargarTransacciones();
        }

        private void CargarTransacciones()
        {
            try
            {
                ClientRequest request = new ClientRequest { Comando = "GET_TRANSACCIONES_REPORTE" };
                ServerResponse response = ServerClient.Send(request); // Asegúrate de tener tu clase de envío

                // 1. CORRECCIÓN: Validamos que Exito sea true (Mensaje puede ser null a veces)
                if (response.Exito)
                {
                    // 2. CORRECCIÓN CRÍTICA: Los datos están en 'Payload', no en 'Mensaje'
                    List<dynamic> transacciones = JsonConvert.DeserializeObject<List<dynamic>>(response.Payload);

                    DataTable dt = new DataTable();
                    dt.Columns.Add("IdDet", typeof(int));
                    dt.Columns.Add("Fecha", typeof(string));
                    dt.Columns.Add("Tipo", typeof(string));
                    dt.Columns.Add("Valor", typeof(string)); // O decimal si quieres operar
                    dt.Columns.Add("Descripcion", typeof(string));

                    if (transacciones != null)
                    {
                        foreach (dynamic transaccion in transacciones)
                        {
                            // Nota: Al usar dynamic con Newtonsoft, a veces es mejor acceder como propiedad
                            // Si transaccion["IdDet"] falla, prueba con transaccion.IdDet
                            decimal valorDecimal = Convert.ToDecimal(transaccion["Valor"].ToString());
                            dt.Rows.Add(
                                (int)transaccion["IdDet"],
                                Convert.ToDateTime(transaccion["Fecha"]).ToString("dd/MM/yyyy"),
                                transaccion["Tipo"].ToString(),
                                valorDecimal.ToString("C2"), // Formato moneda
                                transaccion["Descripcion"].ToString()
                            );
                        }
                    }

                    dgvTransacciones.DataSource = dt;
                    dgvTransacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Mejor que AllCells visualmente
                    dgvTransacciones.Visible = true;

                    // Asegúrate de que este panel exista en tu form
                    if (panelBtnEliminar != null) panelBtnEliminar.Visible = true;
                }
                else
                {
                    MessageBox.Show("Error del servidor: " + (response.Mensaje ?? "Sin detalles"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error local: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTransacciones.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTransacciones.SelectedRows[0];
                int idDet = (int)row.Cells["IdDet"].Value;

                if (MessageBox.Show("¿Desea eliminar esta transacción?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        var payloadObj = new { IdDet = idDet };
                        ClientRequest request = new ClientRequest
                        {
                            Comando = "DELETE_TRANSACCION",
                            Payload = JsonConvert.SerializeObject(payloadObj)
                        };

                        ServerResponse response = ServerClient.Send(request);

                        if (response.Exito)
                        {
                            MessageBox.Show("Transacción eliminada exitosamente");
                            CargarTransacciones();
                        }
                        else
                        {
                            MessageBox.Show("Error: " + (response.Mensaje ?? "Error desconocido"));
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una transacción para eliminar");
            }
        }

        private void dgvTransacciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTransacciones.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para generar el reporte", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear PDF
                string fileName = $"AsientoContable_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // Título
                iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                Paragraph title = new Paragraph("ASIENTO CONTABLE", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 10;
                doc.Add(title);

                // Usuario
                iTextSharp.text.Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                string usuarioActual = SesionUsuario.UsuarioActual?.USUARIO_USER ?? "Sistema";
                Paragraph usuario = new Paragraph($"Usuario: {usuarioActual}", normalFont);
                usuario.SpacingAfter = 20;
                doc.Add(usuario);

                // Crear tabla
                PdfPTable table = new PdfPTable(5); // 5 columnas
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 1f, 2f, 2f, 2f, 3f }); // Ancho de columnas

                // Encabezados
                iTextSharp.text.Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                string[] headers = { "ID", "Fecha", "Tipo", "Valor", "Descripción" };
                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, headerFont));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5;
                    table.AddCell(cell);
                }

                // Agregar datos
                foreach (DataGridViewRow row in dgvTransacciones.Rows)
                {
                    if (row.IsNewRow) continue;

                    table.AddCell(new Phrase(row.Cells["IdDet"].Value?.ToString() ?? "", normalFont));
                    table.AddCell(new Phrase(row.Cells["Fecha"].Value?.ToString() ?? "", normalFont));
                    table.AddCell(new Phrase(row.Cells["Tipo"].Value?.ToString() ?? "", normalFont));
                    table.AddCell(new Phrase(row.Cells["Valor"].Value?.ToString() ?? "", normalFont));
                    table.AddCell(new Phrase(row.Cells["Descripcion"].Value?.ToString() ?? "", normalFont));
                }

                doc.Add(table);
                doc.Close();
                writer.Close();

                MessageBox.Show($"Reporte generado exitosamente en el escritorio:\n{fileName}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Abrir el PDF
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
