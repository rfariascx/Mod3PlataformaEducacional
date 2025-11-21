using System;
using BC.Pagamentos;
using FluentAssertions;
using Xunit;

namespace BC.Pagamentos.Tests
{
    public class PagamentoTests
    {
        [Fact]
        public void Deve_Criar_Pagamento_Com_Status_Pendente()
        {
            var matriculaId = Guid.NewGuid();
            var dadosCartao = new DadosCartao("1234567890123456", "JOAO SILVA", 12, 2025);

            var pagamento = new Pagamento(matriculaId, 500m, dadosCartao);

            pagamento.Should().NotBeNull();
            pagamento.Status.Should().Be(StatusPagamento.Pendente);
            pagamento.MatriculaId.Should().Be(matriculaId);
            pagamento.Valor.Should().Be(500m);
        }

        [Fact]
        public void Nao_Deve_Criar_Pagamento_Com_Valor_Zero()
        {
            var matriculaId = Guid.NewGuid();
            var dadosCartao = new DadosCartao("1234567890123456", "JOAO SILVA", 12, 2025);

            var act = () => new Pagamento(matriculaId, 0, dadosCartao);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Valor do pagamento deve ser maior que zero.*");
        }

        [Fact]
        public void Deve_Processar_Pagamento_Pendente()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, 2025));

            pagamento.Processar();

            pagamento.Status.Should().Be(StatusPagamento.Processando);
        }

        [Fact]
        public void Deve_Aprovar_Pagamento_Em_Processamento()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, 2025));
            pagamento.Processar();

            pagamento.Aprovar();

            pagamento.Status.Should().Be(StatusPagamento.Aprovado);
            pagamento.DataProcessamento.Should().NotBeNull();
        }

        [Fact]
        public void Deve_Recusar_Pagamento_Com_Motivo()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, 2025));
            pagamento.Processar();

            pagamento.Recusar("Saldo insuficiente");

            pagamento.Status.Should().Be(StatusPagamento.Recusado);
            pagamento.MotivoRecusa.Should().Be("Saldo insuficiente");
        }

        [Fact]
        public void Deve_Estornar_Pagamento_Aprovado()
        {
            var pagamento = new Pagamento(Guid.NewGuid(), 100m, new DadosCartao("1234567890123456", "JOAO", 12, 2025));
            pagamento.Processar();
            pagamento.Aprovar();

            pagamento.Estornar();

            pagamento.Status.Should().Be(StatusPagamento.Estornado);
        }
    }
}
