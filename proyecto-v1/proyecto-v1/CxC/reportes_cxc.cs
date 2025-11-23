using System;
using System.Data;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json.Linq;

namespace proyecto_v1
{
    public partial class reportes_cxc : Form
    {
        private DataGridView dgvReporte;
        private Button btnEstadoCuenta;
        private Button btnRecaudacion;

        public reportes_cxc()
        {
            InitializeComponent();
            dgvReporte.Visible = false;
        }

        private void btnEstadoCuenta_Click(object sender, EventArgs e)
        {
            var request = new ClientRequest
            {
                Comando = "CC_REPORTE_ESTADO_CUENTA",
                Payload = "{}"
            };

            var resp = ServerClient.Send(request);
            if (resp.Exito)
            {
                var jsonArray = JArray.Parse(resp.Payload);
                if (jsonArray.Count > 0)
                {
                    DataTable dt = new DataTable();
                    var firstItem = jsonArray[0] as JObject;
                    foreach (var prop in firstItem.Properties())
                    {
                        dt.Columns.Add(prop.Name);
                    }

                    foreach (var item in jsonArray)
                    {
                        var row = dt.NewRow();
                        foreach (var prop in (item as JObject).Properties())
                        {
                            row[prop.Name] = prop.Value.ToString();
                        }
                        dt.Rows.Add(row);
                    }

                    dgvReporte.DataSource = dt;
                    dgvReporte.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecaudacion_Click(object sender, EventArgs e)
        {
            var request = new ClientRequest
            {
                Comando = "CC_REPORTE_RECAUDACION",
                Payload = "{}"
            };

            var resp = ServerClient.Send(request);
            if (resp.Exito)
            {
                var jsonArray = JArray.Parse(resp.Payload);
                if (jsonArray.Count > 0)
                {
                    DataTable dt = new DataTable();
                    var firstItem = jsonArray[0] as JObject;
                    foreach (var prop in firstItem.Properties())
                    {
                        dt.Columns.Add(prop.Name);
                    }

                    foreach (var item in jsonArray)
                    {
                        var row = dt.NewRow();
                        foreach (var prop in (item as JObject).Properties())
                        {
                            row[prop.Name] = prop.Value.ToString();
                        }
                        dt.Rows.Add(row);
                    }

                    dgvReporte.DataSource = dt;
                    dgvReporte.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
