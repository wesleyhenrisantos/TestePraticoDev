using System;
using TestePraticoDevCSharp.Data;
using TestePraticoDevCSharp.Data.Repositories;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;

namespace TestePraticoDevCSharp.Services.Servicos
{
    public sealed class ServicoService
    {
        private readonly ServicoRepository _repository;

        public ServicoService()
        {
            _repository = new ServicoRepository();
        }

        public int Salvar(Servico servico)
        {
            Validar(servico);

            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    int id;
                    if (servico.Id <= 0)
                    {
                        id = _repository.Insert(conn, tx, servico);
                    }
                    else
                    {
                        _repository.Update(conn, tx, servico);
                        id = servico.Id;
                    }

                    tx.Commit();
                    return id;
                }
            }
        }

        public System.Collections.Generic.List<Servico> ListarAtivos()
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    return _repository.ListAtivos(conn, tx);
                }
            }
        }

        public void Excluir(int servicoId)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    using (var cmd = conn.CreateCommand(tx))
                    {
                        cmd.AddParameter("@id", servicoId);
                        cmd.ExecuteNonQuery("delete from servicos where id=@id");
                    }

                    tx.Commit();
                }
            }
        }

        private static void Validar(Servico servico)
        {
            if (servico == null) throw new BusinessException("Serviço inválido.");
            if (string.IsNullOrWhiteSpace(servico.Nome)) throw new BusinessException("Nome é obrigatório.");
            if (servico.ValorBase <= 0) throw new BusinessException("ValorBase deve ser maior que zero.");
            if (servico.PercentualImposto < 0 || servico.PercentualImposto > 100) throw new BusinessException("PercentualImposto deve estar entre 0 e 100.");
        }
    }
}
