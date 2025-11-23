using Newtonsoft.Json;
using proyecto_v1.clientes;
using proyecto_v1.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1.facturacion
{
    public partial class facturacion_insert : Form
    {
        private List<Producto> _listaProductosGlobal = new List<Producto>();
        private List<FacturaDetalle> _detalleVenta = new List<FacturaDetalle>();

        public facturacion_insert()
        {
            InitializeComponent();
        }

        private void facturacion_insert_Load(object sender, EventArgs e)
        {

            cmbFormaPago.Items.Add("Efectivo");
            cmbFormaPago.Items.Add("Crédito");
            cmbFormaPago.Items.Add("Cheque");
            cmbFormaPago.Items.Add("Transferencia");
            cmbFormaPago.SelectedIndex = 0;
            ConfigurarGridProductos();
            CargarTodosLosProductos(); 

            CargarClientesCombo();
            CargarBancosCombo();
            ObtenerNumeroFactura();
        }

        private void CargarTodosLosProductos()
        {
            try
            {
                var resp = EnviarComandoServidor("GET_PRODUCTS", "");

                if (resp.Exito)
                {
                    _listaProductosGlobal = JsonConvert.DeserializeObject<List<Producto>>(resp.Payload);

                    var listaVisual = _listaProductosGlobal.Select(p => new
                    {
                        p.IdProd,
                        Producto = p.NombreProd, 
                        Precio = p.PrecioProd,
                        Stock = p.StockProd
                    }).ToList();

                    dgvProductos.DataSource = listaVisual;
                }
                else
                {
                    MessageBox.Show("No se pudieron cargar los productos: " + resp.Mensaje);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void ObtenerNumeroFactura()
        {
            var resp = EnviarComandoServidor("GET_NEXT_INVOICE", "");
            if (resp.Exito) lblNumFactura.Text = resp.Mensaje;
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idProd = int.Parse(dgvProductos.Rows[e.RowIndex].Cells["IdProd"].Value.ToString());
            Producto prodReal = _listaProductosGlobal.First(p => p.IdProd == idProd);

            if (prodReal.StockProd <= 0)
            {
                MessageBox.Show("¡No hay stock disponible de este producto!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox("Ingrese cantidad a vender:", "Venta", "1");
            if (!decimal.TryParse(input, out decimal cantidad) || cantidad <= 0) return;

            if (cantidad > prodReal.StockProd)
            {
                MessageBox.Show($"Solo hay {prodReal.StockProd} unidades disponibles.", "Stock Insuficiente");
                return;
            }

            AgregarAlDetalle(prodReal, cantidad);
        }

        private void AgregarAlDetalle(Producto prod, decimal cant)
        {
            var existente = _detalleVenta.FirstOrDefault(d => d.IdProd == prod.IdProd);
            if (existente != null)
            {
                if ((existente.Cantidad + cant) > prod.StockProd)
                {
                    MessageBox.Show("Excede el stock disponible al sumar."); return;
                }
                existente.Cantidad += cant;
                existente.Subtotal = existente.Cantidad * existente.PrecioUnitario;
            }
            else
            {
                _detalleVenta.Add(new FacturaDetalle
                {
                    IdProd = prod.IdProd,
                    NombreProducto = prod.NombreProd,
                    Cantidad = cant,
                    PrecioUnitario = prod.PrecioProd,
                    Subtotal = cant * prod.PrecioProd
                });
            }

            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = _detalleVenta;
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            decimal total = _detalleVenta.Sum(x => x.Subtotal);
            decimal porcentaje = 15;
            decimal subtotal = total - (total * (porcentaje / 100));
            lblTotal.Text = total.ToString("N2");
            lblSubtotal.Text = subtotal.ToString("N2");
            lblIva.Text = (total - subtotal).ToString("N2");
        }

        private void ConfigurarGridProductos()
        {
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.RowHeadersVisible = false;
            dgvDetalle.RowHeadersVisible = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.Columns.Clear();

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdProd",
                Name = "IdProd",
                Visible = false
            });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Producto",
                HeaderText = "PRODUCTO",
                Width = 210
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Precio",
                HeaderText = "  PRECIO",
                Width = 70
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Stock",
                HeaderText = "STOCK",
                Width = 60
            });
        }

        private ServerResponse EnviarComandoServidor(string comando, string payload)
        {
            string ip = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = comando,
                    Payload = payload
                };

                string jsonRequest = JsonConvert.SerializeObject(request);
                using (TcpClient client = new TcpClient())
                {
                    var result = client.BeginConnect(ip, puerto, null, null);
                    var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));

                    if (!success)
                    {
                        return new ServerResponse { Exito = false, Mensaje = "Tiempo de espera agotado al conectar con el servidor." };
                    }
                    client.EndConnect(result);
                    using (NetworkStream stream = client.GetStream())
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                    {
                        writer.WriteLine(jsonRequest);
                        string jsonResponse = reader.ReadLine();

                        if (string.IsNullOrEmpty(jsonResponse))
                            return new ServerResponse { Exito = false, Mensaje = "El servidor no envió respuesta." };

                        return JsonConvert.DeserializeObject<ServerResponse>(jsonResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ServerResponse { Exito = false, Mensaje = "Error de conexión: " + ex.Message };
            }
        }

        private void LimpiarTodo()
        {
            _detalleVenta.Clear();
            dgvDetalle.DataSource = null;
            lblTotal.Text = "0.00";
            lblSubtotal.Text = "0.00";
            lblIva.Text = "0.00";

            ObtenerNumeroFactura();
            CargarTodosLosProductos();
        }

        private void CargarClientesCombo()
        {
            var respuesta = EnviarComandoServidor("GET_CLIENTES", "");

            if (respuesta.Exito)
            {
                List<Cliente> listaClientes = JsonConvert.DeserializeObject<List<Cliente>>(respuesta.Payload);

                if (listaClientes != null && listaClientes.Count > 0)
                {
                    cmbClientes.DataSource = listaClientes;
                    cmbClientes.DisplayMember = "Nombre";
                    cmbClientes.ValueMember = "IdCliente";
                    cmbClientes.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cmbClientes.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            else
            {
                MessageBox.Show("No se pudieron cargar los clientes: " + respuesta.Mensaje);
            }
        }

        private void CargarBancosCombo()
        {
            var respuesta = EnviarComandoServidor("GET_BANK_ACCOUNTS", "");

            if (respuesta.Exito)
            {
                var listaBancos = JsonConvert.DeserializeObject<List<dynamic>>(respuesta.Payload);
                if (listaBancos != null && listaBancos.Count > 0)
                {
                    cmbBancos.DataSource = listaBancos;
                    cmbBancos.DisplayMember = "Banco";
                    cmbBancos.ValueMember = "IdCuenta";
                    cmbBancos.SelectedIndex = -1;
                }
            }
            else
            {
                Console.WriteLine("Error cargando bancos: " + respuesta.Mensaje);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem == null) { MessageBox.Show("Seleccione Cliente"); return; }
            if (_detalleVenta.Count == 0) { MessageBox.Show("Agregue productos"); return; }
            if (cmbBancos.Enabled && cmbBancos.SelectedItem == null) { MessageBox.Show("Seleccione Banco"); return; }
            FacturaCabecera factura = new FacturaCabecera
            {
                NumeroFactura = lblNumFactura.Text,
                IdCliente = (int)cmbClientes.SelectedValue,
                Fecha = DateTime.Now,
                FormaPago = cmbFormaPago.SelectedItem.ToString(),
                IdBanco = cmbBancos.Enabled ? (int?)cmbBancos.SelectedValue : null,
                Total = decimal.Parse(lblTotal.Text),
                Detalles = _detalleVenta 
            };

            string json = JsonConvert.SerializeObject(factura);
            var resp = EnviarComandoServidor("INSERT_FACTURA", json);

            if (resp.Exito)
            {
                MessageBox.Show("Venta Registrada Correctamente");
                LimpiarTodo();
            }
            else
            {
                MessageBox.Show("Error: " + resp.Mensaje);
            }
        }

        private void dgvProductos_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int idProd = int.Parse(dgvProductos.Rows[e.RowIndex].Cells["IdProd"].Value.ToString());
            Producto prodReal = _listaProductosGlobal.First(p => p.IdProd == idProd);

            if (prodReal.StockProd <= 0)
            {
                MessageBox.Show("¡No hay stock disponible de este producto!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox("Ingrese cantidad a vender:", "Venta", "1");
            if (!decimal.TryParse(input, out decimal cantidad) || cantidad <= 0) return;

            if (cantidad > prodReal.StockProd)
            {
                MessageBox.Show($"Solo hay {prodReal.StockProd} unidades disponibles.", "Stock Insuficiente");
                return;
            }

            AgregarAlDetalle(prodReal, cantidad);
        }

        private void cmbFormaPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = cmbFormaPago.SelectedItem.ToString();
            if (seleccion == "Cheque" || seleccion == "Transferencia")
            {
                cmbBancos.Enabled = true;
            }
            else
            {
                cmbBancos.Enabled = false;
                cmbBancos.SelectedIndex = -1;
            }
        }

        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            if (_listaProductosGlobal == null) return;

            string filtro = txtBuscarProducto.Text.Trim().ToLower();

            try
            {
                var filtrados = _listaProductosGlobal
                                .Where(p =>
                                    (p.NombreProd ?? "").ToLower().Contains(filtro)
                                )
                                .Select(p => new
                                {
                                    p.IdProd,
                                    Producto = p.NombreProd,
                                    Precio = p.PrecioProd,
                                    Stock = p.StockProd
                                })
                                .ToList();
                dgvProductos.DataSource = filtrados;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al filtrar: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cliente_insert frm = new cliente_insert();
            if (frm.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
