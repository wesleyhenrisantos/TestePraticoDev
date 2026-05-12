using System;
using System.Collections.Generic;
using System.Data;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class OrdemServicoItemRepository
    {
        public List<OrdemServicoItem> ListByOrdemServicoId(IDbConnection conn, IDbTransaction tx, int ordemServicoId)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@ordem_servico_id", ordemServicoId);
                cmd.CommandText = @"
select id, ordem_servico_id, servico_id, quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item
from ordens_servico_itens
where ordem_servico_id=@ordem_servico_id
order by id;";

                var list = new List<OrdemServicoItem>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrdemServicoItem
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            OrdemServicoId = Convert.ToInt32(reader["ordem_servico_id"]),
                            ServicoId = Convert.ToInt32(reader["servico_id"]),
                            Quantidade = Convert.ToInt32(reader["quantidade"]),
                            ValorUnitario = Convert.ToDecimal(reader["valor_unitario"]),
                            PercentualImpostoAplicado = Convert.ToDecimal(reader["percentual_imposto_aplicado"]),
                            ValorTotalItem = Convert.ToDecimal(reader["valor_total_item"])
                        });
                    }
                }

                return list;
            }
        }

        public int Insert(IDbConnection conn, IDbTransaction tx, OrdemServicoItem item)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@ordem_servico_id", item.OrdemServicoId);
                cmd.AddParameter("@servico_id", item.ServicoId);
                cmd.AddParameter("@quantidade", item.Quantidade);
                cmd.AddParameter("@valor_unitario", item.ValorUnitario);
                cmd.AddParameter("@percentual_imposto_aplicado", item.PercentualImpostoAplicado);
                cmd.AddParameter("@valor_total_item", item.ValorTotalItem);

                var idObj = cmd.ExecuteScalar(@"
insert into ordens_servico_itens (ordem_servico_id, servico_id, quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
values (@ordem_servico_id, @servico_id, @quantidade, @valor_unitario, @percentual_imposto_aplicado, @valor_total_item)
returning id;");

                return Convert.ToInt32(idObj);
            }
        }

        public void DeleteByOrdemServicoId(IDbConnection conn, IDbTransaction tx, int ordemServicoId)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@ordem_servico_id", ordemServicoId);
                cmd.ExecuteNonQuery("delete from ordens_servico_itens where ordem_servico_id=@ordem_servico_id");
            }
        }
    }
}
