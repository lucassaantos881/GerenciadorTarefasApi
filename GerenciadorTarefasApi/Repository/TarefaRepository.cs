using GerenciadorTarefasApi.Context;
using GerenciadorTarefasCore.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Repository
{

    public class TarefaRepository : GerenciadorRepository<Tarefa>, ITarefaRepository
    {

        private readonly GerenciadorContext _context;

        public TarefaRepository(GerenciadorContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tarefa>> ObterTarefaPorStatusPendenteAsync()
        {
            return await _context.Tarefas.Where(t => t.Status == StatusTarefa.Pendente).ToListAsync();
        }
    }
}
