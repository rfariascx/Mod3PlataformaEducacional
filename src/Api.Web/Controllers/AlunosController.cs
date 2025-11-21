using BC.Alunos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private readonly CriarAlunoHandler _criarAlunoHandler;
        private readonly MatricularAlunoHandler _matricularAlunoHandler;
        private readonly GerarCertificadoHandler _gerarCertificadoHandler;
        private readonly ConfirmarPagamentoMatriculaHandler _confirmarPagamentoHandler;
        private readonly IAlunoRepositorio _alunoRepositorio;
        private readonly IMatriculaRepositorio _matriculaRepositorio;

        public AlunosController(
            CriarAlunoHandler criarAlunoHandler,
            MatricularAlunoHandler matricularAlunoHandler,
            GerarCertificadoHandler gerarCertificadoHandler,
            ConfirmarPagamentoMatriculaHandler confirmarPagamentoHandler,
            IAlunoRepositorio alunoRepositorio,
            IMatriculaRepositorio matriculaRepositorio)
        {
            _criarAlunoHandler = criarAlunoHandler;
            _matricularAlunoHandler = matricularAlunoHandler;
            _gerarCertificadoHandler = gerarCertificadoHandler;
            _confirmarPagamentoHandler = confirmarPagamentoHandler;
            _alunoRepositorio = alunoRepositorio;
            _matriculaRepositorio = matriculaRepositorio;
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<CriarAlunoResponse>> CriarAluno([FromBody] CriarAlunoRequest request)
        {
            var response = await _criarAlunoHandler.Handle(request);
            
            if (!response.Sucesso)
                return BadRequest(response);

            return CreatedAtAction(nameof(ObterAluno), new { id = response.AlunoId }, response);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult> ObterAluno(Guid id)
        {
            var aluno = await _alunoRepositorio.ObterPorIdAsync(id);
            
            if (aluno == null)
                return NotFound(new { erro = "Aluno não encontrado." });

            return Ok(new 
            { 
                id = aluno.Id, 
                nome = aluno.Nome, 
                email = aluno.Email,
                matriculas = aluno.Matriculas.Select(m => new 
                { 
                    id = m.Id, 
                    cursoId = m.CursoId, 
                    dataMatricula = m.DataMatricula,
                    status = m.Status.ToString()
                }),
                certificados = aluno.Certificados.Select(c => new 
                { 
                    id = c.Id, 
                    cursoNome = c.CursoNome, 
                    dataEmissao = c.DataEmissao,
                    codigoVerificacao = c.CodigoVerificacao
                })
            });
        }

        [HttpPost("{alunoId}/matriculas")]
        [Authorize]
        public async Task<ActionResult<MatricularAlunoResponse>> MatricularAluno(Guid alunoId, [FromBody] MatricularAlunoDto dto)
        {
            var request = new MatricularAlunoRequest(alunoId, dto.CursoId);
            var response = await _matricularAlunoHandler.Handle(request);
            
            if (!response.Sucesso)
                return BadRequest(response);

            return CreatedAtAction(nameof(ObterMatricula), new { id = response.MatriculaId }, response);
        }

        [HttpGet("matriculas/{id}")]
        [Authorize]
        public async Task<ActionResult> ObterMatricula(Guid id)
        {
            var matricula = await _matriculaRepositorio.ObterPorIdAsync(id);
            
            if (matricula == null)
                return NotFound(new { erro = "Matrícula não encontrada." });

            return Ok(new 
            { 
                id = matricula.Id, 
                alunoId = matricula.AlunoId,
                cursoId = matricula.CursoId,
                dataMatricula = matricula.DataMatricula,
                status = matricula.Status.ToString()
            });
        }

        [HttpPost("matriculas/{matriculaId}/confirmar-pagamento")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> ConfirmarPagamento(Guid matriculaId)
        {
            var request = new ConfirmarPagamentoMatriculaRequest(matriculaId);
            var response = await _confirmarPagamentoHandler.Handle(request);
            
            if (!response.Sucesso)
                return BadRequest(response);

            return Ok(new { mensagem = "Pagamento confirmado com sucesso." });
        }

        [HttpPost("{alunoId}/certificados")]
        [Authorize]
        public async Task<ActionResult<GerarCertificadoResponse>> GerarCertificado(Guid alunoId, [FromBody] GerarCertificadoDto dto)
        {
            var request = new GerarCertificadoRequest(alunoId, dto.MatriculaId, dto.CursoNome);
            var response = await _gerarCertificadoHandler.Handle(request);
            
            if (!response.Sucesso)
                return BadRequest(response);

            return Ok(response);
        }
    }

    public record MatricularAlunoDto(Guid CursoId);
    public record GerarCertificadoDto(Guid MatriculaId, string CursoNome);
}
