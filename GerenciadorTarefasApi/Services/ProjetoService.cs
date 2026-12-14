using GerenciadorTarefasApi.Repository;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasCore.DTO_s.Mappings;
using GerenciadorTarefasApi.Pagination;

namespace GerenciadorTarefasApi.Services
{
    public class ProjetoService : IProjetoService
    {

        private readonly IGerenciadorRepository<Projeto> _projetoRepository;
        private readonly IProjetoRepository _projetoRepositoryEspecifico; 

        public ProjetoService(IGerenciadorRepository<Projeto> projetoRepository, IProjetoRepository projetoRepositoryEspecifico)
        {
            _projetoRepository = projetoRepository;
            _projetoRepositoryEspecifico = projetoRepositoryEspecifico;
        }

        public async Task<Projeto> AdicionarProjetoAsync(ProjetoDto projetoDto)
        {
   
                if (projetoDto == null)
                {
                    throw new ArgumentNullException("O projeto não pode ser nulo.");
                }

                var projeto = projetoDto.ToProjeto();

                await _projetoRepository.AdicionarAsync(projeto);
                return projeto;

        }

        public async Task<Projeto> AtualizarProjetoAsync(int id, ProjetoDto projetoDto)
        {

                if (id < 0)
                {
                    throw new ArgumentOutOfRangeException("O ID do projeto deve ser um valor positivo.");
                }

                var projetoExistente = await _projetoRepository.ObterPorIdAsync(id);

            
                if (projetoExistente == null)
                {
                        throw new KeyNotFoundException("Projeto não encontrado.");
                }

                projetoExistente.AtualizarProjeto(projetoDto);

                await _projetoRepository.AtualizarAsync(id, projetoExistente);
                return projetoExistente;
                

        }

        public async Task<Projeto> DeletarProjetoAsync(int id)
        {
         
                if (id < 0)
                {
                    throw new ArgumentOutOfRangeException("Id tem que ser um número positivo");
                }

                var projetoDeletado = await _projetoRepository.DeletarAsync(id);
                return projetoDeletado;


        }

        public async Task<Projeto> FinalizarProjeto(int id)
        {

            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("ID do projeto inválido.", nameof(id));
            }

            var projetoExistente = await _projetoRepositoryEspecifico.ObterProjetoComTarefasAsync(id);

            if(projetoExistente == null)
            {
                throw new KeyNotFoundException("Projeto não encontrado.");
            }

            var tarefasPendentes = projetoExistente.Tarefas?.Any(t => t.Status != StatusTarefa.Concluida);

            if (tarefasPendentes == true)
            {
                throw new InvalidOperationException("Não é possível finalizar o projeto, pois existem tarefas pendentes.");

            }

            return await _projetoRepositoryEspecifico.ConcluirProjetoAsync(id);

        }

        public async Task<Projeto> ObterProjetoPorIdAsync(int id) {


            if (id < 0)
            {
                throw new ArgumentOutOfRangeException("Id tem que ser um número positivo");
            }

            var projetoLocalizado = await _projetoRepository.ObterPorIdAsync(id);
            return projetoLocalizado;

        }

        public async Task<IEnumerable<Projeto>> ObterTodosProjetosAsync()
        {

           return await _projetoRepository.ObterTodosAsync();

           
        }

        public async Task<IEnumerable<Projeto>> ObterProjetosPaginadoAsync(GerenciadorParameter parameter)
        {

            // Chama o método da consulta e por meio dela é possível ordenar o objeto passando a chave primária do projeto,
            // assim retornando uma lista ordenada de forma crescente.
            return await _projetoRepository.ObterPaginadoAsync(parameter,
                consulta => consulta.OrderBy(p => p.ProjetoId));
            


        }



    }
}
