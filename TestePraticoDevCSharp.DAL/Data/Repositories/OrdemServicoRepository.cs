using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class OrdemServicoRepository
    {
        public OrdemServico GetById(IDbConnection conn, IDbTransaction tx, int id)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", id);
                cmd.CommandText = @"
select id, cliente_id, data_abertura, data_conclusao, status, observacao, valor_total, versao
from ordens_servico
where id=@id;";

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return Map(reader);
                }
            }
        }

        public List<OrdemServico> List(IDbConnection conn, IDbTransaction tx, DateTime? inicio, DateTime? fim, int? clienteId, OrdemServicoStatus? status, int page, int pageSize)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                var sql = new StringBuilder();
                sql.Append(@"
select id, cliente_id, data_abertura, data_conclusao, status, observacao, valor_total, versao
from ordens_servico
where 1=1");

                if (inicio.HasValue)
                {
                    sql.Append(" and data_abertura >= @inicio ");
                    cmd.AddParameter("@inicio", inicio.Value);
                }

                if (fim.HasValue)
                {
                    sql.Append(" and data_abertura <= @fim ");
                    cmd.AddParameter("@fim", fim.Value);
                }

                if (clienteId.HasValue)
                {
                    sql.Append(" and cliente_id = @cliente_id ");
                    cmd.AddParameter("@cliente_id", clienteId.Value);
                }

                if (status.HasValue)
                {
                    sql.Append(" and status = @status ");
                    cmd.AddParameter("@status", (int)status.Value);
                }

                sql.Append(" order by data_abertura desc, id desc ");
                sql.Append(" limit @limit offset @offset ");

                var safePage = page <= 0 ? 1 : page;
                var safePageSize = pageSize <= 0 ? 50 : pageSize;

                cmd.AddParameter("@limit", safePageSize);
                cmd.AddParameter("@offset", (safePage - 1) * safePageSize);

                cmd.CommandText = sql.ToString();

                var list = new List<OrdemServico>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }

                return list;
            }
        }

        public int Insert(IDbConnection conn, IDbTransaction tx, OrdemServico os)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@cliente_id", os.ClienteId);
                cmd.AddParameter("@data_abertura", os.DataAbertura == default(DateTime) ? DateTime.Now : os.DataAbertura);
                cmd.AddParameter("@data_conclusao", os.DataConclusao);
                cmd.AddParameter("@status", (int)os.Status);
                cmd.AddParameter("@observacao", os.Observacao);
                cmd.AddParameter("@valor_total", os.ValorTotal);
                cmd.AddParameter("@versao", os.Versao <= 0 ? 1 : os.Versao);

                var idObj = cmd.ExecuteScalar(@"
insert into ordens_servico (cliente_id, data_abertura, data_conclusao, status, observacao, valor_total, versao)
values (@cliente_id, @data_abertura, @data_conclusao, @status, @observacao, @valor_total, @versao)
returning id;");

                return Convert.ToInt32(idObj);
            }
        }

        public bool UpdateWithConcurrency(IDbConnection conn, IDbTransaction tx, OrdemServico os)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", os.Id);
                cmd.AddParameter("@cliente_id", os.ClienteId);
                cmd.AddParameter("@data_abertura", os.DataAbertura);
                cmd.AddParameter("@data_conclusao", os.DataConclusao);
                cmd.AddParameter("@status", (int)os.Status);
                cmd.AddParameter("@observacao", os.Observacao);
                cmd.AddParameter("@valor_total", os.ValorTotal);
                cmd.AddParameter("@versao_atual", os.Versao);

                var rows = cmd.ExecuteNonQuery(@" update ordens_servico set cliente_id=@cliente_id, data_abertura=@data_abertura, data_conclusao=@data_conclusao,
                  status=@status, observacao=@observacao, valor_total=@valor_total, versao=versao+1 where id=@id and versao=@versao_atual;");

                if (rows > 0)
                {
                    os.Versao = os.Versao + 1;
                    return true;
                }

                return false;
            }
        }

        private static OrdemServico Map(IDataRecord r)
        {
            return new OrdemServico
            {
                Id = Convert.ToInt32(r["id"]),
                ClienteId = Convert.ToInt32(r["cliente_id"]),
                DataAbertura = Convert.ToDateTime(r["data_abertura"]),
                DataConclusao = r["data_conclusao"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["data_conclusao"]),
                Status = (OrdemServicoStatus)Convert.ToInt32(r["status"]),
                Observacao = r["observacao"] == DBNull.Value ? null : Convert.ToString(r["observacao"]),
                ValorTotal = Convert.ToDecimal(r["valor_total"]),
                Versao = Convert.ToInt32(r["versao"])
            };
        }
    }
}
