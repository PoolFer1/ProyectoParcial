namespace proyecto_v1.facturacion
{
    partial class factura_detalle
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
            dgvDetalle = new DataGridView();
            lblTotalDetalle = new Label();
            label1 = new Label();
            txtNumero = new Label();
            txtCliente = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            lblTotal = new Label();
            txtFecha = new Label();
            label2 = new Label();
            txtFormaPago = new Label();
            label7 = new Label();
            btnPDF = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDetalle
            // 
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(12, 130);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.Size = new Size(705, 243);
            dgvDetalle.TabIndex = 0;
            // 
            // lblTotalDetalle
            // 
            lblTotalDetalle.AutoSize = true;
            lblTotalDetalle.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDetalle.Location = new Point(401, 390);
            lblTotalDetalle.Name = "lblTotalDetalle";
            lblTotalDetalle.Size = new Size(123, 47);
            lblTotalDetalle.TabIndex = 2;
            lblTotalDetalle.Text = "TOTAL:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 3;
            label1.Text = "FACTURA #";
            // 
            // txtNumero
            // 
            txtNumero.AutoSize = true;
            txtNumero.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumero.Location = new Point(4, 36);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(210, 65);
            txtNumero.TabIndex = 4;
            txtNumero.Text = "0000001";
            // 
            // txtCliente
            // 
            txtCliente.AutoSize = true;
            txtCliente.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCliente.Location = new Point(71, 23);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(98, 25);
            txtCliente.TabIndex = 5;
            txtCliente.Text = "NOMBRE: ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtCliente);
            groupBox1.Location = new Point(220, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(279, 95);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "CLIENTE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 31);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 9;
            label3.Text = "NOMBRE:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(517, 376);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(161, 65);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "TOTAL";
            // 
            // txtFecha
            // 
            txtFecha.AutoSize = true;
            txtFecha.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFecha.Location = new Point(574, 36);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(72, 25);
            txtFecha.TabIndex = 8;
            txtFecha.Text = "FECHA:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(518, 86);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 9;
            label2.Text = "FORMA DE PAGO";
            // 
            // txtFormaPago
            // 
            txtFormaPago.AutoSize = true;
            txtFormaPago.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFormaPago.Location = new Point(615, 76);
            txtFormaPago.Name = "txtFormaPago";
            txtFormaPago.Size = new Size(63, 25);
            txtFormaPago.TabIndex = 10;
            txtFormaPago.Text = "label3";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(518, 47);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 11;
            label7.Text = "FECHA: ";
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(12, 390);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(75, 44);
            btnPDF.TabIndex = 12;
            btnPDF.Text = "EXPORTR PDF";
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click;
            // 
            // factura_detalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 450);
            Controls.Add(btnPDF);
            Controls.Add(label7);
            Controls.Add(txtFormaPago);
            Controls.Add(label2);
            Controls.Add(txtFecha);
            Controls.Add(lblTotal);
            Controls.Add(groupBox1);
            Controls.Add(txtNumero);
            Controls.Add(label1);
            Controls.Add(lblTotalDetalle);
            Controls.Add(dgvDetalle);
            Name = "factura_detalle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "factura_detalle";
            Load += factura_detalle_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDetalle;
        private Label lblTotalDetalle;
        private Label label1;
        private Label txtNumero;
        private Label txtCliente;
        private GroupBox groupBox1;
        private Label lblTotal;
        private Label txtFecha;
        private Label label2;
        private Label txtFormaPago;
        private Label label3;
        private Label label7;
        private Button btnPDF;
    }
}