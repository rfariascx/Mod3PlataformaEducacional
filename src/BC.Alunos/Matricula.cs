using System;
using BC.Alunos;

namespace BC.Alunos
{
    public class Matricula
    {
        public Guid Id { get; private set; }
        public Guid AlunoId { get; private set; }
        public Guid CursoId { get; private set; }
        public DateTime DataMatricula { get; private set; }
        public StatusMatricula Status { get; private set; }

        protected Matricula() { }

        public Matricula(Guid alunoId, Guid cursoId)
        {
            Id = Guid.NewGuid();
            AlunoId = alunoId;
            CursoId = cursoId;
            DataMatricula = DateTime.UtcNow;
            Status = StatusMatricula.PendentePagamento;
        }

        public void ConfirmarPagamento()
        {
            if (Status != StatusMatricula.PendentePagamento)
                throw new InvalidOperationException("Pagamento já confirmado ou matrícula inválida.");

            Status = StatusMatricula.Ativa;
        }

        public void ConcluirCurso()
        {
            if (Status != StatusMatricula.Ativa)
                throw new InvalidOperationException("Somente matrículas ativas podem ser concluídas.");

            Status = StatusMatricula.Concluida;
        }
    }
}
