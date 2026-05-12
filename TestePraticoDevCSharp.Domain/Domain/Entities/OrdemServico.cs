using System;
using System.Collections.Generic;

namespace TestePraticoDevCSharp.Domain.Entities
{
    public sealed class OrdemServico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }
        public OrdemServicoStatus Status { get; set; }
        public string Observacao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Versao { get; set; }

        public List<OrdemServicoItem> Itens { get; set; }

        public OrdemServico()
        {
            Itens = new List<OrdemServicoItem>();
        }
    }
}
