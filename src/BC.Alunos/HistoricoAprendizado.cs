using System;

namespace BC.Alunos
{
    public class HistoricoAprendizado
    {
        public Guid Id { get; private set; }
        public Guid MatriculaId { get; private set; }
        public Guid AulaId { get; private set; }
        public DateTime DataConclusao { get; private set; }
        public int TempoEmMinutos { get; private set; }

        protected HistoricoAprendizado() { }

        public HistoricoAprendizado(Guid matriculaId, Guid aulaId, int tempoEmMinutos)
        {
            if (tempoEmMinutos < 0)
                throw new ArgumentException("Tempo em minutos não pode ser negativo.", nameof(tempoEmMinutos));

            Id = Guid.NewGuid();
            MatriculaId = matriculaId;
            AulaId = aulaId;
            TempoEmMinutos = tempoEmMinutos;
            DataConclusao = DateTime.UtcNow;
        }
    }
}
