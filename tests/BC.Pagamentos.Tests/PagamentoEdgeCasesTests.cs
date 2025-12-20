using System;
using BC.Pagamentos;
using FluentAssertions;
using Xunit;

namespace BC.Pagamentos.Tests
{
    public class PagamentoEdgeCasesTests
    {
        [Fact]
        public void Aprovar_Sem_Processar_Deve_Lancar_InvalidOperationException()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, DateTime.Now.Year + 1));

            Action act = () => pagamento.Aprovar();

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Apenas pagamentos em processamento podem ser aprovados.");
        }

        [Fact]
        public void Recusar_Sem_Motivo_Deve_Lancar_ArgumentException()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, DateTime.Now.Year + 1));
            pagamento.Processar();

            Action act = () => pagamento.Recusar("   ");

            act.Should().Throw<ArgumentException>()
                .WithMessage("Motivo da recusa é obrigatório.*");
        }

        [Fact]
        public void Cancelar_Deve_Lancar_Quando_Aprovado()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, DateTime.Now.Year + 1));
            pagamento.Processar();
            pagamento.Aprovar();

            Action act = () => pagamento.Cancelar();

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Pagamentos aprovados ou estornados não podem ser cancelados.");
        }

        [Fact]
        public void Estornar_Quando_Nao_Aprovado_Deve_Lancar()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, DateTime.Now.Year + 1));

            Action act = () => pagamento.Estornar();

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Apenas pagamentos aprovados podem ser estornados.");
        }
    }
}
