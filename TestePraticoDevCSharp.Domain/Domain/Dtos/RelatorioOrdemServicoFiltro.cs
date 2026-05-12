using System;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Domain.Dtos
{
    public sealed class RelatorioOrdemServicoFiltro
    {
        public DateTime? Inicio { get; set; }
        public DateTime? Fim { get; set; }
        public int? ClienteId { get; set; }
        public OrdemServicoStatus? Status { get; set; }
    }
}
