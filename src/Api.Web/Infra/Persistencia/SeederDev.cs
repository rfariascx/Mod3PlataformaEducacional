using System.Linq;
using System.Threading.Tasks;
using BC.Conteudo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Web.Infra.Persistencia
{
    public static class SeederDev
    {
        public static async Task SeedAsync(this IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EduDbContext>();
            
            await db.Database.MigrateAsync();

            if (await db.Cursos.AnyAsync())
                return;

            var curso1 = new Curso(
                "Curso .NET",
                "Fundamentos do .NET",
                20,
                new ConteudoProgramatico(
                    "Conteúdo do curso: Curso .NET",
                    new[] { "Introdução", "C#", "Entity Framework", "ASP.NET Core" }
                )
            );

            var curso2 = new Curso(
                "Curso Blazor do Zero ao Avançado",
                "Aprender Blazor",
                80,
                new ConteudoProgramatico(
                    "Conteúdo do curso: Curso Blazor do Zero ao Avançado",
                    new[] { "Introdução", "Componentes", "Data Binding", "Autenticação", "Publicação" }
                )
            );

            db.Cursos.AddRange(curso1, curso2);
            await db.SaveChangesAsync();
        }
    }
}
