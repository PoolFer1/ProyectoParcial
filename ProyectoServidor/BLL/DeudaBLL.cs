using System;
using System.Collections.Generic;
using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class DeudaBLL
    {
        private DeudaDAL dal = new DeudaDAL();
        private CuentaDAL cuentaDal = new CuentaDAL();

        public List<Deuda> ObtenerDeudas()
        {
            return dal.ObtenerDeudas();
        }

        public List<Deuda> ObtenerDeudasPendientes()
        {
            return dal.ObtenerDeudasPendientes();
        }

        public List<Deuda> ObtenerDeudasPorCliente(int idCliente)
        {
            return dal.ObtenerDeudasPorCliente(idCliente);
        }

        public bool RegistrarDeuda(InsertDeudaRequest deuda)
        {
            // Insertar la deuda
            bool deudaInsertada = dal.InsertarDeuda(deuda);
            
            if (deudaInsertada)
            {
                // Actualizar saldo de cuenta bancaria (descontar el monto de la deuda)
                cuentaDal.ActualizarSaldoCuenta(deuda.IdCuenta, -deuda.MontoDeuda);
                
                // Registrar en asiento contable como egreso
                try
                {
                    var transaccionDal = new TransaccionDAL();
                    var detalle = new TransaccionDet
                    {
                        Fecha = DateTime.Now,
                        TipoId = 2, // Asumiendo que 2 es Egreso (verificar en tu base de datos)
                        Valor = -deuda.MontoDeuda,
                        Descripcion = $"Deuda - {deuda.Descripcion}"
                    };
                    transaccionDal.InsertarTransaccionDetalle(detalle);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: No se pudo registrar asiento contable para deuda: {ex.Message}");
                }
            }
            
            return deudaInsertada;
        }

        public bool CobrarDeuda(InsertCobroRequest cobro)
        {
            // Obtener la deuda para validar
            var deuda = dal.ObtenerDeudaPorId(cobro.IdDeuda);
            if (deuda == null)
            {
                return false;
            }

            // Validar que el monto no exceda el saldo pendiente
            if (cobro.MontoCobrado > deuda.SaldoPendiente)
            {
                return false;
            }

            // Insertar el cobro
            bool cobroInsertado = dal.InsertarCobro(cobro);
            
            if (cobroInsertado)
            {
                // Actualizar saldo pendiente de la deuda
                dal.ActualizarSaldoPendiente(cobro.IdDeuda, cobro.MontoCobrado);
                
                // Actualizar saldo de cuenta bancaria (acreditar el monto cobrado)
                cuentaDal.ActualizarSaldoCuenta(cobro.IdCuenta, cobro.MontoCobrado);
                
                // Registrar en asiento contable como ingreso
                try
                {
                    var transaccionDal = new TransaccionDAL();
                    var detalle = new TransaccionDet
                    {
                        Fecha = DateTime.Now,
                        TipoId = 1, // Asumiendo que 1 es Ingreso (verificar en tu base de datos)
                        Valor = cobro.MontoCobrado,
                        Descripcion = $"Cobro FAC-{deuda.NumeroFactura}"
                    };
                    transaccionDal.InsertarTransaccionDetalle(detalle);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: No se pudo registrar asiento contable para cobro: {ex.Message}");
                }
            }
            
            return cobroInsertado;
        }
    }
}
