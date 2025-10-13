using System;
using System.Threading;
using System.Threading.Tasks;

namespace BC.Conteudo
{
    public record CadastrarAulaEmCursoRequest(string Titulo, string? MaterialUrl);

    public record CadastrarAulaEmCursoResponse(bool Sucesso, string? Erro = null)
    {
        public static CadastrarAulaEmCursoResponse Ok() => new(true, null);
        public static CadastrarAulaEmCursoResponse Falha(string erro) => new(false, erro);
    }

    public class CadastrarAulaEmCursoHandler
    {
        private readonly ICursoRepositorio _repositorio;

        public CadastrarAulaEmCursoHandler(ICursoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<CadastrarAulaEmCursoResponse> ExecutarAsync(
            Guid cursoId, CadastrarAulaEmCursoRequest request, CancellationToken ct = default)
        {
            var curso = await _repositorio.ObterPorIdAsync(cursoId, ct);
            if (curso is null)
                return CadastrarAulaEmCursoResponse.Falha("Curso não encontrado.");

            try
            {
                var aula = new Aula(request.Titulo, request.MaterialUrl);
                await _repositorio.AtualizarAsync(curso.Id, aula, ct);
                return CadastrarAulaEmCursoResponse.Ok();
            }
            catch (ArgumentException ex)
            {
                return CadastrarAulaEmCursoResponse.Falha(ex.Message);
            }
            catch (Exception ex)
            {
                return CadastrarAulaEmCursoResponse.Falha("Erro inesperado: " + ex.Message);
            }
        }
    }
}
