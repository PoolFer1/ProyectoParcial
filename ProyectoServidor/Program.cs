using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.BLL;
using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ProyectoServidor
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 8080);

            try
            {
                listener.Start();
                Console.WriteLine("Servidor iniciado en el puerto 8080. Esperando conexiones...");

                while (true)
                {
                    TcpClient client = listener.AcceptTcpClient();
                    Console.WriteLine("Cliente conectado. Iniciando hilo...");
                    Thread clientThread = new Thread(new ParameterizedThreadStart(ManejarCliente));
                    clientThread.Start(client);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fatal en el servidor: " + ex.Message);
            }
            finally
            {
                listener.Stop();
            }
        }

        static void ManejarCliente(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = null;
            StreamReader reader = null;
            StreamWriter writer = null;
            int threadId = Thread.CurrentThread.ManagedThreadId;

            try
            {
                stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                string requestJson = reader.ReadLine();
                if (requestJson == null)
                {
                    Console.WriteLine($"[Hilo {threadId}] Cliente se desconectó antes de enviar datos.");
                    return;
                }

                Console.WriteLine($"[Hilo {threadId}] Recibido: {requestJson}");

                ClientRequest clientRequest = JsonConvert.DeserializeObject<ClientRequest>(requestJson);
                UsuarioBLL bll = new UsuarioBLL(); // BLL Base para usuarios
                ServerResponse serverResponse = null;

                switch (clientRequest.Comando)
                {
                    // ============================================================
                    // 1. MÓDULO USUARIOS (LOGIN Y CRUD)
                    // ============================================================
                    case "LOGIN":
                        LoginRequest loginReq = JsonConvert.DeserializeObject<LoginRequest>(clientRequest.Payload);
                        serverResponse = bll.ProcesarLogin(loginReq);
                        break;

                    case "GET_USERS":
                        var listaDeUsuarios = bll.ListarUsuarios();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaDeUsuarios) };
                        break;

                    case "INSERT_USER":
                        InsertUsuarioRequest insertReq = JsonConvert.DeserializeObject<InsertUsuarioRequest>(clientRequest.Payload);
                        serverResponse = bll.ProcesarInsertarUsuario(insertReq);
                        break;

                    case "DELETE_USER":
                        int userId = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                        serverResponse = bll.ProcesarEliminarUsuario(userId);
                        break;

                    case "UPDATE_USER":
                        UpdateUsuarioRequest updateReq = JsonConvert.DeserializeObject<UpdateUsuarioRequest>(clientRequest.Payload);
                        serverResponse = bll.ProcesarActualizarUsuario(updateReq);
                        break;

                    // ============================================================
                    // 2. MÓDULO PRODUCTOS (Versión Corregida con 'out string')
                    // ============================================================
                    case "GET_PRODUCTS":
                        ProductoBLL prodBll = new ProductoBLL();
                        List<Producto> listaProds = prodBll.ObtenerProductos();
                        serverResponse = new ServerResponse { Exito = true, Mensaje = "Productos listados", Payload = JsonConvert.SerializeObject(listaProds) };
                        break;

                    case "INSERT_PRODUCTO":
                        try
                        {
                            Producto prodNuevo = JsonConvert.DeserializeObject<Producto>(clientRequest.Payload);
                            ProductoBLL bllIns = new ProductoBLL();
                            string msgIns = "";
                            bool exitoIns = bllIns.InsertarProducto(prodNuevo, out msgIns);

                            serverResponse = new ServerResponse { Exito = exitoIns, Mensaje = exitoIns ? "Producto registrado correctamente" : msgIns };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error interno: " + ex.Message }; }
                        break;

                    case "GET_CATEGORIES":
                        ProductoBLL bllProdCat = new ProductoBLL();
                        List<string> listaCats = bllProdCat.RecuperarCategorias();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaCats) };
                        break;

                    case "DELETE_PRODUCTO":
                        try
                        {
                            int idProdBorrar = int.Parse(clientRequest.Payload);
                            ProductoBLL bllDel = new ProductoBLL();
                            string msgError = "";
                            bool prodEliminado = bllDel.EliminarProducto(idProdBorrar, out msgError);

                            serverResponse = new ServerResponse { Exito = prodEliminado, Mensaje = prodEliminado ? "Producto eliminado correctamente" : msgError };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error en servidor: " + ex.Message }; }
                        break;

                    case "UPDATE_PRODUCTO":
                        try
                        {
                            Producto prodUpd = JsonConvert.DeserializeObject<Producto>(clientRequest.Payload);
                            ProductoBLL bllUpd = new ProductoBLL();
                            string msgUpd = "";
                            bool exitoUpd = bllUpd.ActualizarProducto(prodUpd, out msgUpd);

                            serverResponse = new ServerResponse { Exito = exitoUpd, Mensaje = exitoUpd ? "Producto actualizado correctamente" : msgUpd };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error interno: " + ex.Message }; }
                        break;

                    case "GET_PRODUCTO_DETALLE":
                        int idBuscar = int.Parse(clientRequest.Payload);
                        ProductoBLL bllGet = new ProductoBLL();
                        Producto pEncontrado = bllGet.ObtenerProductoPorId(idBuscar);
                        serverResponse = new ServerResponse { Exito = pEncontrado != null, Payload = JsonConvert.SerializeObject(pEncontrado) };
                        break;

                    // ============================================================
                    // 3. MÓDULO KARDEX
                    // ============================================================
                    case "GET_KARDEX":
                        Console.WriteLine("Consultando todo el Kardex...");
                        KardexDAL kDalList = new KardexDAL();
                        var listaKardex = kDalList.ObtenerTodoElKardex();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaKardex) };
                        break;

                    // ============================================================
                    // 4. MÓDULO CLIENTES
                    // ============================================================
                    case "INSERT_CLIENTE":
                        Cliente cNew = JsonConvert.DeserializeObject<Cliente>(clientRequest.Payload);
                        ClienteDAL dalCliNew = new ClienteDAL();
                        bool exitoCli = dalCliNew.InsertarCliente(cNew);
                        serverResponse = new ServerResponse { Exito = exitoCli, Mensaje = exitoCli ? "Cliente guardado" : "Error al guardar" };
                        break;

                    case "UPDATE_CLIENTE":
                        Cliente cUpd = JsonConvert.DeserializeObject<Cliente>(clientRequest.Payload);
                        ClienteDAL dalCliUpd = new ClienteDAL();
                        bool exitoCliUpd = dalCliUpd.ActualizarCliente(cUpd);
                        serverResponse = new ServerResponse { Exito = exitoCliUpd, Mensaje = exitoCliUpd ? "Cliente actualizado" : "Error al actualizar" };
                        break;

                    case "GET_CLIENTES":
                        ClienteDAL dalList = new ClienteDAL();
                        List<Cliente> listaC = dalList.ObtenerClientes();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaC) };
                        break;

                    case "DELETE_CLIENTE":
                        int idBorrar = int.Parse(clientRequest.Payload);
                        ClienteDAL dalDel = new ClienteDAL();
                        bool borrado = dalDel.EliminarCliente(idBorrar);
                        serverResponse = new ServerResponse { Exito = borrado, Mensaje = borrado ? "Cliente eliminado" : "No se pudo eliminar (Verifique si tiene ventas)" };
                        break;

                    case "GET_CLIENTES_COMBO":
                        try
                        {
                            ClienteDAL dalCli = new ClienteDAL();
                            var listaClientes = dalCli.ObtenerListaClientesParaCombo();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaClientes) };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error: " + ex.Message }; }
                        break;

                    // ============================================================
                    // 5. MÓDULO FACTURACIÓN
                    // ============================================================
                    case "GET_NEXT_INVOICE":
                        FacturaDAL dalFacNum = new FacturaDAL();
                        string nextNum = dalFacNum.ObtenerProximoNumero();
                        serverResponse = new ServerResponse { Exito = true, Mensaje = nextNum };
                        break;

                    case "INSERT_FACTURA":
                        try
                        {
                            FacturaCabecera facNew = JsonConvert.DeserializeObject<FacturaCabecera>(clientRequest.Payload);
                            FacturaDAL dalFacIns = new FacturaDAL();
                            bool exitoFac = dalFacIns.GuardarFactura(facNew);
                            serverResponse = new ServerResponse { Exito = exitoFac, Mensaje = exitoFac ? "Factura registrada correctamente" : "Error al guardar la factura" };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error en servidor: " + ex.Message }; }
                        break;

                    case "GET_FACTURAS_REPORTE":
                        var filtros = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                        DateTime fDesde = (DateTime)filtros.Desde;
                        DateTime fHasta = (DateTime)filtros.Hasta;
                        int idCli = (int)filtros.IdCliente;
                        string fPago = (string)filtros.FormaPago;

                        FacturaDAL dalRep = new FacturaDAL();
                        var listaFac = dalRep.ObtenerReporteFacturas(fDesde, fHasta, idCli, fPago);
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaFac) };
                        break;

                    case "ANULAR_FACTURA":
                        int idAnular = int.Parse(clientRequest.Payload);
                        FacturaDAL dalAnul = new FacturaDAL();
                        bool anulada = dalAnul.AnularFactura(idAnular);
                        serverResponse = new ServerResponse { Exito = anulada, Mensaje = anulada ? "Factura Anulada y Stock Restaurado" : "No se pudo anular" };
                        break;

                    case "GET_DETALLE_FACTURA":
                        int idFacDet = int.Parse(clientRequest.Payload);
                        FacturaDAL dalDet = new FacturaDAL();
                        var listaDetalles = dalDet.ObtenerDetalleFactura(idFacDet);
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaDetalles) };
                        break;

                    case "GET_FACTURAS":
                        FacturaDAL dalFacturas = new FacturaDAL();
                        var todasFacturas = dalFacturas.ObtenerTodos();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(todasFacturas) };
                        break;

                    // ============================================================
                    // 6. MÓDULO BANCOS Y TRANSACCIONES
                    // ============================================================
                    case "GET_BANK_ACCOUNTS":
                        CuentaBLL cuentaBLL = new CuentaBLL();
                        List<CuentaBancaria> cuentas = cuentaBLL.ObtenerCuentas();
                        serverResponse = new ServerResponse { Exito = true, Mensaje = "Cuentas obtenidas", Payload = JsonConvert.SerializeObject(cuentas) };
                        break;

                    case "INSERT_BANK_ACCOUNT":
                        InsertCuentaRequest insCuenta = JsonConvert.DeserializeObject<InsertCuentaRequest>(clientRequest.Payload);
                        CuentaBLL cuentaBLLIns = new CuentaBLL();
                        bool okIns = cuentaBLLIns.InsertarCuenta(insCuenta);
                        serverResponse = new ServerResponse { Exito = okIns, Mensaje = okIns ? "Cuenta insertada" : "Error al insertar" };
                        break;

                    case "DELETE_BANK_ACCOUNT":
                        int idDelCuenta = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                        CuentaBLL cuentaBLLDel = new CuentaBLL();
                        bool okDel = cuentaBLLDel.EliminarCuenta(idDelCuenta);
                        serverResponse = new ServerResponse { Exito = okDel, Mensaje = okDel ? "Cuenta eliminada" : "No encontrada" };
                        break;

                    case "UPDATE_BANK_ACCOUNT":
                        CuentaBancaria upd = JsonConvert.DeserializeObject<CuentaBancaria>(clientRequest.Payload);
                        CuentaBLL cuentaBLLUpd = new CuentaBLL();
                        bool okUpd = cuentaBLLUpd.ActualizarCuenta(upd);
                        serverResponse = new ServerResponse { Exito = okUpd, Mensaje = okUpd ? "Cuenta actualizada" : "Error al actualizar" };
                        break;

                    case "GET_TRANSACTIONS":
                        TransaccionBLL trxBLL = new TransaccionBLL();
                        List<TransaccionCab> listaTrx = trxBLL.ObtenerTransacciones();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaTrx) };
                        break;

                    case "INSERT_TRANSACTION":
                        InsertTransaccionRequest insTrx = JsonConvert.DeserializeObject<InsertTransaccionRequest>(clientRequest.Payload);
                        TransaccionBLL trxBLLIns = new TransaccionBLL();
                        bool okTrx = trxBLLIns.InsertarTransaccion(insTrx);
                        serverResponse = new ServerResponse { Exito = okTrx, Mensaje = okTrx ? "Transacción insertada" : "Error al insertar transacción" };
                        break;

                    case "GET_TIPOS_TRANSACCION":
                        TransaccionBLL trxBLLTipos = new TransaccionBLL();
                        List<TipoTransaccion> tipos = trxBLLTipos.ObtenerTipos();
                        serverResponse = new ServerResponse { Exito = true, Mensaje = JsonConvert.SerializeObject(tipos) };
                        break;

                    case "INSERT_INGRESO":
                        try
                        {
                            var ingresoData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                            decimal valor = Convert.ToDecimal(ingresoData["Valor"].ToString());
                            int tipoId = (int)ingresoData["TipoId"];
                            string descripcion = (string)ingresoData["Descripcion"];
                            DateTime fecha = (DateTime)ingresoData["Fecha"];
                            int idCuenta = ingresoData["IdCuenta"] != null ? (int)ingresoData["IdCuenta"] : 0;

                            TransaccionBLL trxBLLIng = new TransaccionBLL();
                            bool ok = trxBLLIng.InsertarIngreso(valor, tipoId, descripcion, fecha, idCuenta);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Ingreso registrado" : "Error al registrar ingreso" };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error al procesar ingreso: " + ex.Message }; }
                        break;

                    case "INSERT_EGRESO":
                        try
                        {
                            var egresoData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                            decimal valor = Convert.ToDecimal(egresoData["Valor"].ToString());
                            int tipoId = (int)egresoData["TipoId"];
                            string descripcion = (string)egresoData["Descripcion"];
                            DateTime fecha = (DateTime)egresoData["Fecha"];
                            int idCuenta = egresoData["IdCuenta"] != null ? (int)egresoData["IdCuenta"] : 0;

                            TransaccionBLL trxBLLEgr = new TransaccionBLL();
                            bool ok = trxBLLEgr.InsertarEgreso(valor, tipoId, descripcion, fecha, idCuenta);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Egreso registrado" : "Error al registrar egreso" };
                        }
                        catch (Exception ex) { serverResponse = new ServerResponse { Exito = false, Mensaje = "Error al procesar egreso: " + ex.Message }; }
                        break;

                    case "GET_TRANSACCIONES_REPORTE":
                        TransaccionBLL trxBLLRep = new TransaccionBLL();
                        List<dynamic> transacciones = trxBLLRep.ObtenerTransaccionesConSigno();
                        serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(transacciones) };
                        break;

                    case "DELETE_TRANSACCION":
                        var delData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                        int idDet = (int)delData["IdDet"];
                        TransaccionBLL trxBLLDel = new TransaccionBLL();
                        bool okTrxDel = trxBLLDel.EliminarTransaccion(idDet);
                        serverResponse = new ServerResponse { Exito = okTrxDel, Mensaje = okTrxDel ? "Transacción eliminada" : "Error al eliminar" };
                        break;




                    // --- Cuentas por Cobrar - Cobradores ---
                    case "CC_COBRADOR_LISTAR":
                        {
                            CobradorBLL cobradorBLL = new CobradorBLL();
                            // Ahora sí existe el método ObtenerTodos()
                            List<Cobrador> cobradores = cobradorBLL.ObtenerTodos();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(cobradores) };
                        }
                        break;

                    case "CC_COBRADOR_INSERTAR":
                        {
                            InsertCobradorRequest req = JsonConvert.DeserializeObject<InsertCobradorRequest>(clientRequest.Payload);
                            CobradorBLL cobradorBLL = new CobradorBLL();
                            bool exito = cobradorBLL.Insertar(req);
                            serverResponse = new ServerResponse { Exito = exito, Mensaje = exito ? "Cobrador registrado" : "Error al guardar" };
                        }
                        break;
                        break;

                    case "CC_COBRADOR_ACTUALIZAR":
                        {
                            var data = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                            int id = (int)data["IdCobrador"];
                            InsertCobradorRequest upda = JsonConvert.DeserializeObject<InsertCobradorRequest>(data["Cobrador"].ToString());
                            CobradorBLL cobradorBLL = new CobradorBLL();
                            bool ok = cobradorBLL.Actualizar(id, upda);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cobrador actualizado" : "Error al actualizar" };
                        }
                        break;

                    case "CC_COBRADOR_ELIMINAR":
                        {
                            int id = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                            CobradorBLL cobradorBLL = new CobradorBLL();
                            bool ok = cobradorBLL.Eliminar(id);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cobrador eliminado" : "Error al eliminar" };
                        }
                        break;

                    // --- Cuentas por Cobrar - Formas de Pago ---
                    case "CC_FORMA_PAGO_LISTAR":
                        {
                            FormaPagoBLL formaBLL = new FormaPagoBLL();
                            List<FormaPago> formas = formaBLL.ObtenerTodos();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(formas) };
                        }
                        break;

                    case "CC_FORMA_PAGO_INSERTAR":
                        {
                            InsertFormaPagoRequest insForma = JsonConvert.DeserializeObject<InsertFormaPagoRequest>(clientRequest.Payload);
                            FormaPagoBLL formaBLL = new FormaPagoBLL();
                            bool ok = formaBLL.Insertar(insForma);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Forma de pago insertada" : "Error al insertar" };
                        }
                        break;

                    case "CC_FORMA_PAGO_ACTUALIZAR":
                        {
                            var data = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                            int id = (int)data["IdFormaPago"];
                            InsertFormaPagoRequest upda = JsonConvert.DeserializeObject<InsertFormaPagoRequest>(data["FormaPago"].ToString());
                            FormaPagoBLL formaBLL = new FormaPagoBLL();
                            bool ok = formaBLL.Actualizar(id, upda);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Forma de pago actualizada" : "Error al actualizar" };
                        }
                        break;

                    case "CC_FORMA_PAGO_ELIMINAR":
                        {
                            int id = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                            FormaPagoBLL formaBLL = new FormaPagoBLL();
                            bool ok = formaBLL.Eliminar(id);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Forma de pago eliminada" : "Error al eliminar" };
                        }
                        break;

                    // --- Cuentas por Cobrar - Facturas ---
                    case "CC_FACTURA_LISTAR":
                        {
                            FacturaDAL facturaDAL = new FacturaDAL();
                            List<FacturaCab> facturas = facturaDAL.ObtenerTodos();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(facturas) };
                        }
                        break;

                    // --- Cuentas por Cobrar - Pagos ---
                    case "CC_PAGO_LISTAR":
                        {
                            PagoBLL pagoBLL = new PagoBLL();
                            List<PagoDet> pagos = pagoBLL.ObtenerTodos();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(pagos) };
                        }
                        break;

                    case "CC_PAGO_POR_FACTURA":
                        {
                            int facturaId = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                            PagoBLL pagoBLL = new PagoBLL();
                            List<PagoDet> pagos = pagoBLL.ObtenerPorFactura(facturaId);
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(pagos) };
                        }
                        break;

                    case "CC_PAGO_INSERTAR":
                        {
                            InsertPagoRequest insPago = JsonConvert.DeserializeObject<InsertPagoRequest>(clientRequest.Payload);
                            PagoBLL pagoBLL = new PagoBLL();
                            bool ok = pagoBLL.InsertarPago(insPago);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Pago registrado exitosamente" : "Error al registrar pago" };
                        }
                        break;

                    case "CC_PAGO_ELIMINAR":
                        {
                            int id = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                            PagoBLL pagoBLL = new PagoBLL();
                            bool ok = pagoBLL.Eliminar(id);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Pago eliminado" : "Error al eliminar" };
                        }
                        break;

                    // --- Cuentas por Cobrar - Reportes ---
                    case "CC_REPORTE_ESTADO_CUENTA":
                        {
                            FacturaDAL facturaDAL = new FacturaDAL();
                            List<EstadoCuentaFactura> estado = facturaDAL.ObtenerEstadoCuenta();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(estado) };
                        }
                        break;

                    case "CC_REPORTE_RECAUDACION":
                        {
                            PagoBLL pagoBLL = new PagoBLL();
                            List<RecaudacionCobrador> recaudacion = pagoBLL.ObtenerRecaudacionPorCobrador();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(recaudacion) };
                        }
                        break;

                    // --- CxC - Deudas ---
                    case "INSERT_DEUDA":
                        {
                            try
                            {
                                InsertDeudaRequest deudaRequest = JsonConvert.DeserializeObject<InsertDeudaRequest>(clientRequest.Payload);
                                DeudaBLL deudaBLL = new DeudaBLL();
                                bool ok = deudaBLL.RegistrarDeuda(deudaRequest);
                                serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Deuda registrada correctamente" : "Error al registrar deuda" };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = $"Error INSERT_DEUDA: {ex.Message}" };
                                Console.WriteLine($"Error INSERT_DEUDA: {ex}");
                            }
                        }
                        break;

                    case "GET_DEUDAS_PENDIENTES":
                        {
                            try
                            {
                                DeudaBLL deudaBLL = new DeudaBLL();
                                List<Deuda> deudas = deudaBLL.ObtenerDeudasPendientes();
                                serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(deudas) };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = $"Error GET_DEUDAS_PENDIENTES: {ex.Message}" };
                                Console.WriteLine($"Error GET_DEUDAS_PENDIENTES: {ex}");
                            }
                        }
                        break;

                    case "GET_DEUDAS_POR_CLIENTE":
                        {
                            try
                            {
                                var requestData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                                int idCliente = (int)requestData.IdCliente;
                                DeudaBLL deudaBLL = new DeudaBLL();
                                List<Deuda> deudas = deudaBLL.ObtenerDeudasPorCliente(idCliente);
                                serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(deudas) };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = $"Error GET_DEUDAS_POR_CLIENTE: {ex.Message}" };
                                Console.WriteLine($"Error GET_DEUDAS_POR_CLIENTE: {ex}");
                            }
                        }
                        break;

                    case "COBRAR_DEUDA":
                        {
                            try
                            {
                                InsertCobroRequest cobroRequest = JsonConvert.DeserializeObject<InsertCobroRequest>(clientRequest.Payload);
                                DeudaBLL deudaBLL = new DeudaBLL();
                                bool ok = deudaBLL.CobrarDeuda(cobroRequest);
                                serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cobro registrado correctamente" : "Error al registrar cobro" };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = $"Error COBRAR_DEUDA: {ex.Message}" };
                                Console.WriteLine($"Error COBRAR_DEUDA: {ex}");
                            }
                        }
                        break;

                    // ============================================================
                    // CASO POR DEFECTO
                    // ============================================================
                    default:
                        serverResponse = new ServerResponse
                        {
                            Exito = false,
                            Mensaje = $"Comando '{clientRequest.Comando}' desconocido."
                        };
                        break;
                }

                // Enviamos respuesta
                string responseJson = JsonConvert.SerializeObject(serverResponse);
                writer.WriteLine(responseJson);
                Console.WriteLine($"[Hilo {threadId}] Enviado: {responseJson}");
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"[Hilo {threadId}] Error de JSON: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Hilo {threadId}] Error: {ex.Message}");
                Console.WriteLine($"[Hilo {threadId}] Stack: {ex.StackTrace}");
                try
                {
                    var errorResponse = new ServerResponse { Exito = false, Mensaje = $"Error interno: {ex.Message}" };
                    writer.WriteLine(JsonConvert.SerializeObject(errorResponse));
                }
                catch { }
            }
            finally
            {
                reader?.Close();
                writer?.Close();
                stream?.Close();
                client.Close();
                Console.WriteLine($"[Hilo {threadId}] Conexión cerrada.");
            }
        }

    }
}