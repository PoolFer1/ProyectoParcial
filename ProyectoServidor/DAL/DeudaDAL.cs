using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System.Configuration;

namespace ProyectoServidor.DAL
{
    public class DeudaDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        public List<Deuda> ObtenerDeudas()
        {
            var deudas = new List<Deuda>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT d.ID_DEUDA, d.ID_CLIENTE, d.ID_CUENTA, d.NUMERO_FACTURA, 
                                       d.MONTO_DEUDA, d.SALDO_PENDIENTE, d.FECHA_REGISTRO, 
                                       d.DESCRIPCION, d.ESTADO,
                                       cl.NOMBRE_RAZON_SOCIAL, c.NUMERO_CUENTA
                               FROM CC_DEUDA d
                               INNER JOIN CLIENTES cl ON d.ID_CLIENTE = cl.ID_CLIENTE
                               INNER JOIN B_CUENTA_BANCARIA c ON d.ID_CUENTA = c.ID_CUENTA
                               ORDER BY d.FECHA_REGISTRO DESC";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        deudas.Add(new Deuda
                        {
                            IdDeuda = reader.GetInt32(0),
                            IdCliente = reader.GetInt32(1),
                            IdCuenta = reader.GetInt32(2),
                            NumeroFactura = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            MontoDeuda = reader.GetDecimal(4),
                            SaldoPendiente = reader.GetDecimal(5),
                            FechaRegistro = reader.GetDateTime(6),
                            Descripcion = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            Estado = reader.GetString(8),
                            ClienteNombre = reader.GetString(9),
                            NumeroCuenta = reader.GetString(10)
                        });
                    }
                }
            }
            return deudas;
        }

        public List<Deuda> ObtenerDeudasPendientes()
        {
            var deudas = new List<Deuda>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT d.ID_DEUDA, d.ID_CLIENTE, d.ID_CUENTA, d.NUMERO_FACTURA, 
                                       d.MONTO_DEUDA, d.SALDO_PENDIENTE, d.FECHA_REGISTRO, 
                                       d.DESCRIPCION, d.ESTADO,
                                       cl.NOMBRE_RAZON_SOCIAL, c.NUMERO_CUENTA
                               FROM CC_DEUDA d
                               INNER JOIN CLIENTES cl ON d.ID_CLIENTE = cl.ID_CLIENTE
                               INNER JOIN B_CUENTA_BANCARIA c ON d.ID_CUENTA = c.ID_CUENTA
                               WHERE d.ESTADO = 'PENDIENTE' AND d.SALDO_PENDIENTE > 0
                               ORDER BY d.FECHA_REGISTRO DESC";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        deudas.Add(new Deuda
                        {
                            IdDeuda = reader.GetInt32(0),
                            IdCliente = reader.GetInt32(1),
                            IdCuenta = reader.GetInt32(2),
                            NumeroFactura = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            MontoDeuda = reader.GetDecimal(4),
                            SaldoPendiente = reader.GetDecimal(5),
                            FechaRegistro = reader.GetDateTime(6),
                            Descripcion = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            Estado = reader.GetString(8),
                            ClienteNombre = reader.GetString(9),
                            NumeroCuenta = reader.GetString(10)
                        });
                    }
                }
            }
            return deudas;
        }

        public List<Deuda> ObtenerDeudasPorCliente(int idCliente)
        {
            var deudas = new List<Deuda>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT d.ID_DEUDA, d.ID_CLIENTE, d.ID_CUENTA, d.NUMERO_FACTURA, 
                                       d.MONTO_DEUDA, d.SALDO_PENDIENTE, d.FECHA_REGISTRO, 
                                       d.DESCRIPCION, d.ESTADO,
                                       cl.NOMBRE_RAZON_SOCIAL, c.NUMERO_CUENTA
                               FROM CC_DEUDA d
                               INNER JOIN CLIENTES cl ON d.ID_CLIENTE = cl.ID_CLIENTE
                               INNER JOIN B_CUENTA_BANCARIA c ON d.ID_CUENTA = c.ID_CUENTA
                               WHERE d.ID_CLIENTE = :pIdCliente 
                                 AND d.ESTADO = 'PENDIENTE' 
                                 AND d.SALDO_PENDIENTE > 0
                               ORDER BY d.FECHA_REGISTRO DESC";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdCliente", idCliente));
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            deudas.Add(new Deuda
                            {
                                IdDeuda = reader.GetInt32(0),
                                IdCliente = reader.GetInt32(1),
                                IdCuenta = reader.GetInt32(2),
                                NumeroFactura = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                MontoDeuda = reader.GetDecimal(4),
                                SaldoPendiente = reader.GetDecimal(5),
                                FechaRegistro = reader.GetDateTime(6),
                                Descripcion = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                Estado = reader.GetString(8),
                                ClienteNombre = reader.GetString(9),
                                NumeroCuenta = reader.GetString(10)
                            });
                        }
                    }
                }
            }
            return deudas;
        }

        public bool InsertarDeuda(InsertDeudaRequest deuda)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO CC_DEUDA (ID_CLIENTE, ID_CUENTA, NUMERO_FACTURA, 
                                                       MONTO_DEUDA, SALDO_PENDIENTE, DESCRIPCION, ESTADO)
                               VALUES (:pIdCliente, :pIdCuenta, :pNumeroFactura, 
                                       :pMontoDeuda, :pSaldoPendiente, :pDescripcion, 'PENDIENTE')";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdCliente", deuda.IdCliente));
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", deuda.IdCuenta));
                    cmd.Parameters.Add(new OracleParameter("pNumeroFactura", deuda.NumeroFactura ?? ""));
                    cmd.Parameters.Add(new OracleParameter("pMontoDeuda", deuda.MontoDeuda));
                    cmd.Parameters.Add(new OracleParameter("pSaldoPendiente", deuda.MontoDeuda));
                    cmd.Parameters.Add(new OracleParameter("pDescripcion", deuda.Descripcion ?? ""));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool ActualizarSaldoPendiente(int idDeuda, decimal montoCobrado)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE CC_DEUDA 
                               SET SALDO_PENDIENTE = SALDO_PENDIENTE - :pMontoCobrado,
                                   ESTADO = CASE 
                                              WHEN (SALDO_PENDIENTE - :pMontoCobrado) <= 0 THEN 'PAGADO'
                                              ELSE 'PENDIENTE'
                                            END
                               WHERE ID_DEUDA = :pIdDeuda";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pMontoCobrado", montoCobrado));
                    cmd.Parameters.Add(new OracleParameter("pMontoCobrado", montoCobrado));
                    cmd.Parameters.Add(new OracleParameter("pIdDeuda", idDeuda));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool InsertarCobro(InsertCobroRequest cobro)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO CC_COBRO (ID_DEUDA, ID_CUENTA, MONTO_COBRADO, DESCRIPCION)
                               VALUES (:pIdDeuda, :pIdCuenta, :pMontoCobrado, :pDescripcion)";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdDeuda", cobro.IdDeuda));
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", cobro.IdCuenta));
                    cmd.Parameters.Add(new OracleParameter("pMontoCobrado", cobro.MontoCobrado));
                    cmd.Parameters.Add(new OracleParameter("pDescripcion", cobro.Descripcion));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public Deuda ObtenerDeudaPorId(int idDeuda)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT d.ID_DEUDA, d.ID_CLIENTE, d.ID_CUENTA, d.NUMERO_FACTURA, 
                                       d.MONTO_DEUDA, d.SALDO_PENDIENTE, d.FECHA_REGISTRO, 
                                       d.DESCRIPCION, d.ESTADO,
                                       cl.NOMBRE_RAZON_SOCIAL, c.NUMERO_CUENTA
                               FROM CC_DEUDA d
                               INNER JOIN CLIENTES cl ON d.ID_CLIENTE = cl.ID_CLIENTE
                               INNER JOIN B_CUENTA_BANCARIA c ON d.ID_CUENTA = c.ID_CUENTA
                               WHERE d.ID_DEUDA = :pIdDeuda";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdDeuda", idDeuda));
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Deuda
                            {
                                IdDeuda = reader.GetInt32(0),
                                IdCliente = reader.GetInt32(1),
                                IdCuenta = reader.GetInt32(2),
                                NumeroFactura = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                MontoDeuda = reader.GetDecimal(4),
                                SaldoPendiente = reader.GetDecimal(5),
                                FechaRegistro = reader.GetDateTime(6),
                                Descripcion = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                Estado = reader.GetString(8),
                                ClienteNombre = reader.GetString(9),
                                NumeroCuenta = reader.GetString(10)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
