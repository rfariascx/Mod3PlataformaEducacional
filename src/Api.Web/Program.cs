using BC.Conteudo;
using Api.Web.Infra.Repositorios;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Api.Web.Infra.Persistencia;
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


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Plataforma Educacional - API", Version = "v1" });
});

// Auth (esqueleto)
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
   // .AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();

//SeederDev
if (app.Environment.IsDevelopment())
{
    await app.Services.SeedAsync();
}


app.UseSwagger();
app.UseSwaggerUI();

//app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
