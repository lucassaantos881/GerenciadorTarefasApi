using GerenciadorTarefasApi.Repository;
using GerenciadorTarefasApi.Services;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasCore.DTO_s;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ApiGerenciadorTarefasUnitTests.UnitTests
{
    public class TarefasServicesTests
    {
        private readonly Mock<IGerenciadorRepository<Tarefa>> _mockTarefaRepo;
        private readonly Mock<ITarefaRepository> _mockTarefaRepoEspecifico;
        private readonly Mock<IProjetoService> _mockProjetoService;
        private readonly Mock<UserManager<Usuario>> _mockUserManager;
        private readonly TarefaService _service;


        public TarefasServicesTests()
        {
            _mockTarefaRepo = new Mock<IGerenciadorRepository<Tarefa>>();
            _mockTarefaRepoEspecifico = new Mock<ITarefaRepository>();
            _mockProjetoService = new Mock<IProjetoService>();

            var mockUserStore = new Mock<IUserStore<Usuario>>();
            _mockUserManager = new Mock<UserManager<Usuario>>(
                mockUserStore.Object, null, null, null, null, null, null, null, null);

            _service = new TarefaService(
                _mockTarefaRepo.Object,
                _mockTarefaRepoEspecifico.Object,
                _mockProjetoService.Object,
                _mockUserManager.Object);
        }

        [Fact]
        public async Task CriarTarefaAsync_UsuarioNaoExiste()
        {
            //ARRANGE (Preparar Cenário)

            var tarefaFake = new TarefaDto()
            {
                Titulo = "Teste",
                Descricao = "Teste",
                DataPrazo = DateTime.UtcNow,
                ProjetoId = 2,
                NomeUsuario = "Lugano"
            };

            //Configura para o "duble" devolver null ao validar o usuário
            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                //Avisa ao compilador que quando chamado o FindByName, é para retornar um nulo do tipo Usuario
                .ReturnsAsync((Usuario?)null);

            //ACT & ASSERT
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.AdicionarTarefaAsync(tarefaFake));


            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AdicionarAsync(It.IsAny<Tarefa>()),
                Times.Never);
                
        }

        [Fact]
        public async Task CriarTarefaAsync_DataPrazoAnteriorDataCriacaoProjeto()
        {
            var tarefaFake = new TarefaDto()
            {
                Titulo = "Teste",
                Descricao = "Teste",
                DataPrazo = DateTime.UtcNow,
                ProjetoId = 2,
                NomeUsuario = "Lugano"
            };

            var projetoFake = new Projeto(){
                ProjetoId = 2,
                Nome = "Teste",
                DataCriacao = DateTime.UtcNow.AddDays(5)
            };

            var usuarioExiste = new Usuario()
            {
                Id = "user-1",
                Nome = "Lugano"
            };

            //Simula usuário existente
            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            //Configura para o "duble" devolver o projeto
            _mockProjetoService
                .Setup(p => p.ObterProjetoPorIdAsync(2))
                .ReturnsAsync(projetoFake);

            //ACT & ASSERT
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.AdicionarTarefaAsync(tarefaFake));


            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AdicionarAsync(It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task CriarTarefa_Sucesso()
        {
            var tarefaFake = new TarefaDto()
            {
                Titulo = "Teste",
                Descricao = "Teste",
                DataPrazo = DateTime.UtcNow.AddMinutes(10),
                ProjetoId = 2,
                NomeUsuario = "Lugano"
            };

            var projetoFake = new Projeto()
            {
                ProjetoId = 2,
                Nome = "Teste",
                DataCriacao = DateTime.UtcNow
            };

            var usuarioExiste = new Usuario()
            {
                Id = "user-1",
                Nome = "Lugano"
            };

            //Simula usuário existente
            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            //Configura para o "duble" devolver o projeto
            _mockProjetoService
                .Setup(p => p.ObterProjetoPorIdAsync(2))
                .ReturnsAsync(projetoFake);

            //Ensina o Mock do Repositório a toda vez que mandarem adicionar a tarefa, retornar ela mesma
            _mockTarefaRepo
                .Setup(t => t.AdicionarAsync(It.IsAny<Tarefa>()))
                .ReturnsAsync((Tarefa tf) => tf);

            //Act -> Executa o método real do Service
            var resultado = await _service.AdicionarTarefaAsync(tarefaFake);
            
            //Assert -> Garante que o resultado não veio nulo
            Assert.NotNull(resultado);


            //Valida se salvou no repositório
            _mockTarefaRepo.Verify(
                r => r.AdicionarAsync(It.IsAny<Tarefa>()),
                Times.Once);

            Assert.Equal(tarefaFake.Titulo, resultado.Titulo);
            Assert.Equal(usuarioExiste.Id, resultado.UsuarioId);
            Assert.Equal(projetoFake.ProjetoId, resultado.ProjetoId);
        }

        [Fact]
        public async Task IniciarTarefaAsync_TarefaNaoEncontrada()
        {
            //Ensina o Mock a devolver essa O.S quando procurarem o ID 10
            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(2))
                //Avisa ao compilador que quando chamado o ObterPorId, é para retornar um nulo do tipo Tarefa
                .ReturnsAsync((Tarefa?) null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.IniciarTarefaAsync(2, "func-1"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task IniciarTarefaAsync_UsuarioInvalido()
        {
            var tarefaFake = new Tarefa() { TarefaId = 2, UsuarioId = "func-1" };

            _mockTarefaRepo
               .Setup(t => t.ObterPorIdAsync(2))
               .ReturnsAsync(tarefaFake);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.IniciarTarefaAsync(2, "teste"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task IniciarTarefaAsync_StatusInvalido()
        {
            var tarefaFake = new Tarefa() { TarefaId = 1, Status = StatusTarefa.Cancelada, UsuarioId = "user-1"};

            var usuarioExiste = new Usuario() { Id = "user-1",Nome = "Lugano" };

            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(1))
                .ReturnsAsync(tarefaFake);

            

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.IniciarTarefaAsync(1, "Lugano"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(1, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task IniciarTarefaAsync_Sucesso()
        {
            var tarefaFake = new Tarefa() { TarefaId = 1, Status = StatusTarefa.Pendente, UsuarioId = "user-1" };

            var usuarioExiste = new Usuario() { Id = "user-1", Nome = "Lugano" };

            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(1))
                .ReturnsAsync(tarefaFake);

            var resultado = await _service.IniciarTarefaAsync(1, "Lugano");

            Assert.NotNull(resultado);

            //Valida se salvou no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(1, It.IsAny<Tarefa>()),
                Times.Once);
        }

        [Fact]
        public async Task CancelarTarefaAsync_TarefaNaoEncontrada()
        {
            //Ensina o Mock a devolver essa O.S quando procurarem o ID 10
            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(2))
                //Avisa ao compilador que quando chamado o ObterPorId, é para retornar um nulo do tipo Tarefa
                .ReturnsAsync((Tarefa?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CancelarTarefaAsync(2));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task CancelarTarefaAsync_StatusInvalido()
        {
            var tarefaFake = new Tarefa() { TarefaId = 1, Status = StatusTarefa.Concluida};

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(1))
                .ReturnsAsync(tarefaFake);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CancelarTarefaAsync(1));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(1, It.IsAny<Tarefa>()),
                Times.Never);

        }

        [Fact]
        public async Task CancelarTarefaAsync_Sucesso()
        {
            var tarefaFake = new Tarefa() { TarefaId = 1, Status = StatusTarefa.Pendente, UsuarioId = "user-1" };

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(1))
                .ReturnsAsync(tarefaFake);

            var resultado = await _service.CancelarTarefaAsync(1);

            Assert.NotNull(resultado);
            Assert.Equal(StatusTarefa.Cancelada, resultado.Status);

            //Valida se salvou no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(1, It.IsAny<Tarefa>()),
                Times.Once);

            
        }

        [Fact]
        public async Task FinalizarTarefa_UsuarioInvalido()
        {
            var tarefaFake = new Tarefa() { TarefaId = 2, UsuarioId = "func-1" };

            _mockTarefaRepo
               .Setup(t => t.ObterPorIdAsync(2))
               .ReturnsAsync(tarefaFake);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.FinalizarTarefaAsync(2, "teste"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task FinalizarTarefa_StatusInvalido()
        {
            var tarefaFake = new Tarefa() { TarefaId = 1, Status = StatusTarefa.Cancelada, UsuarioId = "user-1" };

            var usuarioExiste = new Usuario() { Id = "user-1", Nome = "Lugano" };

            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(1))
                .ReturnsAsync(tarefaFake);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.FinalizarTarefaAsync(1, "Lugano"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(1, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task FinalizarTarefa_TarefaNaoEncontrada()
        {
            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(2))
                //Avisa ao compilador que quando chamado o ObterPorId, é para retornar um nulo do tipo Tarefa
                .ReturnsAsync((Tarefa?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.FinalizarTarefaAsync(2, "teste"));

            //Garante que não salvou nada no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Never);
        }

        [Fact]
        public async Task FinalizarTarefa_Sucesso()
        {
            var tarefaFake = new Tarefa() { TarefaId = 2, Status = StatusTarefa.Em_Andamento, UsuarioId = "user-1" };

            var usuarioExiste = new Usuario() { Id = "user-1", Nome = "Lugano" };

            _mockUserManager
                .Setup(u => u.FindByNameAsync("Lugano"))
                .ReturnsAsync(usuarioExiste);

            _mockTarefaRepo
                .Setup(t => t.ObterPorIdAsync(2))
                .ReturnsAsync(tarefaFake);

            var resultado = await _service.FinalizarTarefaAsync(2, "Lugano");

            Assert.NotNull(resultado);
            Assert.Equal(StatusTarefa.Concluida, resultado.Status);

            //Valida se salvou no repositório
            _mockTarefaRepo.Verify(
                r => r.AtualizarAsync(2, It.IsAny<Tarefa>()),
                Times.Once);
        }


    }
}
