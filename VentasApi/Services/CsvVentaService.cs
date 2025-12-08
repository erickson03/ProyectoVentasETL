using System.Globalization;
using VentasApi.Models;

namespace VentasApi.Services
{
    public interface IVentaService
    {
        IEnumerable<Venta> GetAll();
        Venta? GetById(string idVenta);
    }

    public class CsvVentaService : IVentaService
    {
        private readonly string _basePath;

        public CsvVentaService(IWebHostEnvironment env)
        {
            // Carpeta donde están los CSV
            _basePath = Path.Combine(env.ContentRootPath, "Data");
        }

        public IEnumerable<Venta> GetAll()
        {
            var customers = LoadCustomers();
            var orders = LoadOrders();
            var details = LoadOrderDetails();
            var products = LoadProducts();

            var ventas = new List<Venta>();

            // Agrupar detalles por OrderID (para generar LineNumber)
            var detailsByOrder = details
                .GroupBy(d => d.OrderID)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var order in orders)
            {
                if (!detailsByOrder.TryGetValue(order.OrderID, out var detallesPedido))
                    continue; // Pedido sin detalles -> ignorar

                customers.TryGetValue(order.CustomerID, out var customer);

                int lineNumber = 1;

                foreach (var det in detallesPedido)
                {
                    products.TryGetValue(det.ProductID, out var product);

                    // Calcular PrecioUnitario real
                    var unitPrice = det.Quantity > 0
                        ? det.TotalPrice / det.Quantity
                        : 0m;

                    var venta = new Venta
                    {
                        IdVenta = $"ORD-{order.OrderID}-{lineNumber}",
                        OrderId = order.OrderID,
                        LineNumber = lineNumber,
                        ProductId = det.ProductID,
                        Producto = product?.ProductName ?? $"Product {det.ProductID}",
                        CustomerId = order.CustomerID,
                        CustomerName = customer != null
                            ? $"{customer.FirstName} {customer.LastName}"
                            : $"Customer {order.CustomerID}",
                        Cantidad = det.Quantity,
                        PrecioUnitario = unitPrice,
                        Total = det.TotalPrice,
                        FechaVenta = order.OrderDate,
                        Status = order.Status,
                        Fuente = "API"
                    };

                    ventas.Add(venta);
                    lineNumber++;
                }
            }

            return ventas;
        }

        public Venta? GetById(string idVenta)
        {
            return GetAll().FirstOrDefault(v => v.IdVenta == idVenta);
        }

        // ----------------------------------------------------
        // Métodos para leer los CSV
        // ----------------------------------------------------

        private Dictionary<int, CustomerCsv> LoadCustomers()
        {
            var path = Path.Combine(_basePath, "customers.csv");

            return File.ReadAllLines(path)
                .Skip(1)
                .Select(line => line.Split(','))
                .Where(cols => cols.Length >= 7)
                .Select(cols => new CustomerCsv
                {
                    CustomerID = int.Parse(cols[0]),
                    FirstName = cols[1],
                    LastName = cols[2],
                    Email = cols[3],
                    Phone = cols[4],
                    City = cols[5],
                    Country = cols[6]
                })
                .ToDictionary(c => c.CustomerID, c => c);
        }

        private List<OrderCsv> LoadOrders()
        {
            var path = Path.Combine(_basePath, "orders.csv");

            return File.ReadAllLines(path)
                .Skip(1)
                .Select(line => line.Split(','))
                .Where(cols => cols.Length >= 4)
                .Select(cols => new OrderCsv
                {
                    OrderID = int.Parse(cols[0]),
                    CustomerID = int.Parse(cols[1]),
                    OrderDate = DateTime.Parse(cols[2], CultureInfo.InvariantCulture),
                    Status = cols[3]
                })
                .ToList();
        }

        private List<OrderDetailCsv> LoadOrderDetails()
        {
            var path = Path.Combine(_basePath, "order_details.csv");

            return File.ReadAllLines(path)
                .Skip(1)
                .Select(line => line.Split(','))
                .Where(cols => cols.Length >= 4)
                .Select(cols => new OrderDetailCsv
                {
                    OrderID = int.Parse(cols[0]),
                    ProductID = int.Parse(cols[1]),
                    Quantity = int.Parse(cols[2]),
                    TotalPrice = decimal.Parse(cols[3], CultureInfo.InvariantCulture)
                })
                .ToList();
        }

        private Dictionary<int, ProductCsv> LoadProducts()
        {
            var path = Path.Combine(_basePath, "products.csv");

            return File.ReadAllLines(path)
                .Skip(1)
                .Select(line => line.Split(','))
                .Where(cols => cols.Length >= 5)
                .Select(cols => new ProductCsv
                {
                    ProductID = int.Parse(cols[0]),
                    ProductName = cols[1],
                    Category = cols[2],
                    Price = decimal.Parse(cols[3], CultureInfo.InvariantCulture),
                    Stock = int.Parse(cols[4])
                })
                .ToDictionary(p => p.ProductID, p => p);
        }
    }
}
