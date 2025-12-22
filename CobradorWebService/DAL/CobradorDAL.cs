using Oracle.ManagedDataAccess.Client;
using CobradorWebService.Modelos;
using System.Configuration;

namespace CobradorWebService.DAL
{
    public class CobradorDAL
    {
       private string connectionString = "Data Source=localhost:1521/XEPDB1;User Id=ADMIN;Password=Fernando;";
        public List<Cobrador> ObtenerTodos()
        {
            var cobradores = new List<Cobrador>();
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_COBRADOR, CEDULA, NOMBRE, DIRECCION, TELEFONO, EMAIL, ACTIVO 
                               FROM CC_COBRADOR 
                               ORDER BY NOMBRE";

                using (var cmd = new OracleCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cobradores.Add(new Cobrador
                        {
                            IdCobrador = reader.GetInt32(0),
                            Cedula = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Nombre = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Direccion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Telefono = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Activo = reader.IsDBNull(6) ? "S" : reader.GetString(6)
                        });
                    }
                }
            }
            return cobradores;
        }

        public Cobrador ObtenerPorId(int id)
        {
            using (var conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID_COBRADOR, CEDULA, NOMBRE, DIRECCION, TELEFONO, EMAIL, ACTIVO 
                               FROM CC_COBRADOR 
                               WHERE ID_COBRADOR = :pId";

                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pId", id));

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Cobrador
                            {
                                IdCobrador = reader.GetInt32(0),
                                Cedula = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                Nombre = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Direccion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                Telefono = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Activo = reader.IsDBNull(6) ? "S" : reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public int Insertar(InsertCobradorRequest cobrador)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO CC_COBRADOR (CEDULA, NOMBRE, DIRECCION, TELEFONO, EMAIL, ACTIVO) 
                                   VALUES (:pCedula, :pNombre, :pDireccion, :pTelefono, :pEmail, 'S')
                                   RETURNING ID_COBRADOR INTO :pId";

                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pCedula", cobrador.Cedula));
                        cmd.Parameters.Add(new OracleParameter("pNombre", cobrador.Nombre));
                        cmd.Parameters.Add(new OracleParameter("pDireccion", cobrador.Direccion ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pTelefono", cobrador.Telefono ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pEmail", cobrador.Email ?? ""));
                        
                        OracleParameter idParam = new OracleParameter("pId", OracleDbType.Int32);
                        idParam.Direction = System.Data.ParameterDirection.Output;
                        cmd.Parameters.Add(idParam);

                        cmd.ExecuteNonQuery();
                        int nuevoId = Convert.ToInt32(idParam.Value.ToString());
                        
                        if (nuevoId > 0)
                        {
                            RegistrarLog_PFCC($"Cobrador_PFCC ingresado", conn);
                        }
                        return nuevoId;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar cobrador: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return 0;
            }
        }

        public bool Actualizar(int id, InsertCobradorRequest cobrador)
        {
            try
            {
                using (var conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE CC_COBRADOR 
                                   SET CEDULA = :pCedula, 
                                       NOMBRE = :pNombre, 
                                       DIRECCION = :pDireccion, 
                                       TELEFONO = :pTelefono, 
                                       EMAIL = :pEmail 
                                   WHERE ID_COBRADOR = :pId";

                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pCedula", cobrador.Cedula));
                        cmd.Parameters.Add(new OracleParameter("pNombre", cobrador.Nombre));
                        cmd.Parameters.Add(new OracleParameter("pDireccion", cobrador.Direccion ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pTelefono", cobrador.Telefono ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pEmail", cobrador.Email ?? ""));
                        cmd.Parameters.Add(new OracleParameter("pId", id));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar cobrador: {ex.Message}");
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
                    string query = "DELETE FROM CC_COBRADOR WHERE ID_COBRADOR = :pId";

                    using (var cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("pId", id));
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            RegistrarLog_PFCC($"Eliminación Cobrador N° {id}_PFCC", conn);
                            return true;
                        }
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cobrador: {ex.Message}");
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
                    string query = "UPDATE CC_COBRADOR SET ACTIVO = :pActivo WHERE ID_COBRADOR = :pId";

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
                Console.WriteLine($"Error al cambiar estado de cobrador: {ex.Message}");
                return false;
            }
        }


        public void RegistrarLog_PFCC(string actividad_PFCC, OracleConnection conn)
        {
            try
            {
                string query = @"INSERT INTO Log_PFCC (ACTIVIDAD_PFCC, FECHA_PFCC, HORA_PFCC)
                                VALUES (:pActividad, :pFecha, :pHora)"; 
                using (var cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("pActividad", actividad_PFCC));
                    cmd.Parameters.Add(new OracleParameter("pFecha", DateTime.Now.Date));
                    cmd.Parameters.Add(new OracleParameter("pHora", DateTime.Now.ToString("HH:mm:ss")));
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar log PFCC: {ex.Message}");
            }
        }
    }
}

