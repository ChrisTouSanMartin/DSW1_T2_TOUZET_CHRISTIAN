
using DSW1_T2_TOUZET_CHRISTIAN.Models;
using DSW1_T2_TOUZET_CHRISTIAN.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_TOUZET_CHRISTIAN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculoController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculoController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        // 1. LISTAR VEHICULOS
        // GET: api/Vehiculo
        [HttpGet]
        public IActionResult ListarVehiculos()
        {
            var lista = _vehiculoService.ListarVehiculos();

            return Ok(lista);
        }

        // 2. REGISTRAR VEHICULO
        // POST: api/Vehiculo
        [HttpPost]
        public IActionResult RegistrarVehiculo([FromBody] Vehiculo vehiculo)
        {
            try
            {
                int id = _vehiculoService.RegistrarVehiculo(vehiculo);

                return CreatedAtAction(
                    nameof(ListarVehiculos),
                    new { id = id },
                    new
                    {
                        mensaje = "Vehículo registrado correctamente",
                        id = id
                    }
                );
            }
            catch (SqlException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 3. ACTUALIZAR VEHICULO
        // PUT: api/Vehiculo
        [HttpPut]
        public IActionResult ActualizarVehiculo([FromBody] Vehiculo vehiculo)
        {
            try
            {
                bool resultado = _vehiculoService.ActualizarVehiculo(vehiculo);

                if (!resultado)
                {
                    return NotFound(new { mensaje = "No se encontró el vehículo" });
                }

                return Ok(new { mensaje = "Vehículo actualizado correctamente" });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 4. ELIMINAR VEHICULO
        // DELETE: api/Vehiculo/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarVehiculo(int id)
        {
            try
            {
                bool resultado = _vehiculoService.EliminarVehiculo(id);

                if (!resultado)
                {
                    return NotFound(new { mensaje = "No se encontró el vehículo" });
                }

                return Ok(new { mensaje = "Vehículo eliminado correctamente" });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 5. BUSCAR VEHICULOS POR MARCA Y MODELO
        // GET: api/Vehiculo/Buscar?marca=Toyota&modelo=Corolla
        [HttpGet("Buscar")]
        public IActionResult BuscarVehiculos(
            [FromQuery] string? marca,
            [FromQuery] string? modelo)
        {
            var lista = _vehiculoService.BuscarVehiculos(
                marca ?? "",
                modelo ?? ""
            );

            return Ok(lista);
        }

        // 6. CONSULTAR DETALLE DE VEHICULO
        // GET: api/Vehiculo/Detalle/{id}
        [HttpGet("Detalle/{id}")]
        public IActionResult DetalleVehiculo(int id)
        {
            try
            {
                var vehiculo = _vehiculoService.DetalleVehiculo(id);

                if (vehiculo == null)
                {
                    return NotFound(new { mensaje = "No se encontró el vehículo" });
                }

                return Ok(vehiculo);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 7. RESERVAR VEHICULO
        // POST: api/Vehiculo/Reservar/{id}
        [HttpPost("Reservar/{id}")]
        public IActionResult ReservarVehiculo(int id)
        {
            try
            {
                bool resultado = _vehiculoService.ReservarVehiculo(id);

                if (!resultado)
                {
                    return NotFound(new { mensaje = "No se encontró el vehículo" });
                }

                return Ok(new { mensaje = "Vehículo reservado correctamente" });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50016)
                {
                    return NotFound(new { mensaje = ex.Message });
                }

                if (ex.Number == 50017)
                {
                    return Conflict(new { mensaje = ex.Message });
                }

                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 8. FINALIZAR RESERVA
        // POST: api/Vehiculo/FinalizarReserva/{id}
        [HttpPost("FinalizarReserva/{id}")]
        public IActionResult FinalizarReserva(int id)
        {
            try
            {
                bool resultado = _vehiculoService.FinalizarReserva(id);

                if (!resultado)
                {
                    return NotFound(new { mensaje = "No se encontró el vehículo" });
                }

                return Ok(new { mensaje = "Reserva finalizada correctamente" });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50019)
                {
                    return NotFound(new { mensaje = ex.Message });
                }

                if (ex.Number == 50020)
                {
                    return Conflict(new { mensaje = ex.Message });
                }

                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
