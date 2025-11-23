using proyecto_v1.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText = iTextSharp.text;
using iTextPdf = iTextSharp.text.pdf;
using iTextDraw = iTextSharp.text.pdf.draw;

namespace proyecto_v1.facturacion
{
    public partial class factura_detalle : Form
    {
        public factura_detalle(string numero, string cliente, string fecha, string pago, string total, List<dynamic> productos)
        {
            InitializeComponent();
            this.Text = "Consulta de Factura";

            // Llenar campos visuales (con validación por si borraste alguno)
            if (txtNumero != null) txtNumero.Text = numero;
            if (txtCliente != null) txtCliente.Text = cliente;
            if (txtFecha != null) txtFecha.Text = fecha;
            if (txtFormaPago != null) txtFormaPago.Text = pago;
            if (lblTotal != null) lblTotal.Text = total;

            ConfigurarGrid();
            dgvDetalle.DataSource = productos;
        }
        public factura_detalle() { InitializeComponent(); }
        private void ConfigurarGrid()
        {
            dgvDetalle.AutoGenerateColumns = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvDetalle.Columns.Clear();

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Producto",
                Name = "Producto",   
                HeaderText = "Producto"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cantidad",
                Name = "Cantidad", 
                HeaderText = "Cant",
                Width = 60
            });

            var colPrecio = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Precio",
                Name = "Precio",
                HeaderText = "Precio",
                Width = 80
            };
            colPrecio.DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns.Add(colPrecio);

            var colSub = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                Name = "Subtotal", 
                HeaderText = "Subtotal",
                Width = 90
            };
            colSub.DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns.Add(colSub);
        }

        private void CalcularTotal(List<dynamic> productos)
        {
            decimal total = 0;
            foreach (var item in productos)
            {
                try
                {
                    string subStr = item.Subtotal.ToString();
                    total += decimal.Parse(subStr);
                }
                catch { }
            }
            lblTotalDetalle.Text = total.ToString("C2");
        }


        private void factura_detalle_Load(object sender, EventArgs e)
        {

        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = "Factura_" + (txtNumero != null ? txtNumero.Text : "000") + ".pdf";
            savefile.Filter = "PDF Files|*.pdf";

            if (savefile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    iText.Document doc = new iText.Document(iText.PageSize.A4, 25, 25, 25, 25);
                    iTextPdf.PdfWriter writer = iTextPdf.PdfWriter.GetInstance(doc, new FileStream(savefile.FileName, FileMode.Create));

                    doc.Open();

                    iText.Font fuenteTitulo = iText.FontFactory.GetFont(iText.FontFactory.HELVETICA_BOLD, 18, iText.BaseColor.BLACK);
                    iText.Font fuenteNegrita = iText.FontFactory.GetFont(iText.FontFactory.HELVETICA_BOLD, 10, iText.BaseColor.BLACK);
                    iText.Font fuenteNormal = iText.FontFactory.GetFont(iText.FontFactory.HELVETICA, 10, iText.BaseColor.BLACK);

                    iText.Paragraph empresa = new iText.Paragraph("GRUPO 5 S.A.", fuenteTitulo);
                    empresa.Alignment = iText.Element.ALIGN_CENTER;
                    doc.Add(empresa);

                    doc.Add(new iText.Paragraph("RUC: 1799999999001", fuenteNormal) { Alignment = iText.Element.ALIGN_CENTER });
                    doc.Add(new iText.Paragraph("Dirección: Av. Siempre Viva 123", fuenteNormal) { Alignment = iText.Element.ALIGN_CENTER });
                    doc.Add(new iText.Chunk("\n"));

                    iTextDraw.LineSeparator linea = new iTextDraw.LineSeparator(1f, 100f, iText.BaseColor.GRAY, iText.Element.ALIGN_CENTER, -1);
                    doc.Add(linea);
                    doc.Add(new iText.Chunk("\n"));

                    iTextPdf.PdfPTable tablaDatos = new iTextPdf.PdfPTable(2);
                    tablaDatos.WidthPercentage = 100;
                    iTextPdf.PdfPCell celdaCli = new iTextPdf.PdfPCell();
                    celdaCli.Border = 0;
                    celdaCli.AddElement(new iText.Paragraph("CLIENTE: " + txtCliente.Text, fuenteNegrita));
                    celdaCli.AddElement(new iText.Paragraph("FECHA: " + txtFecha.Text, fuenteNormal));
                    tablaDatos.AddCell(celdaCli);

                    iTextPdf.PdfPCell celdaFac = new iTextPdf.PdfPCell();
                    celdaFac.Border = 0;
                    celdaFac.HorizontalAlignment = iText.Element.ALIGN_RIGHT;
                    celdaFac.AddElement(new iText.Paragraph("FACTURA N°: " + txtNumero.Text, fuenteTitulo));
                    celdaFac.AddElement(new iText.Paragraph("PAGO: " + txtFormaPago.Text, fuenteNormal));
                    tablaDatos.AddCell(celdaFac);

                    doc.Add(tablaDatos);
                    doc.Add(new iText.Chunk("\n"));

                    iTextPdf.PdfPTable tablaProd = new iTextPdf.PdfPTable(4);
                    tablaProd.WidthPercentage = 100;
                    float[] anchos = new float[] { 40f, 15f, 20f, 25f };
                    tablaProd.SetWidths(anchos);

                    string[] headers = { "PRODUCTO", "CANT", "PRECIO", "SUBTOTAL" };
                    foreach (string h in headers)
                    {
                        iTextPdf.PdfPCell celdaH = new iTextPdf.PdfPCell(new iText.Phrase(h, fuenteNegrita));
                        celdaH.BackgroundColor = new iText.BaseColor(240, 240, 240);
                        celdaH.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                        celdaH.Padding = 5;
                        tablaProd.AddCell(celdaH);
                    }

                    foreach (DataGridViewRow row in dgvDetalle.Rows)
                    {
                        tablaProd.AddCell(new iTextPdf.PdfPCell(new iText.Phrase(row.Cells["Producto"].Value.ToString(), fuenteNormal)) { Padding = 5 });

                        iTextPdf.PdfPCell cCant = new iTextPdf.PdfPCell(new iText.Phrase(row.Cells["Cantidad"].Value.ToString(), fuenteNormal));
                        cCant.HorizontalAlignment = iText.Element.ALIGN_CENTER;
                        tablaProd.AddCell(cCant);

                        string precio = row.Cells["Precio"].FormattedValue.ToString();
                        iTextPdf.PdfPCell cPrec = new iTextPdf.PdfPCell(new iText.Phrase(precio, fuenteNormal));
                        cPrec.HorizontalAlignment = iText.Element.ALIGN_RIGHT;
                        tablaProd.AddCell(cPrec);

                        string sub = row.Cells["Subtotal"].FormattedValue.ToString();
                        iTextPdf.PdfPCell cSub = new iTextPdf.PdfPCell(new iText.Phrase(sub, fuenteNormal));
                        cSub.HorizontalAlignment = iText.Element.ALIGN_RIGHT;
                        tablaProd.AddCell(cSub);
                    }

                    doc.Add(tablaProd);

                    doc.Add(new iText.Chunk("\n"));
                    iText.Paragraph totalPara = new iText.Paragraph("TOTAL A PAGAR: " + lblTotal.Text, fuenteTitulo);
                    totalPara.Alignment = iText.Element.ALIGN_RIGHT;
                    doc.Add(totalPara);

                    doc.Close();
                    writer.Close();

                    MessageBox.Show("PDF Generado con éxito.");
                    try { System.Diagnostics.Process.Start(savefile.FileName); } catch { }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar PDF: " + ex.Message);
                }
            }
        }
    }
}
