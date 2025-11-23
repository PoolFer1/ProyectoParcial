using System;
using System.Collections.Generic;

namespace ProyectoServidor.Modelos
{
    // ============================================================
    // 1. MODELOS BASE Y AUTENTICACIÓN
    // ============================================================
    public class Usuario
    {
        public int ID_USER { get; set; }
        public string CI_USER { get; set; }
        public string NOMBRE_USER { get; set; }
        public string TELEFONO_USER { get; set; }
        public string USUARIO_USER { get; set; }
    }

    public class ClientRequest
    {
        public string Comando { get; set; }
        public string Payload { get; set; }
    }

    public class ServerResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string Payload { get; set; }
    }

    public class LoginRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
    }

    public class InsertUsuarioRequest
    {
        public string CiUser { get; set; }
        public string NombreUser { get; set; }
        public string TelefonoUser { get; set; }
        public string UsuarioUser { get; set; }
        public string PasswordUser { get; set; }
    }

    public class UpdateUsuarioRequest
    {
        public int IdUser { get; set; }
        public string CiUser { get; set; }
        public string NombreUser { get; set; }
        public string TelefonoUser { get; set; }
        public string UsuarioUser { get; set; }
        public string PasswordUser { get; set; }
    }

    // ============================================================
    // 2. INVENTARIO (PRODUCTOS Y KARDEX)
    // ============================================================
    public class Producto
    {
        public int IdProd { get; set; }
        public string CodigoProd { get; set; } // Unificado a String
        public string NombreProd { get; set; }
        public decimal PrecioProd { get; set; }
        public decimal StockProd { get; set; }
        public DateTime FechaProd { get; set; }
        public string CategoriaProd { get; set; }
        public string Estado { get; set; }         // De codigo 1 (Vital para borrado lógico)
        public string MovimientoProd { get; set; } // De codigo 1 y 2
    }

    public class DeleteProductoRequest
    {
        public int IdProd { get; set; }
    }

    public class UpdateProductoRequest
    {
        public int IdProd { get; set; }
        public string CodigoProd { get; set; } // Unificado a String
        public string NombreProd { get; set; }
        public decimal PrecioProd { get; set; }
        public decimal StockProd { get; set; }
        public string CategoriaProd { get; set; }
        public DateTime FechaProd { get; set; }
    }

    public class Kardex
    {
        public int IdKardex { get; set; }
        public int IdProd { get; set; }
        public DateTime FechaKardex { get; set; }
        public string TipoMovimiento { get; set; }
        public string DetalleMovimiento { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoActual { get; set; }
        public int IdUsuario { get; set; }
        public string NombreProducto { get; set; }
    }

    // ============================================================
    // 3. CLIENTES
    // ============================================================
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string CedulaRuc { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Estado { get; set; }
    }

    public class ClienteComboItem
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
    }

    // ============================================================
    // 4. FACTURACIÓN (VENTAS)
    // ============================================================
    public class FacturaCabecera
    {
        public int IdFactura { get; set; }
        public string NumeroFactura { get; set; }
        public int IdCliente { get; set; }
        public DateTime Fecha { get; set; }
        public string FormaPago { get; set; }
        public int? IdBanco { get; set; }
        public decimal Total { get; set; }
        public List<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
    }

    public class FacturaDetalle
    {
        public int IdProd { get; set; }
        public string NombreProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    // ============================================================
    // 5. CUENTAS POR COBRAR (CXC) Y COBRADORES
    // ============================================================
    public class Cobrador
    {
        public int IdCobrador { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Activo { get; set; }
    }

    public class FormaPago
    {
        public int IdFormaPago { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Activo { get; set; }
    }

    public class FacturaCab // Modelo específico para CXC
    {
        public int IdFactura { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public decimal ValorTotal { get; set; }
        public string Cliente { get; set; }
        public string RucCliente { get; set; }
        public string DireccionCliente { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string Estado { get; set; }
        public string Origen { get; set; }
        public string IntegradoContab { get; set; }
    }

    public class PagoDet
    {
        public int IdPago { get; set; }
        public int FacturaId { get; set; }
        public DateTime FechaPago { get; set; }
        public int FormaPagoId { get; set; }
        public decimal Valor { get; set; }
        public int CobradorId { get; set; }
        public string NumeroDocumento { get; set; }
        public string Observaciones { get; set; }
        public string IntegradoContab { get; set; }

        // Propiedades adicionales para mostrar
        public string NumeroFactura { get; set; }
        public string FormaPagoNombre { get; set; }
        public string CobradorNombre { get; set; }
    }

    public class InsertCobradorRequest
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
    }

    public class InsertFormaPagoRequest
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }

    public class InsertFacturaRequest
    {
        public string NumeroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public decimal ValorTotal { get; set; }
        public string Cliente { get; set; }
        public string RucCliente { get; set; }
        public string DireccionCliente { get; set; }
    }

    public class InsertPagoRequest
    {
        public int FacturaId { get; set; }
        public DateTime FechaPago { get; set; }
        public int FormaPagoId { get; set; }
        public decimal Valor { get; set; }
        public int CobradorId { get; set; }
        public string NumeroDocumento { get; set; }
        public string Observaciones { get; set; }
    }

    // Reportes CXC
    public class EstadoCuentaFactura
    {
        public string NumeroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; }
        public decimal ValorFactura { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal SaldoPorCobrar { get; set; }
        public string Estado { get; set; }
    }

    public class RecaudacionCobrador
    {
        public string CobradorNombre { get; set; }
        public string FormaPago { get; set; }
        public decimal TotalRecaudado { get; set; }
    }

    // ============================================================
    // 6. BANCOS Y TRANSACCIONES
    // ============================================================
    public class CuentaBancaria
    {
        public int IdCuenta { get; set; }
        public string NumeroCuenta { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
        public string Moneda { get; set; }
        public decimal Saldo { get; set; }
    }

    public class TipoTransaccion
    {
        public int IdTipo { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Signo { get; set; } // 1 ó -1
    }

    public class TransaccionCab
    {
        public int IdCab { get; set; }
        public string Codigo { get; set; }
        public DateTime Fecha { get; set; }
        public int CuentaId { get; set; }
        public string Descripcion { get; set; }
        public decimal Total { get; set; }
        public bool IntegradoContab { get; set; }
    }

    public class TransaccionDet
    {
        public int IdDet { get; set; }
        public int CabId { get; set; }
        public DateTime Fecha { get; set; }
        public int TipoId { get; set; }
        public decimal Valor { get; set; }
        public string Descripcion { get; set; }
    }

    public class InsertCuentaRequest
    {
        public string NumeroCuenta { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
        public string Moneda { get; set; }
    }

    public class InsertTransaccionRequest
    {
        public string Codigo { get; set; }
        public int CuentaId { get; set; }
        public string Descripcion { get; set; }
        public List<TransaccionDet> Detalles { get; set; }
    }

    // ============================================================
    // 7. CxC - DEUDAS Y COBROS
    // ============================================================
    public class Deuda
    {
        public int IdDeuda { get; set; }
        public int IdCliente { get; set; }
        public int IdCuenta { get; set; }
        public string NumeroFactura { get; set; }
        public decimal MontoDeuda { get; set; }
        public decimal SaldoPendiente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        // Campos adicionales para visualización
        public string ClienteNombre { get; set; }
        public string NumeroCuenta { get; set; }
    }

    public class Cobro
    {
        public int IdCobro { get; set; }
        public int IdDeuda { get; set; }
        public int IdCuenta { get; set; }
        public DateTime FechaCobro { get; set; }
        public decimal MontoCobrado { get; set; }
        public string Descripcion { get; set; }
    }

    public class InsertDeudaRequest
    {
        public int IdCliente { get; set; }
        public int IdCuenta { get; set; }
        public string NumeroFactura { get; set; }
        public decimal MontoDeuda { get; set; }
        public string Descripcion { get; set; }
    }

    public class InsertCobroRequest
    {
        public int IdDeuda { get; set; }
        public int IdCuenta { get; set; }
        public decimal MontoCobrado { get; set; }
        public string Descripcion { get; set; }
    }
}