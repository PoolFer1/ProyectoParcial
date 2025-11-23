using System;
using System.Collections.Generic;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class cobradores_list : Form
    {
        public cobradores_list()
        {
            InitializeComponent();
            btnRefrescar.Click += BtnRefrescar_Click;
            btnNuevo.Click += BtnNuevo_Click;
            dgvCobradores.SelectionChanged += DgvCobradores_SelectionChanged;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            dgvCobradores.Visible = false;
            btnEditar.Visible = false;
            btnEliminar.Visible = false;
        }

        private void DgvCobradores_SelectionChanged(object? sender, EventArgs e)
        {
            var has = dgvCobradores.CurrentRow != null;
            btnEditar.Enabled = has;
            btnEliminar.Enabled = has;
        }

        private void BtnRefrescar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!dgvCobradores.Visible)
                {
                    CargarCobradores();
                    var clientW = this.ClientSize.Width;
                    var clientH = this.ClientSize.Height;
                    dgvCobradores.Left = 8;
                    dgvCobradores.Width = Math.Max(200, clientW - 16);
                    dgvCobradores.Dock = System.Windows.Forms.DockStyle.None;
                    dgvCobradores.Top = panelButtons.Bottom + 160;
                    dgvCobradores.Height = Math.Max(120, clientH / 2);
                    dgvCobradores.Visible = true;

                    btnEditar.Visible = true;
                    btnEliminar.Visible = true;
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;

                    var btnTop = dgvCobradores.Bottom + 8;
                    btnEditar.Top = btnTop;
                    btnEliminar.Top = btnTop;
                    btnEditar.Left = dgvCobradores.Left + 8;
                    btnEliminar.Left = btnEditar.Right + 8;
                }
                else
                {
                    dgvCobradores.Visible = false;
                    btnEditar.Visible = false;
                    btnEliminar.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            try
            {
                var frm = new cobradores_insert();
                if (this.MdiParent != null) frm.MdiParent = this.MdiParent;
                frm.FormClosed += (s, args) => CargarCobradores();
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir formulario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (dgvCobradores.CurrentRow == null) return;
            var drv = dgvCobradores.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (drv == null) return;

            try
            {
                var dict = new System.Collections.Generic.Dictionary<string, object?>();
                foreach (System.Data.DataColumn col in drv.Row.Table.Columns)
                {
                    dict[col.ColumnName] = drv.Row[col] is DBNull ? null : drv.Row[col];
                }

                using var frm = new cobradores_insert(dict);
                var dr = frm.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    CargarCobradores();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al preparar edición: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvCobradores.CurrentRow == null) return;
            var drv = dgvCobradores.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (drv == null) return;

            if (!drv.Row.Table.Columns.Contains("IdCobrador"))
            {
                MessageBox.Show("No se encontró el identificador del cobrador para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(drv.Row["IdCobrador"]?.ToString(), out var id))
            {
                MessageBox.Show("Id de cobrador inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show("Confirma eliminar el cobrador seleccionado?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var req = new ClientRequest { Comando = "CC_COBRADOR_ELIMINAR", Payload = id.ToString() };
            var resp = ServerClient.Send(req);
            if (resp != null && resp.Exito)
            {
                CargarCobradores();
            }
            else
            {
                MessageBox.Show(resp?.Mensaje ?? "Error al eliminar cobrador", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCobradores()
        {
            try
            {
                var creq = new ClientRequest { Comando = "CC_COBRADOR_LISTAR", Payload = "" };
                var resp = ServerClient.Send(creq);
                if (!resp.Exito)
                {
                    MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var arr = Newtonsoft.Json.Linq.JArray.Parse(resp.Payload);
                var list = arr.ToObject<List<Dictionary<string, object>>>() ?? new List<Dictionary<string, object>>();

                var dt = new System.Data.DataTable();
                if (list.Count > 0)
                {
                    foreach (var k in list[0].Keys)
                    {
                        dt.Columns.Add(k, typeof(string));
                    }
                }

                foreach (var dict in list)
                {
                    var row = dt.NewRow();
                    foreach (var col in dt.Columns)
                    {
                        var name = ((System.Data.DataColumn)col).ColumnName;
                        if (dict.ContainsKey(name)) row[name] = dict[name]?.ToString() ?? string.Empty;
                        else row[name] = string.Empty;
                    }
                    dt.Rows.Add(row);
                }

                dgvCobradores.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cobradores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cobradores_list_Load_1(object sender, EventArgs e)
        {
            CargarCobradores();
        }
    }
}
