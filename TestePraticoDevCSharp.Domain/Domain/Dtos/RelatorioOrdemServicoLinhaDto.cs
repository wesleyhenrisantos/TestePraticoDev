using System;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Domain.Dtos
{
    public sealed class RelatorioOrdemServicoLinhaDto
    {
        public int OrdemServicoId { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }
        public OrdemServicoStatus Status { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorImpostos { get; set; }
        public decimal ValorTotalComImpostos { get; set; }
    }
}
