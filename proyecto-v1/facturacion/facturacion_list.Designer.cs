namespace proyecto_v1.facturacion
{
    partial class facturacion_list
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvFacturas = new DataGridView();
            groupBox1 = new GroupBox();
            button1 = new Button();
            cmbCliente = new ComboBox();
            btnReportePDF = new Button();
            dtpHasta = new DateTimePicker();
            label4 = new Label();
            cmbFormaPago = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpDesde = new DateTimePicker();
            groupBox2 = new GroupBox();
            button4 = new Button();
            button3 = new Button();
            btnNuevo = new Button();
            label5 = new Label();
            lblTotalReporte = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvFacturas
            // 
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Location = new Point(12, 150);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.Size = new Size(893, 261);
            dgvFacturas.TabIndex = 0;
            dgvFacturas.DoubleClick += dgvFacturas_DoubleClick;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(cmbCliente);
            groupBox1.Controls.Add(btnReportePDF);
            groupBox1.Controls.Add(dtpHasta);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbFormaPago);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpDesde);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(530, 125);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "BUSCAR";
            // 
            // button1
            // 
            button1.Location = new Point(431, 42);
            button1.Name = "button1";
            button1.Size = new Size(86, 72);
            button1.TabIndex = 9;
            button1.Text = "REFRESCAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(12, 48);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(158, 23);
            cmbCliente.TabIndex = 8;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // btnReportePDF
            // 
            btnReportePDF.Location = new Point(350, 41);
            btnReportePDF.Name = "btnReportePDF";
            btnReportePDF.Size = new Size(75, 72);
            btnReportePDF.TabIndex = 0;
            btnReportePDF.Text = "GENERAR REPORTE PDF";
            btnReportePDF.UseVisualStyleBackColor = true;
            btnReportePDF.Click += btnBuscar_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(190, 91);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(150, 23);
            dtpHasta.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(190, 74);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 6;
            label4.Text = "FECHA ASTA";
            // 
            // cmbFormaPago
            // 
            cmbFormaPago.FormattingEnabled = true;
            cmbFormaPago.Location = new Point(12, 91);
            cmbFormaPago.Name = "cmbFormaPago";
            cmbFormaPago.Size = new Size(158, 23);
            cmbFormaPago.TabIndex = 5;
            cmbFormaPago.SelectedIndexChanged += cmbFormaPago_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 74);
            label3.Name = "label3";
            label3.Size = new Size(105, 15);
            label3.TabIndex = 4;
            label3.Text = "FORMAS DE PAGO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(190, 24);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 3;
            label2.Text = "FECHA DESDE";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 2;
            label1.Text = "CLIENTE";
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(190, 42);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(150, 23);
            dtpDesde.TabIndex = 1;
            dtpDesde.Value = new DateTime(2025, 11, 20, 20, 36, 30, 0);
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ControlLight;
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(btnNuevo);
            groupBox2.Location = new Point(618, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(289, 125);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // button4
            // 
            button4.Location = new Point(111, 48);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 3;
            button4.Text = "ANULAR";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(208, 48);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "DETALLE";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(14, 48);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "REGISTRAR";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(378, 430);
            label5.Name = "label5";
            label5.Size = new Size(83, 15);
            label5.TabIndex = 3;
            label5.Text = "VENTA TOTAL: ";
            // 
            // lblTotalReporte
            // 
            lblTotalReporte.AutoSize = true;
            lblTotalReporte.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalReporte.Location = new Point(467, 418);
            lblTotalReporte.Name = "lblTotalReporte";
            lblTotalReporte.Size = new Size(62, 30);
            lblTotalReporte.TabIndex = 4;
            lblTotalReporte.Text = "00.00";
            // 
            // facturacion_list
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 457);
            Controls.Add(lblTotalReporte);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvFacturas);
            Name = "facturacion_list";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "facturacion_list";
            Load += facturacion_list_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFacturas;
        private GroupBox groupBox1;
        private DateTimePicker dtpDesde;
        private GroupBox groupBox2;
        private ComboBox cmbFormaPago;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpHasta;
        private Label label4;
        private ComboBox cmbCliente;
        private Button btnReportePDF;
        private Button btnNuevo;
        private Label label5;
        private Label lblTotalReporte;
        private Button button4;
        private Button button3;
        private Button button1;
    }
}