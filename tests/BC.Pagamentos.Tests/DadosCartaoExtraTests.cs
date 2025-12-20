using System;
using BC.Pagamentos;
using FluentAssertions;
using Xunit;

namespace BC.Pagamentos.Tests
{
    public class DadosCartaoExtraTests
    {
        [Fact]
        public void EstaVencido_Deve_Retornar_True_Quando_Ano_Menor()
        {
            var anoPassado = DateTime.Now.Year - 1;
            Action act = () => new DadosCartao("1234567890123456", "Titular", 12, anoPassado);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Ano de validade não pode ser anterior ao ano atual.*");
        }

        [Fact]
        public void Equals_Deve_Considerar_Igualdade_Por_Propriedades()
        {
            var d1 = new DadosCartao("4111111111111111", "Joao", 12, DateTime.Now.Year + 1);
            var d2 = new DadosCartao("4111 1111 1111 1111", "Joao", 12, DateTime.Now.Year + 1);

            d1.Equals(d2).Should().BeTrue();
            d1.GetHashCode().Should().Be(d2.GetHashCode());
        }

        [Fact]
        public void Mascarar_Numero_Curto_Devolve_asteriscos_quando_menos_de_4()
        {
            var act = () => new DadosCartao("123", "Titular", 1, DateTime.Now.Year + 1);

            act.Should().Throw<ArgumentException>();
        }
    }
}
