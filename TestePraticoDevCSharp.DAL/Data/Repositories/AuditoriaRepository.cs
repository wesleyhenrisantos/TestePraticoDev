using System;
using System.Data;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class AuditoriaRepository
    {
        public void Insert(IDbConnection conn, IDbTransaction tx, string entidade, int idRegistro, string operacao, int usuarioId, string snapshotJson)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@entidade", entidade);
                cmd.AddParameter("@id_registro", idRegistro);
                cmd.AddParameter("@operacao", operacao);
                cmd.AddParameter("@usuario_id", usuarioId);
                cmd.AddParameter("@snapshot_json", snapshotJson);

                cmd.ExecuteNonQuery(@" insert into auditoria_registros (entidade, id_registro, operacao, data_hora, usuario_id, snapshot_json)
                values (@entidade, @id_registro, @operacao, now(), @usuario_id, @snapshot_json::jsonb);");
            }
        }
    }
}
