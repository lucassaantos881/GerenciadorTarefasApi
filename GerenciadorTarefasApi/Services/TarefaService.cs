
using GerenciadorTarefasApi.Repository;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.Mappings;
using GerenciadorTarefasApi.Pagination;
using Microsoft.AspNetCore.Identity;

namespace GerenciadorTarefasApi.Services
{
    public class TarefaService : ITarefaService
    {

        private readonly IGerenciadorRepository<Tarefa> _tarefaRepository;
        private readonly ITarefaRepository _tarefaRepositoryEspecifico;

        private readonly IProjetoService _projetoServiceValidacao;
        private readonly UserManager<Usuario> _userManager;

        public TarefaService(IGerenciadorRepository<Tarefa> tarefaRepository, ITarefaRepository tarefaRepositoryEspecifico, IProjetoService projetoServiceValidacao, UserManager<Usuario> userManager)
        {
            _tarefaRepository = tarefaRepository;
            _tarefaRepositoryEspecifico = tarefaRepositoryEspecifico;
            _projetoServiceValidacao = projetoServiceValidacao;
            _userManager = userManager;
        }

        public async Task<Tarefa> AdicionarTarefaAsync(TarefaDto tarefaDto)
        {
            
                if (tarefaDto == null)
                {
                    throw new ArgumentNullException("A tarefa não pode ser nula.");
                }

                var usuarioExistente = await _userManager.FindByNameAsync(tarefaDto.NomeUsuario.ToString());

                if(usuarioExistente == null)
                {
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }

                var projetoExistente = await _projetoServiceValidacao.ObterProjetoPorIdAsync(tarefaDto.ProjetoId);

                if(tarefaDto.DataPrazo < projetoExistente.DataCriacao)
                {
                    throw new ArgumentException("A data do prazo da tarefa não pode ser anterior à data de criação do projeto.");
                }

                var tarefa = tarefaDto.ToTarefa(usuarioExistente.Id);
                var tarefaCriada = await _tarefaRepository.AdicionarAsync(tarefa);

                tarefaCriada.Usuario = usuarioExistente;
                return tarefaCriada;

            
        }

        public async Task<Tarefa> AtualizarTarefaAsync(int id, TarefaDto tarefaDto)
        {
                if (id <= 0)
                {
                    throw new ArgumentOutOfRangeException("O ID da tarefa deve ser um valor positivo.");
                }

                var tarefaExistente = await _tarefaRepository.ObterPorIdAsync(id);

                if(tarefaExistente == null)
                {
                    throw new KeyNotFoundException("Tarefa não encontrada.");
                }

                tarefaExistente.AtualizarTarefa(tarefaDto);

                await _tarefaRepository.AtualizarAsync(id, tarefaExistente);
                return tarefaExistente;

        }

        public async Task<Tarefa> DeletarTarefaAsync(int id)
        {
                if (id <= 0)
                {
                    throw new ArgumentOutOfRangeException("Id precisa ser um valor positivo");
                }

                var tarefaDeletada = await _tarefaRepository.DeletarAsync(id);
                return tarefaDeletada;
        }

        public async Task<Tarefa> IniciarTarefaAsync(int id, string nomeUsuario)
        {
            if (id <= 0)
                throw new ArgumentException("Valor inválido, ID precisa ser um valor válido para iniciar tarefa.");

            if (string.IsNullOrWhiteSpace(nomeUsuario))
                throw new KeyNotFoundException("Identificador do usuário inválido.");
            
            var usuario = await _userManager.FindByNameAsync(nomeUsuario);
            var tarefaExistente = await _tarefaRepository.ObterPorIdAsync(id);

            if (tarefaExistente == null)
            {
                throw new KeyNotFoundException("Tarefa não encontrada.");
            }

            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Usuário não designado para a tarefa");
            }

            return await _tarefaRepositoryEspecifico.IniciarTarefaAsync(id, usuario.Id);
        }

        public async Task<Tarefa> CancelarTarefaAsync(int id, string confirmacao)
        {

            if (id <= 0)
            {
                throw new ArgumentException("Valor inválido, ID precisa ser um valor válido para cancelar tarefa");
            }

            if (string.IsNullOrWhiteSpace(confirmacao))
            {
                throw new ArgumentException("Confirmação não pode ser nula!!");
            }
            else if (confirmacao.ToLower() == "sim")
            {
                confirmacao = confirmacao.ToUpper();

            }

            return await _tarefaRepositoryEspecifico.CancelarTarefaAsync(id, confirmacao);

        }

        public async Task<Tarefa> FinalizarTarefaAsync(int id, string confirmacao)
        {

               
                if (id < 0)
                {
                    throw new ArgumentOutOfRangeException("Id precisa ser um valor positivo");
                }

                if (string.IsNullOrWhiteSpace(confirmacao))
                {
                    throw new ArgumentNullException("Valor inválido, possível valor nulo!!!");

                }else if(confirmacao.ToLower() == "sim")
                {
                    confirmacao = confirmacao.ToUpper();
                   
                }
                var tarefaDeletada = await _tarefaRepositoryEspecifico.FinalizarTarefaAsync(id, confirmacao);
                return tarefaDeletada;
        }

        public async Task<IEnumerable<Tarefa>> ObterTodasTarefasAsync()
        {
            
            return await _tarefaRepository.ObterTodosAsync();

        }

        public async Task<IEnumerable<Tarefa>> ObterTarefasPaginadoAsync(GerenciadorParameter parameter)
        {
            return await _tarefaRepository.ObterPaginadoAsync(parameter,
                consulta => consulta.OrderBy(t => t.TarefaId));
        }

        public async Task<Tarefa> ObterTarefaPorIdAsync(int id)
        {
            if (id < 0)
            {
              throw new ArgumentOutOfRangeException("Id precisa ser um valor positivo");
            }

           return await _tarefaRepository.ObterPorIdAsync(id);

        }

        public async Task<IEnumerable<Tarefa>> ObterTarefaPorStatusPendenteAsync()
        {
          
            return await _tarefaRepositoryEspecifico.ObterTarefaPorStatusPendenteAsync();

        }

    }
}
