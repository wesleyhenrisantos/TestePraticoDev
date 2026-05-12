using System;
using System.Data;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class OrdemServicoHistoricoRepository
    {
        public int Insert(IDbConnection conn, IDbTransaction tx, OrdemServicoStatusHistorico historico)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@ordem_servico_id", historico.OrdemServicoId);
                cmd.AddParameter("@status", (int)historico.Status);
                cmd.AddParameter("@usuario_id", historico.UsuarioId);
                cmd.AddParameter("@observacao", historico.Observacao);

                var idObj = cmd.ExecuteScalar(@"
insert into ordens_servico_status_historico (ordem_servico_id, status, data_hora, usuario_id, observacao)
values (@ordem_servico_id, @status, now(), @usuario_id, @observacao)
returning id;");

                return Convert.ToInt32(idObj);
            }
        }
    }
}
