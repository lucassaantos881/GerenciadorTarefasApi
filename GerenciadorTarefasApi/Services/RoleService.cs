using Microsoft.AspNetCore.Identity;
using GerenciadorTarefasCore.Models;

namespace GerenciadorTarefasApi.Services
{
    public class RoleService : IRoleService
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        
        public RoleService(UserManager<Usuario> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task CreateAsync(string nomeRole)
        {
            var roleExists = await _roleManager.RoleExistsAsync(nomeRole);

            if(!roleExists)
            {
                var result = await _roleManager.CreateAsync(new IdentityRole(nomeRole));

                if(!result.Succeeded)
                {
                    throw new InvalidOperationException("Erro ao criar o papel.");
                }

            }
            else
            {
                throw new InvalidOperationException("O papel já existe.");
            }


        }

        public async Task AtribuirRoleAsync(string nomeUsuario, string nomeRole)
        {
            var usuario = await _userManager.FindByNameAsync(nomeUsuario);
            if (usuario == null)
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }
            var roleExists = await _roleManager.RoleExistsAsync(nomeRole);
            if (!roleExists)
            {
                throw new InvalidOperationException("O papel não existe.");
            }
            var result = await _userManager.AddToRoleAsync(usuario, nomeRole);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Erro ao atribuir o papel ao usuário.");
            }

        }
    }
}
