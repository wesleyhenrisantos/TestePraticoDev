using System;
using System.Collections.Generic;
using System.Data;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class ServicoRepository
    {
        public int Insert(IDbConnection conn, IDbTransaction tx, Servico servico)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@nome", servico.Nome);
                cmd.AddParameter("@valor_base", servico.ValorBase);
                cmd.AddParameter("@percentual_imposto", servico.PercentualImposto);
                cmd.AddParameter("@ativo", servico.Ativo);

                var idObj = cmd.ExecuteScalar(@"
insert into servicos (nome, valor_base, percentual_imposto, ativo)
values (@nome, @valor_base, @percentual_imposto, @ativo)
returning id;");

                return Convert.ToInt32(idObj);
            }
        }

        public void Update(IDbConnection conn, IDbTransaction tx, Servico servico)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", servico.Id);
                cmd.AddParameter("@nome", servico.Nome);
                cmd.AddParameter("@valor_base", servico.ValorBase);
                cmd.AddParameter("@percentual_imposto", servico.PercentualImposto);
                cmd.AddParameter("@ativo", servico.Ativo);

                cmd.ExecuteNonQuery(@"
update servicos
set nome=@nome,
    valor_base=@valor_base,
    percentual_imposto=@percentual_imposto,
    ativo=@ativo
where id=@id;");
            }
        }

        public Servico GetById(IDbConnection conn, IDbTransaction tx, int id)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", id);
                cmd.CommandText = "select id, nome, valor_base, percentual_imposto, ativo from servicos where id=@id";

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new Servico
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Nome = Convert.ToString(reader["nome"]),
                        ValorBase = Convert.ToDecimal(reader["valor_base"]),
                        PercentualImposto = Convert.ToDecimal(reader["percentual_imposto"]),
                        Ativo = Convert.ToBoolean(reader["ativo"])
                    };
                }
            }
        }

        public List<Servico> ListAtivos(IDbConnection conn, IDbTransaction tx)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.CommandText = "select id, nome, valor_base, percentual_imposto, ativo from servicos where ativo=true order by nome";
                var list = new List<Servico>();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Servico
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nome = Convert.ToString(reader["nome"]),
                            ValorBase = Convert.ToDecimal(reader["valor_base"]),
                            PercentualImposto = Convert.ToDecimal(reader["percentual_imposto"]),
                            Ativo = Convert.ToBoolean(reader["ativo"])
                        });
                    }
                }

                return list;
            }
        }
    }
}
