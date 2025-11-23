using proyecto_v1.facturacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1
{
    public partial class principal : Form
    {
        public principal()
        {
            InitializeComponent();
        }

        private void principal_Load(object sender, EventArgs e)
        {
            label1.Text = SesionUsuario.UsuarioActual.NOMBRE_USER;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            usuarios frmUsuarios = new usuarios();
            frmUsuarios.MdiParent = this;
            frmUsuarios.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            productos_list frmProductosListar = new productos_list();
            frmProductosListar.MdiParent = this;
            frmProductosListar.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            login lg = new login();
            lg.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            users_insertar frmInsertar = new users_insertar();
            frmInsertar.MdiParent = this;
            frmInsertar.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            usuarios frmUsuarios = new usuarios();
            frmUsuarios.MdiParent = this;
            frmUsuarios.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            productos_insert frmProductosInsert = new productos_insert();
            frmProductosInsert.MdiParent = this;
            frmProductosInsert.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            kardex frmKardex = new kardex();
            frmKardex.MdiParent = this;
            frmKardex.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            cuentas_list frmCuentasList = new cuentas_list();
            frmCuentasList.MdiParent = this;
            frmCuentasList.Show();

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            asiento_contable_list frmAsientoContableList = new asiento_contable_list();
            frmAsientoContableList.MdiParent = this;
            frmAsientoContableList.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            clientes_lista frmClientesLista = new clientes_lista();
            frmClientesLista.MdiParent = this;
            frmClientesLista.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            facturacion_insert frmFacturacionInsert = new facturacion_insert();
            frmFacturacionInsert.MdiParent = this;
            frmFacturacionInsert.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            facturacion_list facturacion_List = new facturacion_list();
            facturacion_List.MdiParent = this;
            facturacion_List.Show();
        }

        private void btnCxCCobradores_Click(object sender, EventArgs e)
        {
            cobradores_list frm = new cobradores_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnCxCDeudas_Click(object sender, EventArgs e)
        {
            deudas_insert frm = new deudas_insert();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnCxCPagos_Click(object sender, EventArgs e)
        {
            pagos_cobros frm = new pagos_cobros();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnCxCReportes_Click(object sender, EventArgs e)
        {
            reportes_cxc frm = new reportes_cxc();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnBancosCuentas_Click(object sender, EventArgs e)
        {
            cuentas_list frm = new cuentas_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnBancosTransacciones_Click(object sender, EventArgs e)
        {
            transacciones_list frm = new transacciones_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnBancosAsiento_Click(object sender, EventArgs e)
        {
            asiento_contable_list frm = new asiento_contable_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
    }
}
