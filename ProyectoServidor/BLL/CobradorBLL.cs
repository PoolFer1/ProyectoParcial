using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class CobradorBLL
    {
        private readonly CobradorDAL _dal;

        public CobradorBLL()
        {
            _dal = new CobradorDAL();
        }

        public List<Cobrador> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }

        public Cobrador ObtenerPorId(int id)
        {
            return _dal.ObtenerPorId(id);
        }

        public bool Insertar(InsertCobradorRequest cobrador)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(cobrador.Cedula))
                return false;
            
            if (string.IsNullOrWhiteSpace(cobrador.Nombre))
                return false;

            return _dal.Insertar(cobrador);
        }

        public bool Actualizar(int id, InsertCobradorRequest cobrador)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(cobrador.Cedula))
                return false;
            
            if (string.IsNullOrWhiteSpace(cobrador.Nombre))
                return false;

            return _dal.Actualizar(id, cobrador);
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
