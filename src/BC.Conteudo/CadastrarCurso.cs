using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;

namespace BC.Conteudo
{

        public record CadastrarCursoRequest(
            [Required(ErrorMessage = "O nome do curso é obrigatório.")] string Nome,
            [Required(ErrorMessage = "A descrição é obrigatória.")] string Descricao,
            [Range(1, int.MaxValue, ErrorMessage = "A carga horária deve ser maior que zero.")]
            int CargaHoraria
        );
        public record CadastrarCursoResponse(bool Sucesso, Guid CursoId, string? Erro = null)

        {
            public static CadastrarCursoResponse OK(Guid id) => new(true, id);
            public static CadastrarCursoResponse Falha(string erro) => new(false, Guid.Empty, erro);
        }
        
        public class CadastrarCursoHandler
        {
            private readonly ICursoRepositorio _cursoRepositorio;

            public CadastrarCursoHandler(ICursoRepositorio cursoRepositorio)
            {
                _cursoRepositorio = cursoRepositorio;
            }

            public async Task<CadastrarCursoResponse> ExecutarAsync(CadastrarCursoRequest request, CancellationToken ct = default)
            {
                try
                {
                    var curso = new Curso(request.Nome, request.Descricao, request.CargaHoraria);
                    await _cursoRepositorio.AdicionarAsync(curso, ct);
                    return CadastrarCursoResponse.OK(curso.Id);
                }
                catch (ArgumentNullException ex)
                {
                    return CadastrarCursoResponse.Falha(ex.Message);
                }
                catch (ArgumentException ex)
                {
                    return CadastrarCursoResponse.Falha(ex.Message);
                }
            }
        }
        
    
}