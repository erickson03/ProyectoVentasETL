using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentasETL.Domain.Models;

public sealed record Producto
{
    public string ProductCode { get; init; } = "";
    public string? ProductName { get; init; } = "";
    public string? Category { get; init; }
    public string? Subcategory { get; init; }
    public string? Brand { get; init; }
    public decimal? ListPrice { get; init; }
    public string Source { get; init; } = "CSV";
}
