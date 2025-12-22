namespace proyecto_v1
{
    partial class clientes_lista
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
            dgvClientes = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            txtBuscar = new TextBox();
            label1 = new Label();
            btnEliminar = new Button();
            btnRefrescar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 95);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(712, 271);
            dgvClientes.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(257, 39);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "INSERTAR";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += button1_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(378, 40);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "EDITAR";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(21, 40);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(182, 23);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 9);
            label1.Name = "label1";
            label1.Size = new Size(98, 15);
            label1.TabIndex = 4;
            label1.Text = "BUSCAR CLIENTE";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(494, 40);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(601, 39);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 23);
            btnRefrescar.TabIndex = 6;
            btnRefrescar.Text = "REFRESCAR";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // clientes_lista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 384);
            Controls.Add(btnRefrescar);
            Controls.Add(btnEliminar);
            Controls.Add(label1);
            Controls.Add(txtBuscar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvClientes);
            Name = "clientes_lista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "clientes_lista";
            Load += clientes_lista_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Button btnNuevo;
        private Button btnEditar;
        private TextBox txtBuscar;
        private Label label1;
        private Button btnEliminar;
        private Button btnRefrescar;
    }
}