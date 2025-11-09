using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentasETL.Domain.Extract.Contracts;

public interface IExtractor<TOut>
{
    Task<IReadOnlyList<TOut>> ExtractAsync(CancellationToken ct = default);
    string SourceName { get; }
}