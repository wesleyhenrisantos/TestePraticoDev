using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class OrdemServicoRelatorioRepository
    {
        public RelatorioOrdemServicoResultadoDto Consultar(IDbConnection conn, IDbTransaction tx, RelatorioOrdemServicoFiltro filtro)
        {
            var sql = new StringBuilder();
            sql.Append(@"
select
    os.id as ordem_servico_id,
    os.data_abertura,
    os.data_conclusao,
    os.status,
    c.id as cliente_id,
    c.nome as cliente_nome,
    os.valor_total,
     coalesce(sum((i.quantidade * i.valor_unitario) * (i.percentual_imposto_aplicado / 100.0)), 0) as valor_impostos
from ordens_servico os
inner join clientes c on c.id = os.cliente_id
left join ordens_servico_itens i on i.ordem_servico_id = os.id
where 1=1");

            using (var cmd = conn.CreateCommand(tx))
            {
                if (filtro != null)
                {
                    if (filtro.Inicio.HasValue)
                    {
                        sql.Append(" and os.data_abertura >= @inicio ");
                        cmd.AddParameter("@inicio", filtro.Inicio.Value);
                    }

                    if (filtro.Fim.HasValue)
                    {
                        sql.Append(" and os.data_abertura <= @fim ");
                        cmd.AddParameter("@fim", filtro.Fim.Value);
                    }

                    if (filtro.ClienteId.HasValue)
                    {
                        sql.Append(" and os.cliente_id = @cliente_id ");
                        cmd.AddParameter("@cliente_id", filtro.ClienteId.Value);
                    }

                    if (filtro.Status.HasValue)
                    {
                        sql.Append(" and os.status = @status ");
                        cmd.AddParameter("@status", (int)filtro.Status.Value);
                    }
                }

                sql.Append(@"
group by os.id, os.data_abertura, os.data_conclusao, os.status, c.id, c.nome, os.valor_total
order by c.nome, os.data_abertura desc, os.id desc;");

                cmd.CommandText = sql.ToString();

                var resultado = new RelatorioOrdemServicoResultadoDto();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var valorTotal = Convert.ToDecimal(reader["valor_total"]);
                        var valorImpostos = Convert.ToDecimal(reader["valor_impostos"]);

                        var linha = new RelatorioOrdemServicoLinhaDto
                        {
                            OrdemServicoId = Convert.ToInt32(reader["ordem_servico_id"]),
                            DataAbertura = Convert.ToDateTime(reader["data_abertura"]),
                            DataConclusao = reader["data_conclusao"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["data_conclusao"]),
                            Status = (OrdemServicoStatus)Convert.ToInt32(reader["status"]),
                            ClienteId = Convert.ToInt32(reader["cliente_id"]),
                            ClienteNome = Convert.ToString(reader["cliente_nome"]),
                            ValorTotal = valorTotal,
                            ValorImpostos = valorImpostos,
                            ValorTotalComImpostos = valorTotal + valorImpostos
                        };

                        resultado.Linhas.Add(linha);
                    }
                }

                resultado.Resumo = CalcularResumo(resultado.Linhas);
                return resultado;
            }
        }

        private static RelatorioOrdemServicoResumoDto CalcularResumo(List<RelatorioOrdemServicoLinhaDto> linhas)
        {
            var resumo = new RelatorioOrdemServicoResumoDto();
            if (linhas == null || linhas.Count == 0) return resumo;

            resumo.QuantidadeOrdensServico = linhas.Count;
            foreach (var l in linhas)
            {
                resumo.ValorTotal += l.ValorTotal;
                resumo.ValorImpostos += l.ValorImpostos;
                resumo.ValorTotalComImpostos += l.ValorTotalComImpostos;
            }

            return resumo;
        }
    }
}
