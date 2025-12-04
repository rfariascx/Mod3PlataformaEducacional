using System;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public record CriarAlunoRequest(string Nome, string Email);

    public record CriarAlunoResponse(Guid AlunoId, string? Erro = null)
    {
        public bool Sucesso => string.IsNullOrEmpty(Erro);
    }

    public class CriarAlunoHandler
    {
        private readonly IAlunoRepositorio _repositorio;

        public CriarAlunoHandler(IAlunoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<CriarAlunoResponse> Handle(CriarAlunoRequest request)
        {
            try
            {
                var emailExiste = await _repositorio.EmailJaExisteAsync(request.Email);
                if (emailExiste)
                    return new CriarAlunoResponse(Guid.Empty, "Email já cadastrado.");

                var aluno = new Aluno(request.Nome, request.Email);
                await _repositorio.AdicionarAsync(aluno);

                return new CriarAlunoResponse(aluno.Id);
            }
            catch (Exception ex)
            {
                return new CriarAlunoResponse(Guid.Empty, ex.Message);
            }
        }
    }
}
