using GerenciadorTarefasApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasApi.Pagination;
using Microsoft.AspNetCore.Authorization;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetoController : ControllerBase
    {

        private readonly IProjetoService _projetoService;

        public ProjetoController(IProjetoService projetoService)
        {
            _projetoService = projetoService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ProjetoDto projetoDto)
        {

            if (projetoDto == null)
            {
                return BadRequest("Não foi possível adicionar o projeto");

            }

            var projetoCriado = await _projetoService.AdicionarProjetoAsync(projetoDto);
            return CreatedAtAction(nameof(Post), new { id = projetoCriado.ProjetoId }, projetoCriado);


        }

        [Authorize(Roles = "Admin")]
        [HttpPut("atualizar-projeto/{id}")]
        public async Task<ActionResult> Put(int id, ProjetoDto projetoDto)
        {
            
            if (projetoDto == null)
            {
                    return BadRequest("O projeto não pode ser nulo");
            }

           await _projetoService.AtualizarProjetoAsync(id, projetoDto);
           return NoContent();

         
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("finalizar-projeto/{id}")]
        public async Task<ActionResult> FinalizarProjetoAsync(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }

            await _projetoService.FinalizarProjeto(id);
            return NoContent();
        }

        [Authorize(Roles = "Admin")] 
        [HttpDelete("excluir-projeto/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            
             if (id < 0)
             {
                return BadRequest();
             }

             await _projetoService.DeletarProjetoAsync(id);
             return NoContent();
 
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("paginacao")]
        public async Task<ActionResult<IEnumerable<Projeto>>> GetProjetos([FromQuery] GerenciadorParameter parameter)
        {
            var projetos = await _projetoService.ObterProjetosPaginadoAsync(parameter);

            if(projetos == null)
            {
                return NotFound("Projetos não encontrados");
            }

            return Ok(projetos);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        
        public async Task<ActionResult<IEnumerable<Projeto>>> GetTodosProjetos()
        {
            var projetos = await _projetoService.ObterTodosProjetosAsync();
            if (projetos == null)
            {
                return NotFound("Projetos não encontrados");
            }
            return Ok(projetos);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("obter-projeto/{id}")]
        public async Task <ActionResult<Projeto>> GetProjetoPorId(int id)
        {
            var projeto = await _projetoService.ObterProjetoPorIdAsync(id);

            if (projeto == null)
            {
                return NotFound();
            }

            return Ok(projeto);


        }
    }
}
