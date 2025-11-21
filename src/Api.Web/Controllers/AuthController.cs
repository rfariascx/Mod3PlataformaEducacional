using Api.Web.DTOs;
using Api.Web.Infra.Auth;
using Api.Web.Infra.Persistencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly EduDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(EduDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult<RegistrarUsuarioResponse>> Registrar([FromBody] RegistrarUsuarioRequest request)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new RegistrarUsuarioResponse(Guid.Empty, request.Email, "Email já cadastrado."));

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome,
                Email = request.Email,
                SenhaHash = senhaHash,
                Role = request.Role == "Administrador" ? "Administrador" : "Aluno"
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new RegistrarUsuarioResponse(usuario.Id, usuario.Email));
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
                return Unauthorized(new { erro = "Email ou senha inválidos." });

            var token = _jwtService.GerarToken(usuario.Email, usuario.Nome, usuario.Role);

            return Ok(new LoginResponse(token, usuario.Email, usuario.Nome, usuario.Role));
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok(new { mensagem = "Você é um administrador!" });
        }
    }
}
