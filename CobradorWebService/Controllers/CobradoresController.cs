using Microsoft.AspNetCore.Mvc;
using CobradorWebService.BLL;
using CobradorWebService.Modelos;
using System;

namespace CobradorWebService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CobradoresController : ControllerBase
    {
        private readonly CobradorBLL _cobradorBLL;

        public CobradoresController()
        {
            _cobradorBLL = new CobradorBLL();
        }

        // GET: api/cobradores
        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            try
            {
                var cobradores = _cobradorBLL.ObtenerTodos();
                return Ok(cobradores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener cobradores", detalle = ex.Message });
            }
        }

        // GET: api/cobradores/5
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            try
            {
                var cobrador = _cobradorBLL.ObtenerPorId(id);
                if (cobrador == null)
                {
                    return NotFound(new { mensaje = "Cobrador no encontrado" });
                }
                return Ok(cobrador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener cobrador", detalle = ex.Message });
            }
        }

        // POST: api/cobradores
        [HttpPost]
        public IActionResult Insertar([FromBody] InsertCobradorRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { mensaje = "Datos inválidos" });
                }

                int nuevoId = _cobradorBLL.Insertar(request);
                return Ok(new { mensaje = "Cobrador insertado exitosamente", id = nuevoId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al insertar cobrador", detalle = ex.Message });
            }
        }

        // PUT: api/cobradores/5
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] InsertCobradorRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { mensaje = "Datos inválidos" });
                }

                bool actualizado = _cobradorBLL.Actualizar(id, request);
                if (!actualizado)
                {
                    return NotFound(new { mensaje = "Cobrador no encontrado" });
                }

                return Ok(new { mensaje = "Cobrador actualizado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar cobrador", detalle = ex.Message });
            }
        }

        // DELETE: api/cobradores/5
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            try
            {
                bool eliminado = _cobradorBLL.Eliminar(id);
                if (!eliminado)
                {
                    return NotFound(new { mensaje = "Cobrador no encontrado" });
                }

                return Ok(new { mensaje = "Cobrador eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar cobrador", detalle = ex.Message });
            }
        }
    }
}