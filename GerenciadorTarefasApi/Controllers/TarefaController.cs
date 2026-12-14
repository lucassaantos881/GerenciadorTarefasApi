using GerenciadorTarefasApi.Pagination;
using GerenciadorTarefasApi.Services;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarefaController : ControllerBase
    {

        private readonly ITarefaService _tarefaService;

        public TarefaController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task <ActionResult> AdicionarTarefa([FromBody] TarefaDto tarefaDto)
        {
            if (tarefaDto == null)
            {
                return BadRequest("A tarefa não pode ser nula.");
            }

            var tarefaCriada = await _tarefaService.AdicionarTarefaAsync(tarefaDto);
            return CreatedAtAction(nameof(AdicionarTarefa), new { id = tarefaCriada.TarefaId }, tarefaCriada);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut ("atualizar-tarefa/{id}")]
        public async Task <ActionResult> AtualizarTarefa(int id, TarefaDto tarefaDto)
        {
            if (tarefaDto == null)
            {
                return BadRequest("A tarefa não pode ser nula");
            }

            await _tarefaService.AtualizarTarefaAsync(id, tarefaDto);
            return NoContent();
        }

        [Authorize(Roles = "User")]
        [HttpPut("iniciar-tarefa/{id}")]
        public async Task<ActionResult> IniciarTarefa(int id)
        {

            var nomeUsuario = User.Identity?.Name; //Valida o nome do usuário logado para iniciar a tarefa.

            if(nomeUsuario == null)
            {
                return Unauthorized("Não foi possível iniciar tarefa.");
            }

            await _tarefaService.IniciarTarefaAsync(id, nomeUsuario);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("cancelar-tarefa/{id}")]
        public async Task<ActionResult> CancelarTarefa(int id)
        {
            
            await _tarefaService.CancelarTarefaAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "User")]
        [HttpPut ("finalizar-tarefa/{id}")]
        public async Task <ActionResult> FinalizarTarefa(int id)
        {
           if(id <= 0)
            {
                return BadRequest("ID inválido.");
            }

            var nomeUsuario = User.Identity?.Name;
            await _tarefaService.FinalizarTarefaAsync(id, nomeUsuario);

            return NoContent();

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("excluir-tarefa/{id}")]
        public async Task <ActionResult> ExcluirTarefa(int id)
        {
           
            await _tarefaService.DeletarTarefaAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("paginacao")]
        public async Task<ActionResult<IEnumerable<Tarefa>>> GetTarefasPaginado([FromQuery] GerenciadorParameter parameter)
        {
            var tarefas = await _tarefaService.ObterTarefasPaginadoAsync(parameter);

            if (tarefas == null)
            {
                return NotFound("Tarefas não encontradas");
            }

            return Ok(tarefas);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefa>>> GetTodosProjetos()
        {
            var tarefas = await _tarefaService.ObterTodasTarefasAsync();
            if (tarefas == null)
            {
                return NotFound("Tarefas não encontradas");
            }
            return Ok(tarefas);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("obter-pendentes")]
        public async Task <ActionResult<IEnumerable<Tarefa>>> ObterTarefasPendentes()
        {
            var tarefasPendentes = await _tarefaService.ObterTarefaPorStatusPendenteAsync();
            if (tarefasPendentes.Count() == 0)
            {
                return NotFound("Nenhuma tarefa pendente encontrada.");
            }
            return Ok(tarefasPendentes);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("obter-tarefa/{id}")]
        public async Task <ActionResult<Tarefa>> ObterTarefaPorId(int id)
        {
            var tarefa = await _tarefaService.ObterTarefaPorIdAsync(id);

            if (tarefa == null)
            {
                return NotFound("Tarefa não encontrada.");
            }

            return Ok(tarefa);
        }
    }
}
