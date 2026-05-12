using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;

namespace TestePraticoDevCSharp.Data.Repositories
{
    public sealed class ClienteRepository
    {
        public int Insert(IDbConnection conn, IDbTransaction tx, Cliente cliente)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@nome", cliente.Nome);
                cmd.AddParameter("@documento", cliente.Documento);
                cmd.AddParameter("@tipo", (int)cliente.Tipo);
                cmd.AddParameter("@email", cliente.Email);
                cmd.AddParameter("@telefone", cliente.Telefone);
                cmd.AddParameter("@ativo", cliente.Ativo);

                var idObj = cmd.ExecuteScalar(@"insert into clientes (nome, documento, tipo, email, telefone, data_cadastro, ativo)
                values (@nome, @documento, @tipo, @email, @telefone, now(), @ativo)
                returning id;");

                return Convert.ToInt32(idObj);
            }
        }

        public void Update(IDbConnection conn, IDbTransaction tx, Cliente cliente)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", cliente.Id);
                cmd.AddParameter("@nome", cliente.Nome);
                cmd.AddParameter("@documento", cliente.Documento);
                cmd.AddParameter("@tipo", (int)cliente.Tipo);
                cmd.AddParameter("@email", cliente.Email);
                cmd.AddParameter("@telefone", cliente.Telefone);
                cmd.AddParameter("@ativo", cliente.Ativo);

                cmd.ExecuteNonQuery(@"update clientes set nome=@nome, documento=@documento, tipo=@tipo, email=@email,
                    telefone=@telefone, ativo=@ativo where id=@id;");
            }
        }

        public Cliente GetById(IDbConnection conn, IDbTransaction tx, int id)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", id);
                cmd.CommandText = "select id, nome, documento, tipo, email, telefone, data_cadastro, ativo from clientes where id=@id";

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new Cliente
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Nome = Convert.ToString(reader["nome"]),
                        Documento = Convert.ToString(reader["documento"]),
                        Tipo = (ClienteTipo)Convert.ToInt32(reader["tipo"]),
                        Email = reader["email"] == DBNull.Value ? null : Convert.ToString(reader["email"]),
                        Telefone = reader["telefone"] == DBNull.Value ? null : Convert.ToString(reader["telefone"]),
                        DataCadastro = Convert.ToDateTime(reader["data_cadastro"]),
                        Ativo = Convert.ToBoolean(reader["ativo"])
                    };
                }
            }
        }

        public List<Cliente> Search(IDbConnection conn, IDbTransaction tx, ClienteFiltro filtro, Paginacao paginacao)
        {
            var sql = new StringBuilder();
            sql.Append("select id, nome, documento, tipo, email, telefone, data_cadastro, ativo from clientes where 1=1 ");

            using (var cmd = conn.CreateCommand(tx))
            {
                if (filtro != null)
                {
                    if (!string.IsNullOrWhiteSpace(filtro.Nome))
                    {
                        sql.Append(" and nome ilike @nome ");
                        cmd.AddParameter("@nome", "%" + filtro.Nome + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(filtro.Documento))
                    {
                        sql.Append(" and documento = @documento ");
                        cmd.AddParameter("@documento", filtro.Documento);
                    }

                    if (filtro.Ativo.HasValue)
                    {
                        sql.Append(" and ativo = @ativo ");
                        cmd.AddParameter("@ativo", filtro.Ativo.Value);
                    }
                }

                sql.Append(" order by nome ");
                sql.Append(" limit @limit offset @offset ");
                cmd.AddParameter("@limit", paginacao.PageSize);
                cmd.AddParameter("@offset", paginacao.Offset);

                cmd.CommandText = sql.ToString();

                var list = new List<Cliente>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Cliente
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nome = Convert.ToString(reader["nome"]),
                            Documento = Convert.ToString(reader["documento"]),
                            Tipo = (ClienteTipo)Convert.ToInt32(reader["tipo"]),
                            Email = reader["email"] == DBNull.Value ? null : Convert.ToString(reader["email"]),
                            Telefone = reader["telefone"] == DBNull.Value ? null : Convert.ToString(reader["telefone"]),
                            DataCadastro = Convert.ToDateTime(reader["data_cadastro"]),
                            Ativo = Convert.ToBoolean(reader["ativo"])
                        });
                    }
                }

                return list;
            }
        }

        public bool HasOrdemServicoVinculada(IDbConnection conn, IDbTransaction tx, int clienteId)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@cliente_id", clienteId);
                var obj = cmd.ExecuteScalar("select count(1) from ordens_servico where cliente_id = @cliente_id");
                return Convert.ToInt32(obj) > 0;
            }
        }

        public void Delete(IDbConnection conn, IDbTransaction tx, int id)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@id", id);
                cmd.ExecuteNonQuery("delete from clientes where id=@id");
            }
        }
    }
}
