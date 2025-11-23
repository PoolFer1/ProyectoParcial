using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoServidor.BLL
{
    public class ProductoBLL
    {
        // Instancias de Acceso a Datos (Solo una de cada una)
        private ProductoDAL _dal = new ProductoDAL();
        private KardexDAL _kardexDal = new KardexDAL();

        // ============================================================
        // 1. OBTENER LISTADO
        // ============================================================
        public List<Producto> ObtenerProductos()
        {
            return _dal.ObtenerProductos();
        }

        public List<string> RecuperarCategorias()
        {
            return _dal.ObtenerCategorias();
        }

        public Producto ObtenerProductoPorId(int id)
        {
            return _dal.ObtenerProductoPorId(id);
        }

        // ============================================================
        // 2. INSERTAR PRODUCTO (Con registro automático en Kardex)
        // ============================================================
        public bool InsertarProducto(Producto nuevoProd, out string mensaje)
        {
            mensaje = "";

            // A. Validaciones
            if (string.IsNullOrWhiteSpace(nuevoProd.NombreProd)) { mensaje = "Nombre requerido"; return false; }
            if (string.IsNullOrWhiteSpace(nuevoProd.CodigoProd)) { mensaje = "Código requerido"; return false; }

            // Validar duplicados
            int idExistente = _dal.ObtenerIdPorCodigo(nuevoProd.CodigoProd);
            if (idExistente > 0)
            {
                mensaje = "El código ya existe.";
                return false;
            }

            // B. Insertar Producto
            bool insertado = _dal.InsertarProducto(nuevoProd);

            if (insertado)
            {
                // C. Insertar Inventario Inicial en KARDEX
                try
                {
                    // Recuperamos el ID que se acaba de generar
                    int idNuevo = _dal.ObtenerIdPorCodigo(nuevoProd.CodigoProd);

                    if (idNuevo > 0 && nuevoProd.StockProd > 0)
                    {
                        Kardex k = new Kardex
                        {
                            IdProd = idNuevo,
                            TipoMovimiento = "ENTRADA",
                            DetalleMovimiento = "Inventario Inicial",
                            Cantidad = nuevoProd.StockProd,
                            PrecioUnitario = nuevoProd.PrecioProd,
                            SaldoAnterior = 0,
                            SaldoActual = nuevoProd.StockProd,
                            IdUsuario = 1 // Usuario por defecto o admin
                        };
                        _kardexDal.InsertarMovimiento(k); // Asegúrate de tener este método en KardexDAL
                    }
                }
                catch (Exception ex)
                {
                    // Si falla el kardex, el producto ya se creó, así que solo avisamos en consola
                    Console.WriteLine("Advertencia: Producto creado pero falló Kardex inicial: " + ex.Message);
                }
                return true;
            }
            else
            {
                mensaje = "Error al guardar en base de datos.";
                return false;
            }
        }

        // ============================================================
        // 3. ACTUALIZAR PRODUCTO (Corregido)
        // ============================================================
        public bool ActualizarProducto(Producto prod, out string mensaje)
        {
            mensaje = "";

            if (prod.IdProd <= 0) { mensaje = "ID inválido"; return false; }
            if (string.IsNullOrWhiteSpace(prod.NombreProd)) { mensaje = "Nombre requerido"; return false; }

            // Llamada al DAL
            bool exito = _dal.ActualizarProducto(prod);

            if (!exito) mensaje = "Error al actualizar en BD.";

            return exito;
        }

        // ============================================================
        // 4. ELIMINAR PRODUCTO
        // ============================================================
        public bool EliminarProducto(int idProd, out string mensaje)
        {
            if (idProd <= 0)
            {
                mensaje = "ID de producto inválido.";
                return false;
            }

            // Llamada al DAL pasando los 2 parámetros
            return _dal.EliminarProducto(idProd, out mensaje);
        }

    }
}
