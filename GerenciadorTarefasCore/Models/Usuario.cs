using GerenciadorTarefasCore.Validations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Identity;

namespace GerenciadorTarefasCore.Models
{
    public class Usuario : IdentityUser
    {

        public Usuario()
        {
          
        }

        public Usuario(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentNullException(nameof(nome), "O nome do usuário é obrigatório.");
            }

            Nome = nome;
            Tarefas = new Collection<Tarefa>();
   
        }

        [Required]
        [StringLength(50)]
        public string? Nome { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }

        [JsonIgnore]
        public ICollection<Tarefa>? Tarefas { get; set; }


    }
}
