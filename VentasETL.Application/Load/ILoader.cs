using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentasETL.Application.Load
{
    public interface ILoader<T>
    {
        Task LoadAsync(IReadOnlyList<T> data, CancellationToken ct = default);
    }
}

