using System;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public record GerarCertificadoRequest(Guid AlunoId, Guid MatriculaId, string CursoNome);

    public record GerarCertificadoResponse(Guid CertificadoId, string CodigoVerificacao, string? Erro = null)
    {
        public bool Sucesso => string.IsNullOrEmpty(Erro);
    }

    public class GerarCertificadoHandler
    {
        private readonly IAlunoRepositorio _alunoRepositorio;
        private readonly IMatriculaRepositorio _matriculaRepositorio;

        public GerarCertificadoHandler(IAlunoRepositorio alunoRepositorio, IMatriculaRepositorio matriculaRepositorio)
        {
            _alunoRepositorio = alunoRepositorio;
            _matriculaRepositorio = matriculaRepositorio;
        }

        public async Task<GerarCertificadoResponse> Handle(GerarCertificadoRequest request)
        {
            try
            {
                var aluno = await _alunoRepositorio.ObterPorIdAsync(request.AlunoId);
                if (aluno == null)
                    return new GerarCertificadoResponse(Guid.Empty, string.Empty, "Aluno não encontrado.");

                var matricula = await _matriculaRepositorio.ObterPorIdAsync(request.MatriculaId);
                if (matricula == null)
                    return new GerarCertificadoResponse(Guid.Empty, string.Empty, "Matrícula não encontrada.");

                if (matricula.Status != StatusMatricula.Concluida)
                    return new GerarCertificadoResponse(Guid.Empty, string.Empty, "Curso não concluído.");

                var certificado = aluno.GerarCertificado(request.MatriculaId, request.CursoNome);
                await _alunoRepositorio.AtualizarAsync(aluno);

                return new GerarCertificadoResponse(certificado.Id, certificado.CodigoVerificacao);
            }
            catch (Exception ex)
            {
                return new GerarCertificadoResponse(Guid.Empty, string.Empty, ex.Message);
            }
        }
    }
}
