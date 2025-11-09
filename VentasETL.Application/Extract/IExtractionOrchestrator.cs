using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentasETL.Application.Extract;

public interface IExtractionOrchestrator
{
    Task RunAsync(CancellationToken ct = default);
}
