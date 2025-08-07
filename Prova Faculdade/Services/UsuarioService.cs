using System.Text;
using Microsoft.EntityFrameworkCore;
using Prova_Faculdade.DTOs;
using Prova_Faculdade.Models;

namespace Prova_Faculdade.Services
{
    public class UsuarioService
    {

        private readonly Banco _context;

        public UsuarioService(Banco context) {
            _context = context;
        }



        public async Task CreateUsuario(CreateUsuarioDTO newUsuario)
        {
            string senha = this.EncriptarSenha(newUsuario.Senha);

            Usuario user = new Usuario(newUsuario.Nome, newUsuario.Telefone, senha);

            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Login(Login dto)
        {

            Usuario user = await _context.Usuarios.FirstOrDefaultAsync(u => u.NomeUsuario == dto.Usuario && u.Senha == EncriptarSenha(dto.Senha));
            if (user == null) throw new Exception("Usuário ou senha inválidos");
            return true;
        }



        private string EncriptarSenha(string senha)
        {

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < senha.Length; i++)
            {
                sb.Append( (int) senha[i]);
            }

            return sb.ToString();

        }



    }
}
