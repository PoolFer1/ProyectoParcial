using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.DAL
{
    public class KardexDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        public bool InsertarMovimiento(Kardex k)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = @"INSERT INTO KARDEX 
                                    (ID_PROD, FECHA_KARDEX, TIPO_MOVIMIENTO, DETALLE_MOVIMIENTO, 
                                     CANTIDAD, PRECIO_UNITARIO, SALDO_ANTERIOR, SALDO_ACTUAL, ID_USER)
                                    VALUES 
                                    (:idp, SYSDATE, :tipo, :det, :cant, :prec, :sant, :sact, :usrid)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("idp", k.IdProd));
                        cmd.Parameters.Add(new OracleParameter("tipo", k.TipoMovimiento));
                        cmd.Parameters.Add(new OracleParameter("det", k.DetalleMovimiento));

                        cmd.Parameters.Add(new OracleParameter("cant", k.Cantidad));
                        cmd.Parameters.Add(new OracleParameter("prec", k.PrecioUnitario));
                        cmd.Parameters.Add(new OracleParameter("sant", k.SaldoAnterior));
                        cmd.Parameters.Add(new OracleParameter("sact", k.SaldoActual));

                        if (k.IdUsuario > 0)
                        {
                            cmd.Parameters.Add(new OracleParameter("usrid", k.IdUsuario));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("usrid", DBNull.Value));
                        }

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error KardexDAL: " + ex.Message);
                return false;
            }
        }

        public List<Kardex> ObtenerTodoElKardex()
        {
            List<Kardex> lista = new List<Kardex>();
            string query = @"SELECT k.ID_KARDEX, k.FECHA_KARDEX, k.TIPO_MOVIMIENTO, 
                            k.DETALLE_MOVIMIENTO, k.CANTIDAD, k.PRECIO_UNITARIO, 
                            k.SALDO_ANTERIOR, k.SALDO_ACTUAL, 
                            p.NOMBRE_PROD 
                     FROM KARDEX k
                     INNER JOIN PRODUCTOS p ON k.ID_PROD = p.ID_PROD
                     ORDER BY k.FECHA_KARDEX DESC";

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Kardex
                            {
                                IdKardex = Convert.ToInt32(reader["ID_KARDEX"]),
                                FechaKardex = Convert.ToDateTime(reader["FECHA_KARDEX"]),
                                TipoMovimiento = reader["TIPO_MOVIMIENTO"].ToString(),
                                DetalleMovimiento = reader["DETALLE_MOVIMIENTO"].ToString(),
                                Cantidad = Convert.ToDecimal(reader["CANTIDAD"]),
                                PrecioUnitario = Convert.ToDecimal(reader["PRECIO_UNITARIO"]),
                                SaldoAnterior = Convert.ToDecimal(reader["SALDO_ANTERIOR"]),
                                SaldoActual = Convert.ToDecimal(reader["SALDO_ACTUAL"]),
                                NombreProducto = reader["NOMBRE_PROD"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error leyendo Kardex: " + ex.Message);
            }
            return lista;
        }
    }
}
