using System;
using System.Collections.Generic;
using TestePraticoDevCSharp.Data;
using TestePraticoDevCSharp.Data.Repositories;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;
using TestePraticoDevCSharp.Infra.Session;
using TestePraticoDevCSharp.Services.Serialization;

namespace TestePraticoDevCSharp.Services.OrdemServicos
{
    public sealed class OrdemServicoService
    {
        private readonly OrdemServicoRepository _osRepository;
        private readonly OrdemServicoItemRepository _itemRepository;
        private readonly OrdemServicoHistoricoRepository _historicoRepository;
        private readonly AuditoriaRepository _auditoriaRepository;
        private readonly OrdemServicoRelatorioRepository _relatorioRepository;

        public OrdemServicoService()
        {
            _osRepository = new OrdemServicoRepository();
            _itemRepository = new OrdemServicoItemRepository();
            _historicoRepository = new OrdemServicoHistoricoRepository();
            _auditoriaRepository = new AuditoriaRepository();
            _relatorioRepository = new OrdemServicoRelatorioRepository();
        }

        public void Excluir(int osId)
        {
            if (!UserSession.UsuarioId.HasValue) throw new BusinessException("Usuário não autenticado.");

            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    _itemRepository.DeleteByOrdemServicoId(conn, tx, osId);

                    using (var cmd = conn.CreateCommand(tx))
                    {
                        cmd.AddParameter("@ordem_servico_id", osId);
                        cmd.ExecuteNonQuery("delete from ordens_servico_status_historico where ordem_servico_id=@ordem_servico_id");
                    }

                    using (var cmd = conn.CreateCommand(tx))
                    {
                        cmd.AddParameter("@id", osId);
                        cmd.ExecuteNonQuery("delete from ordens_servico where id=@id");
                    }

                    tx.Commit();
                }
            }
        }

        public RelatorioOrdemServicoResultadoDto ConsultarRelatorio(RelatorioOrdemServicoFiltro filtro)
        {
            if (filtro != null && filtro.Inicio.HasValue && filtro.Fim.HasValue && filtro.Inicio.Value.Date > filtro.Fim.Value.Date)
            {
                throw new BusinessException("Período inválido: data inicial maior que a final.");
            }

            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    return _relatorioRepository.Consultar(conn, tx, filtro);
                }
            }
        }

        public OrdemServico Abrir(int id)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    var os = _osRepository.GetById(conn, tx, id);
                    if (os == null) return null;

                    os.Itens = _itemRepository.ListByOrdemServicoId(conn, tx, id);
                    return os;
                }
            }
        }

        public List<OrdemServico> Listar(DateTime? inicio, DateTime? fim, int? clienteId, OrdemServicoStatus? status, int page, int pageSize)
        {
            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    return _osRepository.List(conn, tx, inicio, fim, clienteId, status, page, pageSize);
                }
            }
        }

        public int Salvar(OrdemServico os)
        {
            if (!UserSession.UsuarioId.HasValue) throw new BusinessException("Usuário não autenticado.");

            Validar(os);
            RecalcularTotais(os);

            try
            {
                using (var conn = AppServices.ConnectionFactory.Create())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        var usuarioId = UserSession.UsuarioId.Value;
                        AplicarContextoAuditoria(conn, tx, usuarioId);
                        var operacao = os.Id <= 0 ? "INSERT" : "UPDATE";

                        if (os.Id <= 0)
                        {
                            os.DataAbertura = os.DataAbertura == default(DateTime) ? DateTime.Now : os.DataAbertura;
                            os.Id = _osRepository.Insert(conn, tx, os);
                        }
                        else
                        {
                            var ok = _osRepository.UpdateWithConcurrency(conn, tx, os);
                            if (!ok)
                            {
                                throw new ConcurrencyException("A Ordem de Serviço foi alterada por outro usuário. Reabra a OS e tente novamente.");
                            }
                        }

                        _itemRepository.DeleteByOrdemServicoId(conn, tx, os.Id);
                        foreach (var item in os.Itens)
                        {
                            item.OrdemServicoId = os.Id;
                            _itemRepository.Insert(conn, tx, item);
                        }

                        _historicoRepository.Insert(conn, tx, new OrdemServicoStatusHistorico
                        {
                            OrdemServicoId = os.Id,
                            Status = os.Status,
                            UsuarioId = usuarioId,
                            Observacao = os.Observacao
                        });

                        var snapshot = JsonSerializer.Serialize(os);
                        _auditoriaRepository.Insert(conn, tx, "ordens_servico", os.Id, operacao, usuarioId, snapshot);

                        tx.Commit();
                        return os.Id;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new BusinessException("Falha ao salvar a Ordem de Serviço.", ex);
            }
        }

        public void AlterarStatus(int osId, int versao, OrdemServicoStatus novoStatus, string observacao)
        {
            if (!UserSession.UsuarioId.HasValue) throw new BusinessException("Usuário não autenticado.");

            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    AplicarContextoAuditoria(conn, tx, UserSession.UsuarioId.Value);
                    var os = _osRepository.GetById(conn, tx, osId);
                    if (os == null) throw new BusinessException("OS não encontrada.");

                    os.Itens = _itemRepository.ListByOrdemServicoId(conn, tx, osId);
                    if (novoStatus == OrdemServicoStatus.Concluida)
                    {
                        if (os.ValorTotal <= 0) throw new BusinessException("Não é permitido concluir OS com valor total igual a 0.");
                        os.DataConclusao = DateTime.Now;
                    }

                    os.Status = novoStatus;
                    os.Observacao = observacao;
                    os.Versao = versao;

                    var ok = _osRepository.UpdateWithConcurrency(conn, tx, os);
                    if (!ok)
                    {
                        throw new ConcurrencyException("A Ordem de Serviço foi alterada por outro usuário. Reabra a OS e tente novamente.");
                    }

                    _historicoRepository.Insert(conn, tx, new OrdemServicoStatusHistorico
                    {
                        OrdemServicoId = os.Id,
                        Status = novoStatus,
                        UsuarioId = UserSession.UsuarioId.Value,
                        Observacao = observacao
                    });

                    var snapshot = JsonSerializer.Serialize(os);
                    _auditoriaRepository.Insert(conn, tx, "ordens_servico", os.Id, "UPDATE", UserSession.UsuarioId.Value, snapshot);

                    tx.Commit();
                }
            }
        }

        private static void AplicarContextoAuditoria(System.Data.IDbConnection conn, System.Data.IDbTransaction tx, int usuarioId)
        {
            using (var cmd = conn.CreateCommand(tx))
            {
                cmd.AddParameter("@usuario_id", usuarioId);
                cmd.ExecuteNonQuery("select set_config('app.usuario_id', @usuario_id::text, true);");
                cmd.ExecuteNonQuery("select set_config('audit.usuario_id', @usuario_id::text, true);");
            }
        }

        private static void Validar(OrdemServico os)
        {
            if (os == null) throw new BusinessException("OS inválida.");
            if (os.ClienteId <= 0) throw new BusinessException("Selecione um cliente.");
            if (os.Itens == null) os.Itens = new List<OrdemServicoItem>();

            if (os.Status == OrdemServicoStatus.Concluida || os.Status == OrdemServicoStatus.Cancelada)
            {
                throw new BusinessException("Não é permitido editar itens quando a OS está Concluída ou Cancelada.");
            }

            foreach (var item in os.Itens)
            {
                if (item.ServicoId <= 0) throw new BusinessException("Item com serviço inválido.");
                if (item.Quantidade <= 0) throw new BusinessException("Quantidade deve ser maior que zero.");
                if (item.ValorUnitario <= 0) throw new BusinessException("Valor unitário deve ser maior que zero.");
                if (item.PercentualImpostoAplicado < 0 || item.PercentualImpostoAplicado > 100) throw new BusinessException("Percentual de imposto inválido.");
            }
        }

        private static void RecalcularTotais(OrdemServico os)
        {
            decimal total = 0;
            foreach (var item in os.Itens)
            {
                var imposto = (item.Quantidade * item.ValorUnitario) * (item.PercentualImpostoAplicado / 100m);
                item.ValorTotalItem = (item.Quantidade * item.ValorUnitario) + imposto;
                total += item.ValorTotalItem;
            }

            os.ValorTotal = total;
        }
    }
}
