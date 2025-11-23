namespace proyecto_v1.facturacion
{
    partial class facturacion_insert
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
            groupBox1 = new GroupBox();
            lblNumFactura = new Label();
            label8 = new Label();
            groupBox2 = new GroupBox();
            button4 = new Button();
            cmbClientes = new ComboBox();
            dgvDetalle = new DataGridView();
            dgvProductos = new DataGridView();
            txtBuscarProducto = new TextBox();
            groupBox3 = new GroupBox();
            cmbBancos = new ComboBox();
            cmbFormaPago = new ComboBox();
            label1 = new Label();
            label3 = new Label();
            lblTotal = new Label();
            lblSubtotal = new Label();
            label5 = new Label();
            lblIva = new Label();
            btnGuardar = new Button();
            button2 = new Button();
            button3 = new Button();
            label7 = new Label();
            label10 = new Label();
            label2 = new Label();
            label4 = new Label();
            label6 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(lblNumFactura);
            groupBox1.Controls.Add(label8);
            groupBox1.Location = new Point(12, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(194, 61);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "NUMERO DE FACTURA";
            // 
            // lblNumFactura
            // 
            lblNumFactura.AutoSize = true;
            lblNumFactura.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumFactura.Location = new Point(76, 19);
            lblNumFactura.Name = "lblNumFactura";
            lblNumFactura.Size = new Size(105, 32);
            lblNumFactura.TabIndex = 1;
            lblNumFactura.Text = "0000001";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 28);
            label8.Name = "label8";
            label8.Size = new Size(54, 15);
            label8.TabIndex = 0;
            label8.Text = "001 - 001";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ControlLight;
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(cmbClientes);
            groupBox2.Location = new Point(217, 47);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(303, 61);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATOS DEL CLIENTE";
            // 
            // button4
            // 
            button4.Location = new Point(221, 8);
            button4.Name = "button4";
            button4.Size = new Size(66, 43);
            button4.TabIndex = 1;
            button4.Text = "NUEVO";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(6, 22);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(194, 23);
            cmbClientes.TabIndex = 0;
            // 
            // dgvDetalle
            // 
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(12, 149);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.Size = new Size(508, 275);
            dgvDetalle.TabIndex = 2;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(538, 202);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(363, 222);
            dgvProductos.TabIndex = 3;
            dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick_1;
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Location = new Point(554, 169);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(193, 23);
            txtBuscarProducto.TabIndex = 4;
            txtBuscarProducto.TextChanged += txtBuscarProducto_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ControlLight;
            groupBox3.Controls.Add(cmbBancos);
            groupBox3.Controls.Add(cmbFormaPago);
            groupBox3.Location = new Point(538, 47);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(290, 82);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "FORMAS DE PAGO";
            // 
            // cmbBancos
            // 
            cmbBancos.FormattingEnabled = true;
            cmbBancos.Location = new Point(16, 51);
            cmbBancos.Name = "cmbBancos";
            cmbBancos.Size = new Size(160, 23);
            cmbBancos.TabIndex = 3;
            // 
            // cmbFormaPago
            // 
            cmbFormaPago.FormattingEnabled = true;
            cmbFormaPago.Location = new Point(16, 22);
            cmbFormaPago.Name = "cmbFormaPago";
            cmbFormaPago.Size = new Size(160, 23);
            cmbFormaPago.TabIndex = 2;
            cmbFormaPago.SelectedIndexChanged += cmbFormaPago_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 478);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 6;
            label1.Text = "SUBTOTAL:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(318, 478);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 8;
            label3.Text = "VENTA TOTAL:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(404, 447);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(116, 65);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(88, 469);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(58, 32);
            lblSubtotal.TabIndex = 10;
            lblSubtotal.Text = "0.00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(172, 478);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 11;
            label5.Text = "IVA 15%: ";
            // 
            // lblIva
            // 
            lblIva.AutoSize = true;
            lblIva.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIva.Location = new Point(233, 469);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(58, 32);
            lblIva.TabIndex = 12;
            lblIva.Text = "0.00";
            // 
            // btnGuardar
            // 
            btnGuardar.BackgroundImage = Properties.Resources.guardar1;
            btnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            btnGuardar.Location = new Point(627, 431);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 70);
            btnGuardar.TabIndex = 13;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources._4882674;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(728, 431);
            button2.Name = "button2";
            button2.Size = new Size(75, 70);
            button2.TabIndex = 14;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.salir;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(826, 431);
            button3.Name = "button3";
            button3.Size = new Size(75, 70);
            button3.TabIndex = 15;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(554, 141);
            label7.Name = "label7";
            label7.Size = new Size(193, 15);
            label7.TabIndex = 16;
            label7.Text = "CODIGO / NOMBRE DE PRODUCTO";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(12, 125);
            label10.Name = "label10";
            label10.Size = new Size(210, 21);
            label10.TabIndex = 17;
            label10.Text = "DETALLES DE FACTURACION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(637, 504);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 18;
            label2.Text = "GUARDAR";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(743, 504);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 19;
            label4.Text = "LIMPIAR";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(833, 504);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 20;
            label6.Text = "CANCELAR";
            // 
            // facturacion_insert
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 535);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnGuardar);
            Controls.Add(lblIva);
            Controls.Add(label5);
            Controls.Add(lblSubtotal);
            Controls.Add(lblTotal);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Controls.Add(txtBuscarProducto);
            Controls.Add(dgvProductos);
            Controls.Add(dgvDetalle);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "facturacion_insert";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "facturacion_insert";
            Load += facturacion_insert_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvDetalle;
        private DataGridView dgvProductos;
        private TextBox txtBuscarProducto;
        private GroupBox groupBox3;
        private Label label1;
        private Label label3;
        private Label lblTotal;
        private Label lblSubtotal;
        private Label label5;
        private Label lblIva;
        private Button btnGuardar;
        private Button button2;
        private Button button3;
        private Label lblNumFactura;
        private Label label8;
        private Label label7;
        private Button button4;
        private ComboBox cmbClientes;
        private ComboBox cmbBancos;
        private ComboBox cmbFormaPago;
        private Label label10;
        private Label label2;
        private Label label4;
        private Label label6;
    }
}