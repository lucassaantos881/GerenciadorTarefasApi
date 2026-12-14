using GerenciadorTarefasCore.Models;

namespace GerenciadorTarefasApi.Repository
{
    public interface ITarefaRepository
    {
        //Repositorio específico para a entidade Tarefa.
        Task<IEnumerable<Tarefa>> ObterTarefaPorStatusPendenteAsync();
 
    }
}
