using System.Collections.Generic;

namespace TestePraticoDevCSharp.Domain.Dtos
{
    public sealed class RelatorioOrdemServicoResultadoDto
    {
        public List<RelatorioOrdemServicoLinhaDto> Linhas { get; set; }
        public RelatorioOrdemServicoResumoDto Resumo { get; set; }

        public RelatorioOrdemServicoResultadoDto()
        {
            Linhas = new List<RelatorioOrdemServicoLinhaDto>();
            Resumo = new RelatorioOrdemServicoResumoDto();
        }
    }
}
