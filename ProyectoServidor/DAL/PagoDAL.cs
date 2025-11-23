using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System.Configuration;
using Newtonsoft.Json;

namespace ProyectoServidor.DAL
{
    public class PagoDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        public List<PagoDet> ObtenerTodos()
        {
            var pagos = new List<PagoDet>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.ID_PAGO, p.FACTURA_ID, p.FECHA_PAGO, p.FORMA_PAGO_ID, p.VALOR, 
                                       p.COBRADOR_ID, p.NUMERO_DOCUMENTO, p.OBSERVACIONES, p.INTEGRADO_CONTAB,
                                       f.NUMERO_FACTURA, fp.NOMBRE AS FORMA_PAGO, c.NOMBRE AS COBRADOR
                               FROM CC_PAGO_DET p
                               INNER JOIN CC_FACTURA_CAB f ON p.FACTURA_ID = f.ID_FACTURA
                               INNER JOIN CC_FORMA_PAGO fp ON p.FORMA_PAGO_ID = fp.ID_FORMA_PAGO
                               INNER JOIN CC_COBRADOR c ON p.COBRADOR_ID = c.ID_COBRADOR
                               ORDER BY p.FECHA_PAGO DESC";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        pagos.Add(new PagoDet
                        {
                            IdPago = reader.GetInt32(0),
                            FacturaId = reader.GetInt32(1),
                            FechaPago = reader.GetDateTime(2),
                            FormaPagoId = reader.GetInt32(3),
                            Valor = reader.GetDecimal(4),
                            CobradorId = reader.GetInt32(5),
                            NumeroDocumento = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Observaciones = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            IntegradoContab = reader.IsDBNull(8) ? "N" : reader.GetString(8),
                            NumeroFactura = reader.IsDBNull(9) ? "" : reader.GetString(9),
                            FormaPagoNombre = reader.IsDBNull(10) ? "" : reader.GetString(10),
                            CobradorNombre = reader.IsDBNull(11) ? "" : reader.GetString(11)
                        });
                    }
                }
            }
            return pagos;
        }

        public List<PagoDet> ObtenerPorFactura(int facturaId)
        {
            var pagos = new List<PagoDet>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.ID_PAGO, p.FACTURA_ID, p.FECHA_PAGO, p.FORMA_PAGO_ID, p.VALOR, 
                                       p.COBRADOR_ID, p.NUMERO_DOCUMENTO, p.OBSERVACIONES, p.INTEGRADO_CONTAB,
                                       f.NUMERO_FACTURA, fp.NOMBRE AS FORMA_PAGO, c.NOMBRE AS COBRADOR
                               FROM CC_PAGO_DET p
                               INNER JOIN CC_FACTURA_CAB f ON p.FACTURA_ID = f.ID_FACTURA
                               INNER JOIN CC_FORMA_PAGO fp ON p.FORMA_PAGO_ID = fp.ID_FORMA_PAGO
                               INNER JOIN CC_COBRADOR c ON p.COBRADOR_ID = c.ID_COBRADOR
                               WHERE p.FACTURA_ID = :pFacturaId
                               ORDER BY p.FECHA_PAGO DESC";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pFacturaId", facturaId));
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pagos.Add(new PagoDet
                            {
                                IdPago = reader.GetInt32(0),
                                FacturaId = reader.GetInt32(1),
                                FechaPago = reader.GetDateTime(2),
                                FormaPagoId = reader.GetInt32(3),
                                Valor = reader.GetDecimal(4),
                                CobradorId = reader.GetInt32(5),
                                NumeroDocumento = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                Observaciones = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                IntegradoContab = reader.IsDBNull(8) ? "N" : reader.GetString(8),
                                NumeroFactura = reader.IsDBNull(9) ? "" : reader.GetString(9),
                                FormaPagoNombre = reader.IsDBNull(10) ? "" : reader.GetString(10),
                                CobradorNombre = reader.IsDBNull(11) ? "" : reader.GetString(11)
                            });
                        }
                    }
                }
            }
            return pagos;
        }

        public bool InsertarPago(InsertPagoRequest pago)
        {
            OracleConnection conn = null;
            OracleTransaction transaction = null;

            try
            {
                conn = new OracleConnection(connectionString);
                conn.Open();
                transaction = conn.BeginTransaction();

                // 1. Insertar el pago
                string queryPago = @"INSERT INTO CC_PAGO_DET 
                                   (FACTURA_ID, FECHA_PAGO, FORMA_PAGO_ID, VALOR, COBRADOR_ID, NUMERO_DOCUMENTO, OBSERVACIONES) 
                                   VALUES (:pFacturaId, :pFecha, :pFormaPagoId, :pValor, :pCobradorId, :pNumDoc, :pObs)";
                
                using (var cmdPago = new OracleCommand(queryPago, conn))
                {
                    cmdPago.Transaction = transaction;
                    cmdPago.Parameters.Add(new OracleParameter("pFacturaId", pago.FacturaId));
                    cmdPago.Parameters.Add(new OracleParameter("pFecha", pago.FechaPago));
                    cmdPago.Parameters.Add(new OracleParameter("pFormaPagoId", pago.FormaPagoId));
                    cmdPago.Parameters.Add(new OracleParameter("pValor", pago.Valor));
                    cmdPago.Parameters.Add(new OracleParameter("pCobradorId", pago.CobradorId));
                    cmdPago.Parameters.Add(new OracleParameter("pNumDoc", pago.NumeroDocumento ?? ""));
                    cmdPago.Parameters.Add(new OracleParameter("pObs", pago.Observaciones ?? ""));
                    
                    cmdPago.ExecuteNonQuery();
                }

                // 2. Actualizar saldo de factura
                string querySaldo = @"UPDATE CC_FACTURA_CAB 
                                     SET SALDO_PENDIENTE = SALDO_PENDIENTE - :pValor,
                                         ESTADO = CASE 
                                             WHEN (SALDO_PENDIENTE - :pValor) <= 0 THEN 'PAGADO_TOTAL'
                                             WHEN (SALDO_PENDIENTE - :pValor) < VALOR_TOTAL THEN 'PAGADO_PARCIAL'
                                             ELSE 'PENDIENTE'
                                         END
                                     WHERE ID_FACTURA = :pFacturaId";
                
                using (var cmdSaldo = new OracleCommand(querySaldo, conn))
                {
                    cmdSaldo.Transaction = transaction;
                    cmdSaldo.Parameters.Add(new OracleParameter("pValor", pago.Valor));
                    cmdSaldo.Parameters.Add(new OracleParameter("pFacturaId", pago.FacturaId));
                    cmdSaldo.ExecuteNonQuery();
                }

                // 3. Crear asiento contable (Debe: Bancos, Haber: CxC)
                var asientoData = new
                {
                    FacturaId = pago.FacturaId,
                    FechaPago = pago.FechaPago,
                    Valor = pago.Valor,
                    FormaPagoId = pago.FormaPagoId,
                    CobradorId = pago.CobradorId,
                    NumeroDocumento = pago.NumeroDocumento,
                    Observaciones = pago.Observaciones,
                    Asiento = new[]
                    {
                        new { Cuenta = "BANCOS", Debe = pago.Valor, Haber = 0m },
                        new { Cuenta = "CUENTAS_POR_COBRAR", Debe = 0m, Haber = pago.Valor }
                    }
                };

                string queryAsiento = @"INSERT INTO B_ASIENTO_CONTABLE (FECHA, REFERENCIA, ORIGEN, JSON_PAYLOAD) 
                                      VALUES (:pFecha, :pRef, 'CXC_PAGO', :pJson)";
                
                using (var cmdAsiento = new OracleCommand(queryAsiento, conn))
                {
                    cmdAsiento.Transaction = transaction;
                    cmdAsiento.Parameters.Add(new OracleParameter("pFecha", pago.FechaPago));
                    cmdAsiento.Parameters.Add(new OracleParameter("pRef", $"PAGO FACTURA #{pago.FacturaId}"));
                    cmdAsiento.Parameters.Add(new OracleParameter("pJson", JsonConvert.SerializeObject(asientoData)));
                    cmdAsiento.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar pago: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                
                if (transaction != null)
                {
                    try { transaction.Rollback(); } catch { }
                }
                return false;
            }
            finally
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM CC_PAGO_DET WHERE ID_PAGO = :pId";
                    
                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pId", id));
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar pago: {ex.Message}");
                return false;
            }
        }

        // Reporte de recaudación por cobrador
        public List<RecaudacionCobrador> ObtenerRecaudacionPorCobrador()
        {
            var recaudacion = new List<RecaudacionCobrador>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                                   c.NOMBRE AS COBRADOR,
                                   fp.NOMBRE AS FORMA_PAGO,
                                   SUM(p.VALOR) AS TOTAL_RECAUDADO
                               FROM CC_PAGO_DET p
                               INNER JOIN CC_COBRADOR c ON p.COBRADOR_ID = c.ID_COBRADOR
                               INNER JOIN CC_FORMA_PAGO fp ON p.FORMA_PAGO_ID = fp.ID_FORMA_PAGO
                               GROUP BY c.NOMBRE, fp.NOMBRE
                               ORDER BY c.NOMBRE, fp.NOMBRE";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        recaudacion.Add(new RecaudacionCobrador
                        {
                            CobradorNombre = reader.IsDBNull(0) ? "" : reader.GetString(0),
                            FormaPago = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            TotalRecaudado = reader.GetDecimal(2)
                        });
                    }
                }
            }
            return recaudacion;
        }
    }
}
