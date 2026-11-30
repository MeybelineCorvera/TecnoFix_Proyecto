using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecnoFix.Clases;

namespace TecnoFix.Reportes
{
    public interface IReporte
    {
        string Titulo { get; }
        ResultadoReporte Ejecutar(List<OrdenDetalle> ordenes, List<Estado> estados);
    }
}
