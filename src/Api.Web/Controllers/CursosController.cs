using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Api.Web.Infra.Persistencia;
using BC.Conteudo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Web.DTOs;

namespace Api.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CadastrarCursoHandler _handler;
        private readonly CadastrarAulaEmCursoHandler _handlerAula;
        private readonly EduDbContext _db;

        public CursosController(CadastrarCursoHandler handler, CadastrarAulaEmCursoHandler handlerAula, EduDbContext db)
        {
            _handler = handler;
            _handlerAula = handlerAula;
            _db = db;
        }

        [HttpPost]
        public async Task<ActionResult<CadastrarCursoResponse>> Post(
            [FromBody] CadastrarCursoRequest request,
            CancellationToken ct)
        {
            var resposta = await _handler.ExecutarAsync(request, ct);
            if (!resposta.Sucesso) return BadRequest(resposta);

            return Created($"api/cursos/{resposta.CursoId}", resposta);
        }

        [HttpPost("{cursoId:guid}/aulas")]
        public async Task<ActionResult<CadastrarAulaEmCursoResponse>> PostAula(
            Guid cursoId,
            [FromBody] CadastrarAulaEmCursoRequest body,
            CancellationToken ct)
        {
            var resp = await _handlerAula.ExecutarAsync(cursoId, body, ct);
            if (!resp.Sucesso) return BadRequest(resp);
            return Ok(resp);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CursoListaDto>>> Get(CancellationToken ct)
        {
            var cursos = await _db.Cursos
                .AsNoTracking()
                .Select(c => new CursoListaDto(c.Id, c.Nome, c.CargaHoraria))
                .ToListAsync(ct);

            return Ok(cursos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CursoDetalheDto>> GetPorId(Guid id, CancellationToken ct)
        {
            var curso = await _db.Cursos
                .Include(c => c.Aulas)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (curso is null) return NotFound();

            var dto = new CursoDetalheDto(
                curso.Id,
                curso.Nome,
                curso.Descricao,
                curso.CargaHoraria,
                curso.Aulas.Select(a => new AulaDto(a.Id, a.Titulo, a.MaterialUrl)).ToList()
            );

            return Ok(dto);
        }

        [HttpGet("{cursoId:guid}/aulas")]
        public async Task<ActionResult<IEnumerable<AulaDto>>> GetAulas(Guid cursoId, CancellationToken ct)
        {
            var curso = await _db.Cursos
                .Include(c => c.Aulas)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == cursoId, ct);

            if (curso is null)
                return NotFound();

            var aulas = curso.Aulas
                .Select(a => new AulaDto(a.Id, a.Titulo, a.MaterialUrl))
                .ToList();

            return Ok(aulas);
        }
    }
}
