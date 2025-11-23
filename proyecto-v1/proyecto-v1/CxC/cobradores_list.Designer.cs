namespace proyecto_v1
{
    partial class cobradores_list
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvCobradores;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Panel panelButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCobradores = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnRefrescar = new Button();
            panelButtons = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvCobradores).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCobradores
            // 
            dgvCobradores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCobradores.Location = new Point(8, 80);
            dgvCobradores.Name = "dgvCobradores";
            dgvCobradores.Size = new Size(768, 300);
            dgvCobradores.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(10, 16);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(180, 36);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "CREAR";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Enabled = false;
            btnEditar.Location = new Point(8, 392);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(140, 36);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "MODIFICAR";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Visible = false;
            // 
            // btnEliminar
            // 
            btnEliminar.Enabled = false;
            btnEliminar.Location = new Point(160, 392);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 36);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Visible = false;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(580, 16);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(196, 36);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "VER REPORTE";
            btnRefrescar.UseVisualStyleBackColor = true;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnNuevo);
            panelButtons.Controls.Add(btnRefrescar);
            panelButtons.Dock = DockStyle.Top;
            panelButtons.Location = new Point(0, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(8);
            panelButtons.Size = new Size(784, 64);
            panelButtons.TabIndex = 0;
            panelButtons.Paint += panelButtons_Paint;
            // 
            // cobradores_list
            // 
            ClientSize = new Size(784, 441);
            Controls.Add(panelButtons);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvCobradores);
            Name = "cobradores_list";
            Text = "Cobradores";
            Load += cobradores_list_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvCobradores).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
