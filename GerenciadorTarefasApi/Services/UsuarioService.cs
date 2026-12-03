using GerenciadorTarefasApi.Repository;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.Mappings;
using GerenciadorTarefasApi.Pagination;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Services
{
    public class UsuarioService : IUsuarioService
    {

        private readonly UserManager<Usuario> _userManager;

        public UsuarioService(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        public async Task<UsuarioDto> AdicionarUsuarioAsync(UsuarioDto usuarioDto)
        {
            var usuario = new Usuario{
                Nome = usuarioDto.Nome,
                Email = usuarioDto.Email,
                UserName = usuarioDto.Email
            };

            var resultado = await _userManager.CreateAsync(usuario);

            if(!resultado.Succeeded)
            {
                var erros = string.Join(", ", resultado.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Erro ao criar o usuario: {erros}");
            }

            return usuario.ToUsuarioDto();
        }

        public async Task<bool> AtualizarUsuarioAsync(string id, UsuarioDto usuarioDto)
        {
                var usuario = await _userManager.FindByIdAsync(id);
                if (usuario == null) return false;

                usuario.Nome = usuarioDto.Nome;

                if(usuario.Email != usuarioDto.Email)
                {
                    await _userManager.SetEmailAsync(usuario, usuarioDto.Email);
                    await _userManager.SetUserNameAsync(usuario, usuarioDto.Email);
            }

                var resultado = await _userManager.UpdateAsync(usuario);
                return resultado.Succeeded;

        }

        public async Task<bool> DeletarUsuarioAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return false;

            var resultado = await _userManager.DeleteAsync(usuario);
            return resultado.Succeeded;
        }

        public async Task<IEnumerable<UsuarioDto>> ObterTodosUsuariosAsync()
        {
           
           var usuarios = await _userManager.Users
                .AsNoTracking()
                .ToListAsync();

           return usuarios.Select(u => u.ToUsuarioDto());

        }

        public async Task<IEnumerable<UsuarioDto>> ObterUsuariosPaginadoAsync(GerenciadorParameter parameter)
        {          
            var usuarios = await _userManager.Users
                .OrderBy(u => u.Nome)
                .Skip((parameter.PageNumber - 1) * parameter.PageSize)
                .Take(parameter.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return usuarios.Select(u => u.ToUsuarioDto());  
        }

        public async Task<UsuarioDto> ObterUsuarioPorIdAsync(string id)
        {
            if(string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentOutOfRangeException("O ID do usuário deve ser um valor válido.");
            }

            var usuario = await _userManager.FindByIdAsync(id);
            return usuario?.ToUsuarioDto();
        }
    }
}
