using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class PagoBLL
    {
        private readonly PagoDAL _dal;

        public PagoBLL()
        {
            _dal = new PagoDAL();
        }

        public List<PagoDet> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }

        public List<PagoDet> ObtenerPorFactura(int facturaId)
        {
            return _dal.ObtenerPorFactura(facturaId);
        }

        public bool InsertarPago(InsertPagoRequest pago)
        {
            // Validaciones
            if (pago.FacturaId <= 0)
                return false;
            
            if (pago.FormaPagoId <= 0)
                return false;

            if (pago.CobradorId <= 0)
                return false;

            if (pago.Valor <= 0)
                return false;

            return _dal.InsertarPago(pago);
        }

        public bool Eliminar(int id)
        {
            return _dal.Eliminar(id);
        }

        public List<RecaudacionCobrador> ObtenerRecaudacionPorCobrador()
        {
            return _dal.ObtenerRecaudacionPorCobrador();
        }
    }
}
