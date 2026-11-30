using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecnoFix.Clases;

namespace TecnoFix.Reportes
{
    public class ReporteOrdenesPorEstado : IReporte
    {
        public string Titulo => "1. Órdenes por estado";

        public ResultadoReporte Ejecutar(List<OrdenDetalle> ordenes, List<Estado> estados)
        {
            var datos = (from e in estados
                         join o in ordenes on e.Id equals o.IdEstado into grupo
                         select new
                         {
                             Estado = e.Nombre,
                             Cantidad = grupo.Count()
                         }).ToList();

            return new ResultadoReporte
            {
                Datos = datos,
                Resumen = $"Total general de órdenes: {ordenes.Count}"
            };
        }
    }
}