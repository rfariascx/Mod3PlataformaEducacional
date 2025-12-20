using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BC.Pagamentos;
using BC.Pagamentos.Events;
using BlocosDeConstrucao.DomainEvents;
using FluentAssertions;
using Xunit;

namespace BC.Pagamentos.Tests
{
    public class ProcessarPagamentoHandlerTests
    {
        [Fact]
        public async Task Handle_Deve_Aprovar_Pagamento_Quando_Dados_Cartao_Validos_E_Valor_Menor_1000()
        {
            // Arrange
            var matriculaId = Guid.NewGuid();
            var repo = new InMemoryPagamentoRepositorio();
            var dispatcher = new FakeEventDispatcher();
            var handler = new ProcessarPagamentoHandler(repo, dispatcher);

            var request = new ProcessarPagamentoRequest(matriculaId, 500m, "4111111111111111", "JOAO", 12, DateTime.Now.Year + 1);

            // Act
            var response = await handler.Handle(request);

            // Assert
            response.Status.Should().Be(StatusPagamento.Aprovado);
            response.Sucesso.Should().BeTrue();
            repo.LastAdded.Should().NotBeNull();
            repo.LastAdded!.Status.Should().Be(StatusPagamento.Aprovado);
            dispatcher.DispatchedEvents.Count.Should().Be(1);
            dispatcher.DispatchedEvents[0].Should().BeOfType<PagamentoAprovadoEvent>();
            var evento = (PagamentoAprovadoEvent)dispatcher.DispatchedEvents[0];
            evento.MatriculaId.Should().Be(matriculaId);
            evento.Valor.Should().Be(500m);
        }

        [Fact]
        public async Task Handle_Deve_Recusar_Pagamento_Quando_Valor_Acima_Do_Limite()
        {
            // Arrange
            var matriculaId = Guid.NewGuid();
            var repo = new InMemoryPagamentoRepositorio();
            var dispatcher = new FakeEventDispatcher();
            var handler = new ProcessarPagamentoHandler(repo, dispatcher);

            var request = new ProcessarPagamentoRequest(matriculaId, 1500m, "4111111111111111", "JOAO", 12, DateTime.Now.Year + 1);

            // Act
            var response = await handler.Handle(request);

            // Assert
            response.Status.Should().Be(StatusPagamento.Recusado);
            response.Sucesso.Should().BeTrue();
            repo.LastAdded.Should().NotBeNull();
            repo.LastAdded!.Status.Should().Be(StatusPagamento.Recusado);
            repo.LastAdded.MotivoRecusa.Should().Be("Valor acima do limite aprovado automaticamente.");
            dispatcher.DispatchedEvents.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_Deve_Retornar_Erro_Quando_Dados_Cartao_Invalidos()
        {
            // Arrange
            var matriculaId = Guid.NewGuid();
            var repo = new InMemoryPagamentoRepositorio();
            var dispatcher = new FakeEventDispatcher();
            var handler = new ProcessarPagamentoHandler(repo, dispatcher);

            // Número de cartão inválido => DadosCartao lança ArgumentException
            var request = new ProcessarPagamentoRequest(matriculaId, 100m, "invalid-card", "JOAO", 12, DateTime.Now.Year + 1);

            // Act
            var response = await handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.Status.Should().Be(StatusPagamento.Pendente);
            response.Erro.Should().Contain("Número do cartão inválido");
            repo.LastAdded.Should().BeNull();
            dispatcher.DispatchedEvents.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_Deve_Retornar_Aprovado_Quando_Ja_Existe_Pagamento_Aprovado()
        {
            // Arrange
            var matriculaId = Guid.NewGuid();
            var repo = new InMemoryPagamentoRepositorio();
            var dispatcher = new FakeEventDispatcher();
            var handler = new ProcessarPagamentoHandler(repo, dispatcher);

            // preparar pagamento já aprovado
            var existente = new Pagamento(matriculaId, 100m, new DadosCartao("4111111111111111", "JOAO", 12, DateTime.Now.Year + 1));
            existente.Processar();
            existente.Aprovar();
            repo.OnObterPorMatriculaAsync = _ => Task.FromResult<Pagamento?>(existente);

            var request = new ProcessarPagamentoRequest(matriculaId, 100m, "4111111111111111", "JOAO", 12, DateTime.Now.Year + 1);

            // Act
            var response = await handler.Handle(request);

            // Assert
            response.Status.Should().Be(StatusPagamento.Aprovado);
            response.Erro.Should().Contain("Matrícula já possui pagamento aprovado");
            repo.LastAdded.Should().BeNull();
            dispatcher.DispatchedEvents.Should().BeEmpty();
        }

        // --- Test helpers (stubs) ---
        private class InMemoryPagamentoRepositorio : IPagamentoRepositorio
        {
            public Pagamento? LastAdded { get; private set; }
            public Func<Guid, Task<Pagamento?>>? OnObterPorMatriculaAsync { get; set; }

            public Task AdicionarAsync(Pagamento pagamento)
            {
                LastAdded = pagamento;
                return Task.CompletedTask;
            }

            public Task AtualizarAsync(Pagamento pagamento)
            {
                LastAdded = pagamento;
                return Task.CompletedTask;
            }

            public Task<Pagamento?> ObterPorIdAsync(Guid id) => Task.FromResult<Pagamento?>(null);

            public Task<Pagamento?> ObterPorMatriculaAsync(Guid matriculaId)
            {
                if (OnObterPorMatriculaAsync != null)
                    return OnObterPorMatriculaAsync(matriculaId);

                return Task.FromResult<Pagamento?>(null);
            }
        }

        private class FakeEventDispatcher : IDomainEventDispatcher
        {
            public List<object> DispatchedEvents { get; } = new();

            public Task Dispatch<TEvent>(TEvent domainEvent) where TEvent : BlocosDeConstrucao.DomainEvents.IDomainEvent
            {
                DispatchedEvents.Add(domainEvent!);
                return Task.CompletedTask;
            }
        }
    }
}
