using Prova_Faculdade.Models;

namespace Prova_Faculdade.DTOs
{
    public class PostComandas
    {

        public int IdUsuario { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string TelefoneUsuario { get; set; } = string.Empty;

        public List<ItemComandaPost> Itens { get; set; } = new List<ItemComandaPost>();
    }
}


