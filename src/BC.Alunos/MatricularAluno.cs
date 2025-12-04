using System;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public record MatricularAlunoRequest(Guid AlunoId, Guid CursoId);

    public record MatricularAlunoResponse(Guid MatriculaId, string Status, string? Erro = null)
    {
        public bool Sucesso => string.IsNullOrEmpty(Erro);
    }

    public class MatricularAlunoHandler
    {
        private readonly IAlunoRepositorio _alunoRepositorio;
        private readonly IMatriculaRepositorio _matriculaRepositorio;

        public MatricularAlunoHandler(IAlunoRepositorio alunoRepositorio, IMatriculaRepositorio matriculaRepositorio)
        {
            _alunoRepositorio = alunoRepositorio;
            _matriculaRepositorio = matriculaRepositorio;
        }

        public async Task<MatricularAlunoResponse> Handle(MatricularAlunoRequest request)
        {
            try
            {
                var aluno = await _alunoRepositorio.ObterPorIdAsync(request.AlunoId);
                if (aluno == null)
                    return new MatricularAlunoResponse(Guid.Empty, "Falha", "Aluno não encontrado.");

                var jaMatriculado = await _matriculaRepositorio.AlunoJaMatriculadoNoCursoAsync(request.AlunoId, request.CursoId);
                if (jaMatriculado)
                    return new MatricularAlunoResponse(Guid.Empty, "Falha", "Aluno já matriculado neste curso.");

                var matricula = aluno.MatricularEmCurso(request.CursoId);
                await _matriculaRepositorio.AdicionarAsync(matricula);
                await _alunoRepositorio.AtualizarAsync(aluno);

                return new MatricularAlunoResponse(matricula.Id, "Sucesso");
            }
            catch (Exception ex)
            {
                return new MatricularAlunoResponse(Guid.Empty, "Falha", ex.Message);
            }
        }
    }
}
