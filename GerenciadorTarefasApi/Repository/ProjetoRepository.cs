using GerenciadorTarefasApi.Context;
using GerenciadorTarefasCore.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Repository
{
    public class ProjetoRepository : GerenciadorRepository<Projeto>, IProjetoRepository
    {
        private readonly GerenciadorContext _context;

        public ProjetoRepository(GerenciadorContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Projeto> ConcluirProjetoAsync(int id)
        {
            var projetoExistente = await _context.Projetos.Include(p => p.Tarefas).FirstOrDefaultAsync(p => p.ProjetoId == id);
            
            projetoExistente.FinalizarProjeto();
            _context.Update(projetoExistente);
            await _context.SaveChangesAsync();

            return projetoExistente;
        }

        public async Task<Projeto> ObterProjetoComTarefasAsync(int id)
        {
            var projeto = await _context.Projetos.Include(p => p.Tarefas).FirstOrDefaultAsync(p => p.ProjetoId == id);
            return projeto;
        }
    }
}
