using System;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public record ConfirmarPagamentoMatriculaRequest(Guid MatriculaId);

    public record ConfirmarPagamentoMatriculaResponse(bool Sucesso, string? Erro = null);

    public class ConfirmarPagamentoMatriculaHandler
    {
        private readonly IMatriculaRepositorio _repositorio;

        public ConfirmarPagamentoMatriculaHandler(IMatriculaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<ConfirmarPagamentoMatriculaResponse> Handle(ConfirmarPagamentoMatriculaRequest request)
        {
            try
            {
                var matricula = await _repositorio.ObterPorIdAsync(request.MatriculaId);
                if (matricula == null)
                    return new ConfirmarPagamentoMatriculaResponse(false, "Matrícula não encontrada.");

                matricula.ConfirmarPagamento();
                await _repositorio.AtualizarAsync(matricula);

                return new ConfirmarPagamentoMatriculaResponse(true);
            }
            catch (Exception ex)
            {
                return new ConfirmarPagamentoMatriculaResponse(false, ex.Message);
            }
        }
    }
}
