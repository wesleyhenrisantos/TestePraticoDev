namespace TestePraticoDevCSharp.Domain.Dtos
{
    public sealed class RelatorioOrdemServicoResumoDto
    {
        public int QuantidadeOrdensServico { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorImpostos { get; set; }
        public decimal ValorTotalComImpostos { get; set; }
    }
}
