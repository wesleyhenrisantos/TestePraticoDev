using System;
using TestePraticoDevCSharp.Data.Repositories;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;

namespace TestePraticoDevCSharp.Services.Clientes
{
    public sealed class ClienteService
    {
        private readonly ClienteRepository _repository;

        public ClienteService()
        {
            _repository = new ClienteRepository();
        }

        public int Salvar(Cliente cliente)
        {
            Validar(cliente);

            cliente.Nome = (cliente.Nome ?? string.Empty).Trim();
            cliente.Documento = NormalizarDocumento(cliente.Documento);
            cliente.Email = (cliente.Email ?? string.Empty).Trim();
            cliente.Telefone = (cliente.Telefone ?? string.Empty).Trim();

            try
            {
                using (var conn = AppServices.ConnectionFactory.Create())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        int id;
                        if (cliente.Id <= 0)
                        {
                            id = _repository.Insert(conn, tx, cliente);
                        }
                        else
                        {
                            _repository.Update(conn, tx, cliente);
                            id = cliente.Id;
                        }

                        tx.Commit();
                        return id;
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsPostgresUniqueViolation(ex, "uq_clientes_documento"))
                {
                    throw new BusinessException("Já existe um cliente cadastrado com este documento.", ex);
                }

                throw new BusinessException("Falha ao salvar o cliente.", ex);
            }
        }

        private static bool IsPostgresUniqueViolation(Exception ex, string constraintName)
        {
            Exception current = ex;
            while (current != null)
            {
                var type = current.GetType();

                if (string.Equals(type.FullName, "Npgsql.PostgresException", StringComparison.Ordinal))
                {
                    var sqlStateProp = type.GetProperty("SqlState");
                    var constraintProp = type.GetProperty("ConstraintName");

                    var sqlState = sqlStateProp != null ? sqlStateProp.GetValue(current, null) as string : null;
                    var constraint = constraintProp != null ? constraintProp.GetValue(current, null) as string : null;

                    if (string.Equals(sqlState, "23505", StringComparison.Ordinal))
                    {
                        if (string.IsNullOrWhiteSpace(constraintName)) return true;
                        return string.Equals(constraint, constraintName, StringComparison.OrdinalIgnoreCase);
                    }
                }

                current = current.InnerException;
            }

            return false;
        }

        private static string NormalizarDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento)) return documento;

            documento = documento.Trim();

            var chars = new char[documento.Length];
            var idx = 0;
            for (var i = 0; i < documento.Length; i++)
            {
                var c = documento[i];
                if (char.IsDigit(c)) chars[idx++] = c;
            }

            return idx == 0 ? string.Empty : new string(chars, 0, idx);
        }

        public void Excluir(int clienteId)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    if (_repository.HasOrdemServicoVinculada(conn, tx, clienteId))
                    {
                        throw new BusinessException("Não é permitido excluir: existe Ordem de Serviço vinculada a este cliente.");
                    }

                    _repository.Delete(conn, tx, clienteId);
                    tx.Commit();
                }
            }
        }

        public System.Collections.Generic.List<Cliente> Pesquisar(ClienteFiltro filtro, Paginacao paginacao)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    if (filtro != null)
                    {
                        filtro.Nome = (filtro.Nome ?? string.Empty).Trim();
                        filtro.Documento = NormalizarDocumento(filtro.Documento);
                    }

                    return _repository.Search(conn, tx, filtro, paginacao);
                }
            }
        }

        public Cliente Obter(int clienteId)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    return _repository.GetById(conn, tx, clienteId);
                }
            }
        }

        private static void Validar(Cliente cliente)
        {
            if (cliente == null) throw new BusinessException("Cliente inválido.");
            if (string.IsNullOrWhiteSpace(cliente.Nome)) throw new BusinessException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(cliente.Documento)) throw new BusinessException("Documento é obrigatório.");
        }
    }
}
