using BC.Conteudo;
using BC.Alunos;
using BC.Pagamentos.Events;
using Api.Web.Infra.Repositorios;
using Api.Web.Infra.Integration;
using BlocosDeConstrucao.DomainEvents;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Api.Web.Infra.Persistencia;
using Api.Web.Infra.Auth;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<EduDbContext>(opt =>
        opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite")));
}
else
{
    builder.Services.AddDbContext<EduDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));
}


builder.Services.AddScoped<ICursoRepositorio, CursoRepositorioEfCore>();
builder.Services.AddScoped<CadastrarCursoHandler>();
builder.Services.AddScoped<CadastrarAulaEmCursoHandler>();

// BC.Alunos
builder.Services.AddScoped<IAlunoRepositorio, AlunoRepositorioEfCore>();
builder.Services.AddScoped<IMatriculaRepositorio, MatriculaRepositorioEfCore>();
builder.Services.AddScoped<CriarAlunoHandler>();
builder.Services.AddScoped<MatricularAlunoHandler>();
builder.Services.AddScoped<GerarCertificadoHandler>();
builder.Services.AddScoped<ConfirmarPagamentoMatriculaHandler>();

// Domain Events
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
builder.Services.AddScoped<IDomainEventHandler<PagamentoAprovadoEvent>, PagamentoAprovadoHandler>();

builder.Services.AddScoped<JwtService>();


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Plataforma Educacional - API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando Bearer scheme. Exemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "ChaveSecretaSuperSegura123456789012";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "PlataformaEducacional";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "PlataformaEducacional";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

//SeederDev
if (app.Environment.IsDevelopment())
{
    await app.Services.SeedAsync();
}


app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
