using System;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests.Domain
{
    public class CertificadoTests
    {
        [Fact]
        public void Deve_Criar_Certificado_Com_Codigo_Verificacao()
        {
            var alunoId = Guid.NewGuid();
            var matriculaId = Guid.NewGuid();
            var cursoNome = "Curso de Domain-Driven Design";

            var certificado = new Certificado(alunoId, matriculaId, cursoNome);

            certificado.Should().NotBeNull();
            certificado.AlunoId.Should().Be(alunoId);
            certificado.MatriculaId.Should().Be(matriculaId);
            certificado.CursoNome.Should().Be(cursoNome);
            certificado.CodigoVerificacao.Should().HaveLength(10);
            certificado.CodigoVerificacao.Should().MatchRegex("^[A-Z0-9]+$");
            certificado.DataEmissao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
    }
}
