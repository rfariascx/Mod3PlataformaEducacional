using BC.Conteudo;
using BC.Alunos;
using Api.Web.Infra.Auth;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Infra.Persistencia
{
    public class EduDbContext : DbContext
    {
        public EduDbContext(DbContextOptions<EduDbContext> options) : base(options) { }

        public DbSet<Curso> Cursos => Set<Curso>();
        public DbSet<Aula> Aulas => Set<Aula>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Aluno> Alunos => Set<Aluno>();
        public DbSet<Matricula> Matriculas => Set<Matricula>();
        public DbSet<Certificado> Certificados => Set<Certificado>();
        public DbSet<HistoricoAprendizado> HistoricosAprendizado => Set<HistoricoAprendizado>();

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

            modelBuilder.Entity<Usuario>(b =>
            {
                b.ToTable("Usuarios");
                b.HasKey(u => u.Id);
                b.Property(u => u.Nome).IsRequired().HasMaxLength(200);
                b.Property(u => u.Email).IsRequired().HasMaxLength(200);
                b.HasIndex(u => u.Email).IsUnique();
                b.Property(u => u.SenhaHash).IsRequired();
                b.Property(u => u.Role).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Aluno>(b =>
            {
                b.ToTable("Alunos");
                b.HasKey(a => a.Id);
                b.Property(a => a.Nome).IsRequired().HasMaxLength(200);
                b.Property(a => a.Email).IsRequired().HasMaxLength(200);
                b.HasIndex(a => a.Email).IsUnique();

                b.HasMany(a => a.Matriculas)
                    .WithOne()
                    .HasForeignKey(m => m.AlunoId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasMany(a => a.Certificados)
                    .WithOne()
                    .HasForeignKey(c => c.AlunoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Matricula>(b =>
            {
                b.ToTable("Matriculas");
                b.HasKey(m => m.Id);
                b.Property(m => m.AlunoId).IsRequired();
                b.Property(m => m.CursoId).IsRequired();
                b.Property(m => m.DataMatricula).IsRequired();
                b.Property(m => m.Status).IsRequired();
            });

            modelBuilder.Entity<Certificado>(b =>
            {
                b.ToTable("Certificados");
                b.HasKey(c => c.Id);
                b.Property(c => c.AlunoId).IsRequired();
                b.Property(c => c.MatriculaId).IsRequired();
                b.Property(c => c.CursoNome).IsRequired().HasMaxLength(200);
                b.Property(c => c.DataEmissao).IsRequired();
                b.Property(c => c.CodigoVerificacao).IsRequired().HasMaxLength(10);
                b.HasIndex(c => c.CodigoVerificacao).IsUnique();
            });

            modelBuilder.Entity<HistoricoAprendizado>(b =>
            {
                b.ToTable("HistoricosAprendizado");
                b.HasKey(h => h.Id);
                b.Property(h => h.MatriculaId).IsRequired();
                b.Property(h => h.AulaId).IsRequired();
                b.Property(h => h.DataConclusao).IsRequired();
                b.Property(h => h.TempoEmMinutos).IsRequired();
            });
        }
    }
}
