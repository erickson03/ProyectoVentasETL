using Microsoft.AspNetCore.Mvc;
using VentasApi.Models;
using VentasApi.Services;

namespace VentasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        // GET: api/Ventas
        [HttpGet]
        public ActionResult<IEnumerable<Venta>> GetAll([FromQuery] int? limit = null)
        {
            var ventas = _ventaService.GetAll();

            if (limit.HasValue && limit > 0)
                ventas = ventas.Take(limit.Value);

            return Ok(ventas.ToList());
        }

        // GET: api/Ventas/{id}
        [HttpGet("{id}")]
        public ActionResult<Venta> GetById(string id)
        {
            var venta = _ventaService.GetById(id);

            if (venta == null)
                return NotFound();

            return Ok(venta);
        }
    }
}
