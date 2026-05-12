using System;

namespace TestePraticoDevCSharp.Domain.Entities
{
    public sealed class AuditoriaRegistro
    {
        public int Id { get; set; }
        public string Entidade { get; set; }
        public int IdRegistro { get; set; }
        public string Operacao { get; set; }
        public DateTime DataHora { get; set; }
        public int UsuarioId { get; set; }
        public string SnapshotJson { get; set; }
    }
}
