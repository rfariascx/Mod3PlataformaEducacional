using System;
using BC.Pagamentos;
using FluentAssertions;
using Xunit;

namespace BC.Pagamentos.Tests
{
    public class DadosCartaoTests
    {
        [Fact]
        public void Deve_Criar_Dados_Cartao_Valido()
        {
            var dados = new DadosCartao("1234 5678 9012 3456", "João Silva", 12, 2025);

            dados.Should().NotBeNull();
            dados.NumeroMascarado.Should().Be("**** **** **** 3456");
            dados.NomeTitular.Should().Be("JOÃO SILVA");
            dados.MesValidade.Should().Be(12);
            dados.AnoValidade.Should().Be(2025);
        }

        [Fact]
        public void Nao_Deve_Aceitar_Cartao_Com_Numero_Invalido()
        {
            var act = () => new DadosCartao("123", "João Silva", 12, 2025);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Número do cartão inválido.*");
        }

        [Fact]
        public void Nao_Deve_Aceitar_Mes_Invalido()
        {
            var act = () => new DadosCartao("1234567890123456", "João Silva", 13, 2025);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Mês de validade deve estar entre 1 e 12.*");
        }

        [Fact]
        public void Nao_Deve_Criar_Cartao_Com_Ano_Passado()
        {
            var act = () => new DadosCartao("1234567890123456", "João Silva", 12, 2020);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Ano de validade não pode ser anterior ao ano atual.*");
        }
    }
}
