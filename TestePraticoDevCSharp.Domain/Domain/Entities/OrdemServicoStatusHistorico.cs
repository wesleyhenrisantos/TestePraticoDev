using System;

namespace TestePraticoDevCSharp.Domain.Entities
{
    public sealed class OrdemServicoStatusHistorico
    {
        public int Id { get; set; }
        public int OrdemServicoId { get; set; }
        public OrdemServicoStatus Status { get; set; }
        public DateTime DataHora { get; set; }
        public int UsuarioId { get; set; }
        public string Observacao { get; set; }
    }
}
