using System.ComponentModel.DataAnnotations;

namespace Prova_Faculdade.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public  string NomeUsuario { get; set; }
        public string? TelefoneUsuario { get; set; }

        public string Senha { get; set; }

        public Usuario(string nomeUsuario, string? telefoneUsuario, string senha)
        {
            this.NomeUsuario = nomeUsuario;
            TelefoneUsuario = telefoneUsuario;
            this.Senha = senha;
        }
    }
}
