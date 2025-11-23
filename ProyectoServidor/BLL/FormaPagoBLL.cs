using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class FormaPagoBLL
    {
        private readonly FormaPagoDAL _dal;

        public FormaPagoBLL()
        {
            _dal = new FormaPagoDAL();
        }

        public List<FormaPago> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }

        public FormaPago ObtenerPorId(int id)
        {
            return _dal.ObtenerPorId(id);
        }

        public bool Insertar(InsertFormaPagoRequest formaPago)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(formaPago.Codigo))
                return false;
            
            if (string.IsNullOrWhiteSpace(formaPago.Nombre))
                return false;

            return _dal.Insertar(formaPago);
        }

        public bool Actualizar(int id, InsertFormaPagoRequest formaPago)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(formaPago.Codigo))
                return false;
            
            if (string.IsNullOrWhiteSpace(formaPago.Nombre))
                return false;

            return _dal.Actualizar(id, formaPago);
        }

        public bool Eliminar(int id)
        {
            return _dal.Eliminar(id);
        }

        public bool CambiarEstado(int id, string activo)
        {
            return _dal.CambiarEstado(id, activo);
        }
    }
}
