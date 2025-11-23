using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.DAL
{
    public class UsuarioDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        // Busca un usuario por sus credenciales y lo devuelve.
        // Devuelve NULL si no lo encuentra.

        public Usuario ObtenerUsuarioPorCredenciales(string usuario, string password)
        {
            Usuario usuarioEncontrado = null;
            string query = "SELECT ID_USER, CI_USER, NOMBRE_USER, TELEFONO_USER, USUARIO_USER " +
                           "FROM USUARIOS " + 
                           "WHERE USUARIO_USER = :p_user AND PASSWORD_USER = :p_pass";

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        // Parámetros para evitar Inyección SQL
                        cmd.Parameters.Add(new OracleParameter("p_user", usuario));
                        cmd.Parameters.Add(new OracleParameter("p_pass", password));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Si encontramos una fila, el login es válido
                            {
                                usuarioEncontrado = new Usuario
                                {
                                    ID_USER = Convert.ToInt32(reader["ID_USER"]),
                                    CI_USER = reader["CI_USER"].ToString(),
                                    NOMBRE_USER = reader["NOMBRE_USER"].ToString(),
                                    TELEFONO_USER = reader["TELEFONO_USER"].ToString(),
                                    USUARIO_USER = reader["USUARIO_USER"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Esto imprimirá en la consola del Servidor si algo falla
                Console.WriteLine("Error en DAL.ObtenerUsuarioPorCredenciales: " + ex.Message);
                return null;
            }
            return usuarioEncontrado; // Devuelve el usuario o null
        }

        // Obtiene la lista de todos los usuarios de la BD (para el DataGridView)
        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            string query = "SELECT ID_USER, CI_USER, NOMBRE_USER, TELEFONO_USER, USUARIO_USER FROM USUARIOS";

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
                            lista.Add(new Usuario
                            {
                                ID_USER = Convert.ToInt32(reader["ID_USER"]),
                                CI_USER = reader["CI_USER"].ToString(),
                                NOMBRE_USER = reader["NOMBRE_USER"].ToString(),
                                TELEFONO_USER = reader["TELEFONO_USER"].ToString(),
                                USUARIO_USER = reader["USUARIO_USER"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.ListarUsuarios: " + ex.Message);
                return new List<Usuario>();
            }
            return lista;
        }

        public bool UsuarioYaExiste(string usuario, string cedula)
        {
            string query = "SELECT COUNT(1) FROM USUARIOS " + 
                           "WHERE USUARIO_USER = :p_user OR CI_USER = :p_ci";
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_user", usuario));
                        cmd.Parameters.Add(new OracleParameter("p_ci", cedula));

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return (count > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.UsuarioYaExiste: " + ex.Message);
                return true;
            }
        }

        public bool InsertarUsuario(InsertUsuarioRequest datos)
        {
            string query = "INSERT INTO USUARIOS (CI_USER, NOMBRE_USER, TELEFONO_USER, USUARIO_USER, PASSWORD_USER) " + 
                           "VALUES (:p_ci, :p_nombre, :p_tel, :p_user, :p_pass)";
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_ci", datos.CiUser));
                        cmd.Parameters.Add(new OracleParameter("p_nombre", datos.NombreUser));
                        cmd.Parameters.Add(new OracleParameter("p_tel", datos.TelefonoUser));
                        cmd.Parameters.Add(new OracleParameter("p_user", datos.UsuarioUser));
                        cmd.Parameters.Add(new OracleParameter("p_pass", datos.PasswordUser));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return (filasAfectadas > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.InsertarUsuario: " + ex.Message);
                return false;
            }
        }

        public bool EliminarUsuario(int id)
        {
            string query = "DELETE FROM USUARIOS WHERE ID_USER = :p_id";
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_id", id));
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return (filasAfectadas > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.EliminarUsuario: " + ex.Message);
                return false;
            }
        }

        public bool UsuarioYaExisteParaActualizar(string usuario, string cedula, int idExcluir)
        {
            string query = "SELECT COUNT(1) FROM USUARIOS " +
                           "WHERE (USUARIO_USER = :p_user OR CI_USER = :p_ci) " +
                           "AND ID_USER != :p_id_excluir";
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_user", usuario));
                        cmd.Parameters.Add(new OracleParameter("p_ci", cedula));
                        cmd.Parameters.Add(new OracleParameter("p_id_excluir", idExcluir));

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return (count > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.UsuarioYaExisteParaActualizar: " + ex.Message);
                return true;
            }
        }

        public bool ActualizarUsuario(UpdateUsuarioRequest datos)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();

                    // Lógica para actualizar la contraseña SÓLO si se proporciona una nueva
                    bool actualizarPassword = !string.IsNullOrEmpty(datos.PasswordUser);

                    string query = "UPDATE USUARIOS SET " +
                                   "CI_USER = :p_ci, " +
                                   "NOMBRE_USER = :p_nombre, " +
                                   "TELEFONO_USER = :p_tel, " +
                                   "USUARIO_USER = :p_user " +
                                   (actualizarPassword ? ", PASSWORD_USER = :p_pass " : "") +
                                   "WHERE ID_USER = :p_id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_ci", datos.CiUser));
                        cmd.Parameters.Add(new OracleParameter("p_nombre", datos.NombreUser));
                        cmd.Parameters.Add(new OracleParameter("p_tel", datos.TelefonoUser));
                        cmd.Parameters.Add(new OracleParameter("p_user", datos.UsuarioUser));

                        if (actualizarPassword)
                        {
                            cmd.Parameters.Add(new OracleParameter("p_pass", datos.PasswordUser));
                        }

                        cmd.Parameters.Add(new OracleParameter("p_id", datos.IdUser));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return (filasAfectadas > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en DAL.ActualizarUsuario: " + ex.Message);
                return false;
            }
        }

    }
}