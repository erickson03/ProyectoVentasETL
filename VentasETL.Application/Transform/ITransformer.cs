using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentasETL.Application.Transform
{
    public interface ITransformer<TIn, TOut>
    {
        IReadOnlyList<TOut> Transform(IReadOnlyList<TIn> input);
    }
}

