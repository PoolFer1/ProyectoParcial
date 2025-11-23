using System;
using System.Collections.Generic;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.DAL
{
    public class CuentaDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        public List<CuentaBancaria> ObtenerCuentas()
        {
            var cuentas = new List<CuentaBancaria>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_CUENTA, NUMERO_CUENTA, CLIENTE, 
                                       DESCRIPCION, SALDO, MONEDA
                               FROM B_CUENTA_BANCARIA 
                               ORDER BY ID_CUENTA";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cuentas.Add(new CuentaBancaria
                        {
                            IdCuenta = reader.GetInt32(0),
                            NumeroCuenta = reader.GetString(1),
                            Cliente = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Saldo = reader.GetDecimal(4),
                            Moneda = reader.IsDBNull(5) ? "USD" : reader.GetString(5)
                        });
                    }
                }
            }
            return cuentas;
        }

        public bool InsertarCuenta(CuentaBancaria c)
        {
            if (c == null) return false;
            
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO B_CUENTA_BANCARIA 
                               (NUMERO_CUENTA, CLIENTE, DESCRIPCION, SALDO, MONEDA)
                               VALUES (:pNumeroCuenta, :pCliente, :pDescripcion, :pSaldo, :pMoneda)";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pNumeroCuenta", c.NumeroCuenta));
                    cmd.Parameters.Add(new OracleParameter("pCliente", c.Cliente ?? ""));
                    cmd.Parameters.Add(new OracleParameter("pDescripcion", c.Descripcion ?? ""));
                    cmd.Parameters.Add(new OracleParameter("pSaldo", c.Saldo));
                    cmd.Parameters.Add(new OracleParameter("pMoneda", string.IsNullOrEmpty(c.Moneda) ? "USD" : c.Moneda));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool DeleteCuenta(int id)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM B_CUENTA_BANCARIA WHERE ID_CUENTA = :pIdCuenta";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", id));
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool UpdateCuenta(CuentaBancaria c)
        {
            if (c == null) return false;
            
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE B_CUENTA_BANCARIA 
                               SET NUMERO_CUENTA = :pNumeroCuenta,
                                   CLIENTE = :pCliente,
                                   DESCRIPCION = :pDescripcion,
                                   SALDO = :pSaldo,
                                   MONEDA = :pMoneda
                               WHERE ID_CUENTA = :pIdCuenta";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pNumeroCuenta", c.NumeroCuenta));
                    cmd.Parameters.Add(new OracleParameter("pCliente", c.Cliente ?? ""));
                    cmd.Parameters.Add(new OracleParameter("pDescripcion", c.Descripcion ?? ""));
                    cmd.Parameters.Add(new OracleParameter("pSaldo", c.Saldo));
                    cmd.Parameters.Add(new OracleParameter("pMoneda", string.IsNullOrEmpty(c.Moneda) ? "USD" : c.Moneda));
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", c.IdCuenta));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool ActualizarSaldoCuenta(int idCuenta, decimal montoAjuste)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE B_CUENTA_BANCARIA 
                               SET SALDO = SALDO + :pMontoAjuste
                               WHERE ID_CUENTA = :pIdCuenta";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pMontoAjuste", montoAjuste));
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", idCuenta));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public CuentaBancaria ObtenerCuentaPorId(int idCuenta)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_CUENTA, NUMERO_CUENTA, CLIENTE, 
                                       DESCRIPCION, SALDO, MONEDA
                               FROM B_CUENTA_BANCARIA 
                               WHERE ID_CUENTA = :pIdCuenta";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pIdCuenta", idCuenta));
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CuentaBancaria
                            {
                                IdCuenta = reader.GetInt32(0),
                                NumeroCuenta = reader.GetString(1),
                                Cliente = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                Saldo = reader.GetDecimal(4),
                                Moneda = reader.IsDBNull(5) ? "USD" : reader.GetString(5)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
