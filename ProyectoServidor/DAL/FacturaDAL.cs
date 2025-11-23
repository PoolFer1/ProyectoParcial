using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoServidor.DAL
{
    public class FacturaDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;
        public string ObtenerProximoNumero()
        {
            string proximo = "000001";

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT MAX(NUMERO_FACTURA) FROM FACTURAS_CAB";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            string ultimo = result.ToString();
                            if (int.TryParse(ultimo, out int n))
                            {
                                proximo = (n + 1).ToString("D6");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error obteniendo número factura: " + ex.Message);
            }
            return proximo;
        }

        public bool GuardarFactura(FacturaCabecera factura)
        {
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();

                OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    string queryCab = @"INSERT INTO FACTURAS_CAB 
                                      (ID_FACTURA, NUMERO_FACTURA, ID_CLIENTE, FECHA, FORMA_PAGO, ID_BANCO, TOTAL, ESTADO) 
                                      VALUES 
                                      (SEQ_FACTURAS_CAB.NEXTVAL, :num, :cli, :fec, :fp, :banc, :tot, 'A') 
                                      RETURNING ID_FACTURA INTO :idOut";

                    int idFacturaGenerado = 0;

                    using (OracleCommand cmd = new OracleCommand(queryCab, con))
                    {
                        cmd.Transaction = transaction; 
                        cmd.Parameters.Add(new OracleParameter("num", factura.NumeroFactura));
                        cmd.Parameters.Add(new OracleParameter("cli", factura.IdCliente));
                        cmd.Parameters.Add(new OracleParameter("fec", factura.Fecha));
                        cmd.Parameters.Add(new OracleParameter("fp", factura.FormaPago));
                        cmd.Parameters.Add(new OracleParameter("banc", factura.IdBanco ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("tot", factura.Total));

                        OracleParameter outParam = new OracleParameter("idOut", OracleDbType.Int32, ParameterDirection.Output);
                        cmd.Parameters.Add(outParam);

                        cmd.ExecuteNonQuery();

                        if (outParam.Value != null)
                            idFacturaGenerado = int.Parse(outParam.Value.ToString());
                    }

                    foreach (var item in factura.Detalles)
                    {
                        decimal saldoAnterior = 0;
                        string queryGetStock = "SELECT STOCK_PROD FROM PRODUCTOS WHERE ID_PROD = :idp";

                        using (OracleCommand cmdStock = new OracleCommand(queryGetStock, con))
                        {
                            cmdStock.Transaction = transaction;
                            cmdStock.Parameters.Add(new OracleParameter("idp", item.IdProd));
                            object res = cmdStock.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                                saldoAnterior = Convert.ToDecimal(res);
                        }

                        decimal saldoActual = saldoAnterior - item.Cantidad;

                        string queryDet = @"INSERT INTO FACTURAS_DET 
                                          (ID_DETALLE, ID_FACTURA, ID_PROD, CANTIDAD, PRECIO_UNITARIO, SUBTOTAL) 
                                          VALUES 
                                          (SEQ_FACTURAS_DET.NEXTVAL, :idf, :idp, :cant, :prec, :sub)";

                        using (OracleCommand cmdD = new OracleCommand(queryDet, con))
                        {
                            cmdD.Transaction = transaction;
                            cmdD.Parameters.Add(new OracleParameter("idf", idFacturaGenerado));
                            cmdD.Parameters.Add(new OracleParameter("idp", item.IdProd));
                            cmdD.Parameters.Add(new OracleParameter("cant", item.Cantidad));
                            cmdD.Parameters.Add(new OracleParameter("prec", item.PrecioUnitario));
                            cmdD.Parameters.Add(new OracleParameter("sub", item.Subtotal));
                            cmdD.ExecuteNonQuery();
                        }

                        string queryUpd = "UPDATE PRODUCTOS SET STOCK_PROD = :nuevoStock WHERE ID_PROD = :idp";

                        using (OracleCommand cmdU = new OracleCommand(queryUpd, con))
                        {
                            cmdU.Transaction = transaction;
                            cmdU.Parameters.Add(new OracleParameter("nuevoStock", saldoActual));
                            cmdU.Parameters.Add(new OracleParameter("idp", item.IdProd));
                            cmdU.ExecuteNonQuery();
                        }

                        string queryKar = @"INSERT INTO KARDEX 
                                            (ID_KARDEX, ID_PROD, FECHA_KARDEX, TIPO_MOVIMIENTO, DETALLE_MOVIMIENTO, 
                                             CANTIDAD, PRECIO_UNITARIO, SALDO_ANTERIOR, SALDO_ACTUAL, ID_USER)
                                            VALUES 
                                            (SEQ_KARDEX.NEXTVAL, :idp, SYSDATE, 'SALIDA (VENTA)', :det, 
                                             :cant, :prec, :sant, :sact, 1)";

                        using (OracleCommand cmdK = new OracleCommand(queryKar, con))
                        {
                            cmdK.Transaction = transaction;
                            cmdK.Parameters.Add(new OracleParameter("idp", item.IdProd));
                            cmdK.Parameters.Add(new OracleParameter("det", "Venta Factura: " + factura.NumeroFactura));
                            cmdK.Parameters.Add(new OracleParameter("cant", item.Cantidad));
                            cmdK.Parameters.Add(new OracleParameter("prec", item.PrecioUnitario));
                            cmdK.Parameters.Add(new OracleParameter("sant", saldoAnterior));
                            cmdK.Parameters.Add(new OracleParameter("sact", saldoActual));
                            cmdK.ExecuteNonQuery();
                        }
                    }

                    // Registrar asiento contable por la venta de factura
                    // TEMPORALMENTE DESHABILITADO - Requiere que exista CAB_ID en B_TRANSACCION_CAB
                    try
                    {
                        string queryAsiento = @"INSERT INTO B_TRANSACCION_DET 
                                               (ID_DET, CAB_ID, FECHA, TIPO_ID, VALOR, DESCRIPCION) 
                                               VALUES 
                                               (NULL, 1, SYSDATE, 1, :valor, :descripcion)";

                        using (OracleCommand cmdAsiento = new OracleCommand(queryAsiento, con))
                        {
                            cmdAsiento.Transaction = transaction;
                            cmdAsiento.Parameters.Add(new OracleParameter("valor", factura.Total));
                            cmdAsiento.Parameters.Add(new OracleParameter("descripcion", "Venta Factura N° " + factura.NumeroFactura));
                            cmdAsiento.ExecuteNonQuery();
                        }
                    }
                    catch (Exception exAsiento)
                    {
                        // Si falla el asiento contable, continuar de todos modos
                        Console.WriteLine($"Warning: No se pudo registrar asiento contable: {exAsiento.Message}");
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("Error crítico guardando factura: " + ex.Message);
                    return false;
                }
            }
        }

        // En ProyectoServidor.DAL.FacturaDAL

        // Agregamos parámetros para cliente y forma de pago
        public List<dynamic> ObtenerReporteFacturas(DateTime desde, DateTime hasta, int idCliente, string formaPago)
        {
            var lista = new List<dynamic>();
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();

                    // LOGICA SQL:
                    // (:cli = 0) -> Si enviamos 0, ignora el filtro de cliente.
                    // (:fp = 'TODAS') -> Si enviamos 'TODAS', ignora el filtro de pago.

                    string query = @"SELECT f.ID_FACTURA, f.NUMERO_FACTURA, c.NOMBRE_RAZON_SOCIAL, f.FECHA, f.FORMA_PAGO, f.TOTAL, f.ESTADO 
                             FROM FACTURAS_CAB f
                             INNER JOIN CLIENTES c ON f.ID_CLIENTE = c.ID_CLIENTE
                             WHERE (f.FECHA >= :d1 AND f.FECHA <= :d2)
                             AND (:cli = 0 OR f.ID_CLIENTE = :cli)
                             AND (:fp = 'TODAS' OR f.FORMA_PAGO = :fp)
                             ORDER BY f.NUMERO_FACTURA DESC";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("d1", desde.Date));
                        cmd.Parameters.Add(new OracleParameter("d2", hasta.Date.AddDays(1).AddSeconds(-1)));
                        cmd.Parameters.Add(new OracleParameter("cli", idCliente));
                        cmd.Parameters.Add(new OracleParameter("cli", idCliente)); // Se repite por la lógica OR en Oracle a veces necesario, o usa nombres distintos si da error.
                        cmd.Parameters.Add(new OracleParameter("fp", formaPago));
                        cmd.Parameters.Add(new OracleParameter("fp", formaPago));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new
                                {
                                    IdFactura = Convert.ToInt32(reader["ID_FACTURA"]),
                                    Numero = reader["NUMERO_FACTURA"].ToString(),
                                    Cliente = reader["NOMBRE_RAZON_SOCIAL"].ToString(),
                                    Fecha = Convert.ToDateTime(reader["FECHA"]).ToShortDateString(),
                                    FormaPago = reader["FORMA_PAGO"].ToString(),
                                    Total = Convert.ToDecimal(reader["TOTAL"]),
                                    Estado = reader["ESTADO"].ToString() == "A" ? "Activa" : "Anulada"
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reporte: " + ex.Message);
            }
            return lista;
        }

        public bool AnularFactura(int idFactura)
        {
            using (OracleConnection con = new OracleConnection(connectionString))
            {
                con.Open();
                OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    string queryCheck = "SELECT ESTADO, NUMERO_FACTURA FROM FACTURAS_CAB WHERE ID_FACTURA = :id";
                    string estadoActual = "";
                    string numeroFac = "";

                    using (OracleCommand cmdCheck = new OracleCommand(queryCheck, con))
                    {
                        cmdCheck.Transaction = transaction;
                        cmdCheck.Parameters.Add(new OracleParameter("id", idFactura));
                        using (OracleDataReader r = cmdCheck.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                estadoActual = r["ESTADO"].ToString();
                                numeroFac = r["NUMERO_FACTURA"].ToString();
                            }
                        }
                    }

                    if (estadoActual == "I") return false;

                    var detalles = new List<dynamic>();
                    string queryDet = "SELECT ID_PROD, CANTIDAD FROM FACTURAS_DET WHERE ID_FACTURA = :id";

                    using (OracleCommand cmdDet = new OracleCommand(queryDet, con))
                    {
                        cmdDet.Transaction = transaction;
                        cmdDet.Parameters.Add(new OracleParameter("id", idFactura));
                        using (OracleDataReader r = cmdDet.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                detalles.Add(new
                                {
                                    IdProd = Convert.ToInt32(r["ID_PROD"]),
                                    Cantidad = Convert.ToDecimal(r["CANTIDAD"])
                                });
                            }
                        }
                    }

                    foreach (var item in detalles)
                    {
                        int idProd = item.IdProd;
                        decimal cantidadDevolver = item.Cantidad;

                        decimal stockActualEnBd = 0;
                        decimal precioProd = 0;
                        string queryStock = "SELECT STOCK_PROD, PRECIO_PROD FROM PRODUCTOS WHERE ID_PROD = :idp";
                        using (OracleCommand cmdS = new OracleCommand(queryStock, con))
                        {
                            cmdS.Transaction = transaction;
                            cmdS.Parameters.Add(new OracleParameter("idp", idProd));
                            using (OracleDataReader r = cmdS.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    stockActualEnBd = Convert.ToDecimal(r["STOCK_PROD"]);
                                    precioProd = Convert.ToDecimal(r["PRECIO_PROD"]);
                                }
                            }
                        }

                        decimal nuevoStock = stockActualEnBd + cantidadDevolver;

                        string queryUpd = "UPDATE PRODUCTOS SET STOCK_PROD = :stk WHERE ID_PROD = :idp";
                        using (OracleCommand cmdU = new OracleCommand(queryUpd, con))
                        {
                            cmdU.Transaction = transaction;
                            cmdU.Parameters.Add(new OracleParameter("stk", nuevoStock));
                            cmdU.Parameters.Add(new OracleParameter("idp", idProd));
                            cmdU.ExecuteNonQuery();
                        }

                        string queryK = @"INSERT INTO KARDEX 
                                (ID_KARDEX, ID_PROD, FECHA_KARDEX, TIPO_MOVIMIENTO, DETALLE_MOVIMIENTO, 
                                 CANTIDAD, PRECIO_UNITARIO, SALDO_ANTERIOR, SALDO_ACTUAL, ID_USER)
                                VALUES 
                                (SEQ_KARDEX.NEXTVAL, :idp, SYSDATE, 'ENTRADA (ANULACION)', :det, 
                                 :cant, :prec, :sant, :sact, 1)";

                        using (OracleCommand cmdK = new OracleCommand(queryK, con))
                        {
                            cmdK.Transaction = transaction;
                            cmdK.Parameters.Add(new OracleParameter("idp", idProd));
                            cmdK.Parameters.Add(new OracleParameter("det", "Anulación Factura: " + numeroFac));
                            cmdK.Parameters.Add(new OracleParameter("cant", cantidadDevolver));
                            cmdK.Parameters.Add(new OracleParameter("prec", precioProd));
                            cmdK.Parameters.Add(new OracleParameter("sant", stockActualEnBd));
                            cmdK.Parameters.Add(new OracleParameter("sact", nuevoStock));
                            cmdK.ExecuteNonQuery();
                        }
                    }

                    string queryAnular = "UPDATE FACTURAS_CAB SET ESTADO = 'I' WHERE ID_FACTURA = :id";
                    using (OracleCommand cmdA = new OracleCommand(queryAnular, con))
                    {
                        cmdA.Transaction = transaction;
                        cmdA.Parameters.Add(new OracleParameter("id", idFactura));
                        cmdA.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("Error anulando factura: " + ex.Message);
                    return false;
                }
            }
        }

        // En FacturaDAL.cs

        public List<dynamic> ObtenerDetalleFactura(int idFactura)
        {
            var lista = new List<dynamic>();
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // JOIN para traer el nombre del producto
                    string query = @"SELECT p.NOMBRE_PROD, d.CANTIDAD, d.PRECIO_UNITARIO, d.SUBTOTAL 
                             FROM FACTURAS_DET d
                             INNER JOIN PRODUCTOS p ON d.ID_PROD = p.ID_PROD
                             WHERE d.ID_FACTURA = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", idFactura));
                        using (OracleDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                lista.Add(new
                                {
                                    Producto = r["NOMBRE_PROD"].ToString(),
                                    Cantidad = Convert.ToDecimal(r["CANTIDAD"]),
                                    Precio = Convert.ToDecimal(r["PRECIO_UNITARIO"]),
                                    Subtotal = Convert.ToDecimal(r["SUBTOTAL"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error obteniendo detalle: " + ex.Message);
            }
            return lista;
        }

        public List<FacturaCab> ObtenerTodos()
        {
            var facturas = new List<FacturaCab>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_FACTURA, NUMERO_FACTURA, FECHA, VALOR_TOTAL, CLIENTE, 
                                       RUC_CLIENTE, DIRECCION_CLIENTE, SALDO_PENDIENTE, ESTADO, ORIGEN, INTEGRADO_CONTAB 
                               FROM CC_FACTURA_CAB 
                               ORDER BY FECHA DESC";

                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        facturas.Add(new FacturaCab
                        {
                            IdFactura = reader.GetInt32(0),
                            NumeroFactura = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Fecha = reader.GetDateTime(2),
                            ValorTotal = reader.GetDecimal(3),
                            Cliente = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            RucCliente = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            DireccionCliente = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            SaldoPendiente = reader.GetDecimal(7),
                            Estado = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            Origen = reader.IsDBNull(9) ? "" : reader.GetString(9),
                            IntegradoContab = reader.IsDBNull(10) ? "N" : reader.GetString(10)
                        });
                    }
                }
            }
            return facturas;
        }


        public List<EstadoCuentaFactura> ObtenerEstadoCuenta()
        {
            var estadoCuenta = new List<EstadoCuentaFactura>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                                   f.NUMERO_FACTURA,
                                   f.FECHA,
                                   f.CLIENTE,
                                   f.VALOR_TOTAL,
                                   NVL(SUM(p.VALOR), 0) AS TOTAL_PAGADO,
                                   f.SALDO_PENDIENTE,
                                   f.ESTADO
                               FROM CC_FACTURA_CAB f
                               LEFT JOIN CC_PAGO_DET p ON f.ID_FACTURA = p.FACTURA_ID
                               GROUP BY f.NUMERO_FACTURA, f.FECHA, f.CLIENTE, f.VALOR_TOTAL, f.SALDO_PENDIENTE, f.ESTADO
                               ORDER BY f.FECHA DESC";

                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        estadoCuenta.Add(new EstadoCuentaFactura
                        {
                            NumeroFactura = reader.IsDBNull(0) ? "" : reader.GetString(0),
                            Fecha = reader.GetDateTime(1),
                            Cliente = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            ValorFactura = reader.GetDecimal(3),
                            TotalPagado = reader.GetDecimal(4),
                            SaldoPorCobrar = reader.GetDecimal(5),
                            Estado = reader.IsDBNull(6) ? "" : reader.GetString(6)
                        });
                    }
                }
            }
            return estadoCuenta;
        }
    }
}
