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
    public class ProductoDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        public List<Producto> ObtenerProductos()
        {
            List<Producto> lista = new List<Producto>();

            string query = "SELECT ID_PROD, CODIGO_PROD, NOMBRE_PROD, PRECIO_PROD, STOCK_PROD, FECHA_PROD, CATEGORIA_PROD, ESTADO FROM PRODUCTOS ORDER BY ID_PROD ASC";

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
                            lista.Add(new Producto
                            {
                                IdProd = Convert.ToInt32(reader["ID_PROD"]),

                                // CORRECCIÓN: Usamos .ToString() porque el código ahora es texto
                                CodigoProd = reader["CODIGO_PROD"].ToString(),

                                NombreProd = reader["NOMBRE_PROD"].ToString(),
                                PrecioProd = Convert.ToDecimal(reader["PRECIO_PROD"]),
                                StockProd = Convert.ToDecimal(reader["STOCK_PROD"]),
                                FechaProd = Convert.ToDateTime(reader["FECHA_PROD"]),
                                CategoriaProd = reader["CATEGORIA_PROD"].ToString(),

                                // Usar ESTADO para borrado lógico
                                Estado = reader["ESTADO"] == DBNull.Value ? "A" : reader["ESTADO"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en ProductoDAL.ListarProductos: " + ex.Message);
                return new List<Producto>(); 
            }
            return lista;
        }


        public bool InsertarProducto(Producto prod)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO PRODUCTOS (CODIGO_PROD, NOMBRE_PROD, PRECIO_PROD, STOCK_PROD, FECHA_PROD, CATEGORIA_PROD, ESTADO) " +
                                   "VALUES (:cod, :nom, :pre, :stk, :fec, :cat, :est)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        // CODIGO_PROD es NUMBER en la BD, convertir string a decimal
                        cmd.Parameters.Add(new OracleParameter("cod", OracleDbType.Decimal) 
                        { 
                            Value = string.IsNullOrEmpty(prod.CodigoProd) ? (object)DBNull.Value : Convert.ToDecimal(prod.CodigoProd) 
                        });
                        cmd.Parameters.Add(new OracleParameter("nom", prod.NombreProd));
                        cmd.Parameters.Add(new OracleParameter("pre", prod.PrecioProd));
                        cmd.Parameters.Add(new OracleParameter("stk", prod.StockProd));
                        cmd.Parameters.Add(new OracleParameter("fec", prod.FechaProd));
                        cmd.Parameters.Add(new OracleParameter("cat", prod.CategoriaProd));
                        cmd.Parameters.Add(new OracleParameter("est", prod.Estado ?? "A"));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DAL InsertarProducto: " + ex.Message);
                return false;
            }
        }
        public List<string> ObtenerCategorias()
        {
            List<string> categorias = new List<string>();
            string query = "SELECT DISTINCT CATEGORIA_PROD FROM PRODUCTOS WHERE CATEGORIA_PROD IS NOT NULL ORDER BY CATEGORIA_PROD";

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
                            categorias.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error DAL Categorias: " + ex.Message); }
            return categorias;
        }

        // En ProyectoServidor.DAL.ProductoDAL

        public bool EliminarProducto(int idProducto, out string mensajeError)
        {
            mensajeError = "";
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM PRODUCTOS WHERE ID_PROD = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", idProducto));
                        int filas = cmd.ExecuteNonQuery();
                        return filas > 0;
                    }
                }
            }
            catch (OracleException ex)
            {
                // El error 2292 es cuando hay registros hijos (Kardex/Facturas)
                if (ex.Number == 2292)
                {
                    mensajeError = "No se puede eliminar: El producto tiene movimientos en Kardex o Facturas.";
                }
                else
                {
                    mensajeError = "Error Oracle: " + ex.Message;
                }
                return false;
            }
            catch (Exception ex)
            {
                mensajeError = "Error: " + ex.Message;
                return false;
            }
        }
        // REEMPLAZA TU MÉTODO 'ActualizarProducto' POR ESTE:
        public bool ActualizarProducto(Producto prod)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // Asegúrate que esta consulta coincida con tus columnas en Oracle
                    string query = "UPDATE PRODUCTOS SET " +
                                   "CODIGO_PROD = :cod, " +
                                   "NOMBRE_PROD = :nom, " +
                                   "PRECIO_PROD = :pre, " +
                                   "STOCK_PROD = :stk, " +
                                   "CATEGORIA_PROD = :cat, " +
                                   "FECHA_PROD = :fec, " +
                                   "ESTADO = :est " +
                                   "WHERE ID_PROD = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        // CODIGO_PROD es NUMBER en la BD, convertir string a decimal
                        cmd.Parameters.Add(new OracleParameter("cod", OracleDbType.Decimal) 
                        { 
                            Value = string.IsNullOrEmpty(prod.CodigoProd) ? (object)DBNull.Value : Convert.ToDecimal(prod.CodigoProd) 
                        });
                        cmd.Parameters.Add(new OracleParameter("nom", prod.NombreProd));
                        cmd.Parameters.Add(new OracleParameter("pre", prod.PrecioProd));
                        cmd.Parameters.Add(new OracleParameter("stk", prod.StockProd));
                        // Manejo de nulos para categoría
                        cmd.Parameters.Add(new OracleParameter("cat", prod.CategoriaProd ?? (object)DBNull.Value));
                        cmd.Parameters.Add(new OracleParameter("fec", prod.FechaProd));
                        cmd.Parameters.Add(new OracleParameter("est", prod.Estado ?? "A"));
                        cmd.Parameters.Add(new OracleParameter("id", prod.IdProd));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DAL ActualizarProducto: " + ex.Message);
                return false;
            }
        }

        public int ObtenerIdPorCodigo(string codigo)
        {
            int id = 0;
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ID_PROD FROM PRODUCTOS WHERE CODIGO_PROD = :cod";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("cod", codigo));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            id = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error obteniendo ID: " + ex.Message); }
            return id;
        }

        public Producto ObtenerProductoPorId(int id)
        {
            Producto p = null;
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT STOCK_PROD, PRECIO_PROD FROM PRODUCTOS WHERE ID_PROD = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", id));
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                p = new Producto();
                                p.StockProd = Convert.ToDecimal(reader["STOCK_PROD"]);
                                p.PrecioProd = Convert.ToDecimal(reader["PRECIO_PROD"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error obteniendo producto: " + ex.Message); }
            return p;
        }

    }
}
