using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoServidor.DAL
{
    public class ClienteDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        public bool InsertarCliente(Cliente c)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // Usamos la secuencia SEQ_CLIENTES que creamos antes
                    string query = @"INSERT INTO CLIENTES 
                                   (ID_CLIENTE, CEDULA_RUC, NOMBRE_RAZON_SOCIAL, DIRECCION, TELEFONO, EMAIL, ESTADO)
                                   VALUES 
                                   (SEQ_CLIENTES.NEXTVAL, :ced, :nom, :dir, :tel, :mail, :est)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("ced", c.CedulaRuc));
                        cmd.Parameters.Add(new OracleParameter("nom", c.Nombre));
                        cmd.Parameters.Add(new OracleParameter("dir", c.Direccion ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("tel", c.Telefono ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("mail", c.Email ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("est", c.Estado ?? (object)DBNull.Value));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error insertando cliente: " + ex.Message);
                return false;
            }
        }

        public bool ActualizarCliente(Cliente c)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = @"UPDATE CLIENTES SET 
                                     CEDULA_RUC = :ced,
                                     NOMBRE_RAZON_SOCIAL = :nom,
                                     DIRECCION = :dir,
                                     TELEFONO = :tel,
                                     EMAIL = :mail
                                     WHERE ID_CLIENTE = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("ced", c.CedulaRuc));
                        cmd.Parameters.Add(new OracleParameter("nom", c.Nombre));
                        cmd.Parameters.Add(new OracleParameter("dir", c.Direccion ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("tel", c.Telefono ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("mail", c.Email ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("id", c.IdCliente));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error actualizando cliente: " + ex.Message);
                return false;
            }
        }

        // En DAL/ClienteDAL.cs

        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ID_CLIENTE, CEDULA_RUC, NOMBRE_RAZON_SOCIAL, DIRECCION, TELEFONO, EMAIL, ESTADO FROM CLIENTES ORDER BY NOMBRE_RAZON_SOCIAL ASC";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = Convert.ToInt32(reader["ID_CLIENTE"]),
                                CedulaRuc = reader["CEDULA_RUC"].ToString(),
                                Nombre = reader["NOMBRE_RAZON_SOCIAL"].ToString(),
                                Direccion = reader["DIRECCION"].ToString(),
                                Telefono = reader["TELEFONO"].ToString(),
                                Email = reader["EMAIL"].ToString(),
                                Estado = reader["ESTADO"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al listar clientes: " + ex.Message);
            }
            return lista;
        }

        public bool EliminarCliente(int id)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // OJO: Si el cliente tiene ventas o cobros, esto fallará por integridad referencial.
                    // Lo ideal sería cambiar ESTADO a 'I' (Inactivo), pero aquí hacemos DELETE físico.
                    string query = "DELETE FROM CLIENTES WHERE ID_CLIENTE = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", id));
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error eliminando cliente: " + ex.Message);
                return false;
            }
        }


        // En ProyectoServidor.DAL.ClienteDAL

        public List<dynamic> ObtenerListaClientesParaCombo()
        {
            var lista = new List<dynamic>();
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();

                    // --- CAMBIO AQUÍ: USAMOS DISTINCT Y INNER JOIN ---
                    string query = @"SELECT DISTINCT c.ID_CLIENTE, c.NOMBRE_RAZON_SOCIAL 
                             FROM CLIENTES c
                             INNER JOIN FACTURAS_CAB f ON c.ID_CLIENTE = f.ID_CLIENTE
                             ORDER BY c.NOMBRE_RAZON_SOCIAL ASC";
                    // ------------------------------------------------

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new
                            {
                                IdCliente = Convert.ToInt32(reader["ID_CLIENTE"]),
                                Nombre = reader["NOMBRE_RAZON_SOCIAL"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error listando clientes con compras: " + ex.Message);
            }
            return lista;
        }
    }
}
