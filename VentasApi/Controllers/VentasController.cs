using Microsoft.AspNetCore.Mvc;
using VentasApi.Models;

namespace VentasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private static readonly List<Venta> _ventas = new()
        {
            new() { IdVenta = "V001", Producto = "Laptop Lenovo", Cantidad = 2, PrecioUnitario = 650.00m, FechaVenta = DateTime.Now.AddDays(-1) },
            new() { IdVenta = "V002", Producto = "Mouse Logitech", Cantidad = 5, PrecioUnitario = 25.50m, FechaVenta = DateTime.Now.AddDays(-2) },
            new() { IdVenta = "V003", Producto = "Monitor HP", Cantidad = 3, PrecioUnitario = 300.00m, FechaVenta = DateTime.Now.AddDays(-3) }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Venta>> GetAll() => Ok(_ventas);

        [HttpGet("{id}")]
        public ActionResult<Venta> GetById(string id)
        {
            var venta = _ventas.FirstOrDefault(v => v.IdVenta == id);
            if (venta == null) return NotFound();
            return Ok(venta);
        }

        [HttpPost]
        public ActionResult<Venta> Create(Venta venta)
        {
            _ventas.Add(venta);
            return CreatedAtAction(nameof(GetById), new { id = venta.IdVenta }, venta);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var venta = _ventas.FirstOrDefault(v => v.IdVenta == id);
            if (venta == null) return NotFound();
            _ventas.Remove(venta);
            return NoContent();
        }
    }
}
