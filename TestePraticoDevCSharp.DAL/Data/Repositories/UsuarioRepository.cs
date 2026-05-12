using System;
using System.Data;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class UsuarioRepository
    {
        public Usuario GetByLogin(IDbConnection conn, IDbTransaction tx, string login)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@login", login);
                cmd.CommandText = "select id, nome, login, senha_hash, ativo, data_cadastro from usuarios where login = @login";

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new Usuario
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Nome = Convert.ToString(reader["nome"]),
                        Login = Convert.ToString(reader["login"]),
                        SenhaHash = Convert.ToString(reader["senha_hash"]),
                        Ativo = Convert.ToBoolean(reader["ativo"]),
                        DataCadastro = Convert.ToDateTime(reader["data_cadastro"])
                    };
                }
            }
        }
    }
}
