namespace proyecto_v1
{
    partial class asiento_contable_list
    {
        private System.ComponentModel.IContainer components = null;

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
            panelButtons = new Panel();
            btnVerReporte = new Button();
            dgvTransacciones = new DataGridView();
            panelBtnEliminar = new Panel();
            btnEliminar = new Button();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).BeginInit();
            panelBtnEliminar.SuspendLayout();
            SuspendLayout();
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.Gainsboro;
            panelButtons.Controls.Add(btnVerReporte);
            panelButtons.Dock = DockStyle.Top;
            panelButtons.Location = new Point(0, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(800, 64);
            panelButtons.TabIndex = 0;
            // 
            // btnVerReporte
            // 
            btnVerReporte.Location = new Point(15, 15);
            btnVerReporte.Name = "btnVerReporte";
            btnVerReporte.Size = new Size(196, 36);
            btnVerReporte.TabIndex = 0;
            btnVerReporte.Text = "VER REPORTE";
            btnVerReporte.UseVisualStyleBackColor = true;
            btnVerReporte.Click += btnVerReporte_Click;
            // 
            // dgvTransacciones
            // 
            dgvTransacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransacciones.Location = new Point(10, 80);
            dgvTransacciones.Name = "dgvTransacciones";
            dgvTransacciones.ReadOnly = true;
            dgvTransacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransacciones.Size = new Size(780, 320);
            dgvTransacciones.TabIndex = 1;
            dgvTransacciones.Visible = false;
            dgvTransacciones.CellContentClick += dgvTransacciones_CellContentClick;
            // 
            // panelBtnEliminar
            // 
            panelBtnEliminar.BackColor = Color.Gainsboro;
            panelBtnEliminar.Controls.Add(btnEliminar);
            panelBtnEliminar.Dock = DockStyle.Bottom;
            panelBtnEliminar.Location = new Point(0, 430);
            panelBtnEliminar.Name = "panelBtnEliminar";
            panelBtnEliminar.Size = new Size(800, 50);
            panelBtnEliminar.TabIndex = 2;
            panelBtnEliminar.Visible = false;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(15, 10);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 0;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // asiento_contable_list
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(800, 480);
            Controls.Add(dgvTransacciones);
            Controls.Add(panelBtnEliminar);
            Controls.Add(panelButtons);
            Name = "asiento_contable_list";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Asiento Contable";
            Load += asiento_contable_list_Load;
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).EndInit();
            panelBtnEliminar.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvTransacciones;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnVerReporte;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Panel panelBtnEliminar;
    }
}
