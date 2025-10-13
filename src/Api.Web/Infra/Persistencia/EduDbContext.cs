using BC.Conteudo;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Infra.Persistencia
{
    public class EduDbContext : DbContext
    {
        public EduDbContext(DbContextOptions<EduDbContext> options) : base(options) { }

        public DbSet<Curso> Cursos => Set<Curso>();
        public DbSet<Aula> Aulas => Set<Aula>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Curso>(b =>
            {
                b.ToTable("Cursos");
                b.HasKey(c => c.Id);

                b.Property(c => c.Nome).IsRequired().HasMaxLength(120);
                b.Property(c => c.Descricao).IsRequired().HasMaxLength(1000);
                b.Property(c => c.CargaHoraria).IsRequired();

                b.HasMany(c => c.Aulas)
                    .WithOne(a => a.Curso)
                    .HasForeignKey(a => a.CursoId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.OwnsOne(c => c.ConteudoProgramatico, cp =>
                {
                    cp.Property(c => c.DescricaoGeral)
                        .HasColumnName("ConteudoDescricaoGeral")
                        .HasMaxLength(1000);

                    cp.Ignore(c => c.TopicosConcatenados);
                });
            });

            modelBuilder.Entity<Aula>(b =>
            {
                b.ToTable("Aulas");
                b.HasKey(a => a.Id);
                b.Property(a => a.Titulo).IsRequired().HasMaxLength(200);
                b.Property(a => a.MaterialUrl).HasMaxLength(2048);
            });
        }
    }
}
