using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System.Configuration;

namespace ProyectoServidor.DAL
{
    public class FormaPagoDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        public List<FormaPago> ObtenerTodos()
        {
            var formasPago = new List<FormaPago>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_FORMA_PAGO, CODIGO, NOMBRE, DESCRIPCION, ACTIVO 
                               FROM CC_FORMA_PAGO 
                               ORDER BY NOMBRE";
                
                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        formasPago.Add(new FormaPago
                        {
                            IdFormaPago = reader.GetInt32(0),
                            Codigo = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Nombre = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Activo = reader.IsDBNull(4) ? "S" : reader.GetString(4)
                        });
                    }
                }
            }
            return formasPago;
        }

        public FormaPago ObtenerPorId(int id)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_FORMA_PAGO, CODIGO, NOMBRE, DESCRIPCION, ACTIVO 
                               FROM CC_FORMA_PAGO 
                               WHERE ID_FORMA_PAGO = :pId";
                
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pId", id));
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new FormaPago
                            {
                                IdFormaPago = reader.GetInt32(0),
                                Codigo = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                Nombre = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                Activo = reader.IsDBNull(4) ? "S" : reader.GetString(4)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Insertar(InsertFormaPagoRequest formaPago)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO CC_FORMA_PAGO (CODIGO, NOMBRE, DESCRIPCION, ACTIVO) 
                                   VALUES (:pCodigo, :pNombre, :pDescripcion, 'S')";
                    
                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pCodigo", formaPago.Codigo));
                        cmd.Parameters.Add(new OracleParameter("pNombre", formaPago.Nombre));
                        cmd.Parameters.Add(new OracleParameter("pDescripcion", formaPago.Descripcion ?? ""));
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar forma de pago: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public bool Actualizar(int id, InsertFormaPagoRequest formaPago)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE CC_FORMA_PAGO 
                                   SET CODIGO = :pCodigo, 
                                       NOMBRE = :pNombre, 
                                       DESCRIPCION = :pDescripcion 
                                   WHERE ID_FORMA_PAGO = :pId";
                    
                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pCodigo", formaPago.Codigo));
                        cmd.Parameters.Add(new OracleParameter("pNombre", formaPago.Nombre));
                        cmd.Parameters.Add(new OracleParameter("pDescripcion", formaPago.Descripcion ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pId", id));
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar forma de pago: {ex.Message}");
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM CC_FORMA_PAGO WHERE ID_FORMA_PAGO = :pId";
                    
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
                Console.WriteLine($"Error al eliminar forma de pago: {ex.Message}");
                return false;
            }
        }

        public bool CambiarEstado(int id, string activo)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE CC_FORMA_PAGO SET ACTIVO = :pActivo WHERE ID_FORMA_PAGO = :pId";
                    
                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pActivo", activo));
                        cmd.Parameters.Add(new OracleParameter("pId", id));
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cambiar estado de forma de pago: {ex.Message}");
                return false;
            }
        }
    }
}
