using System.ComponentModel.DataAnnotations;

namespace Prova_Faculdade.DTOs
{
    public class CreateProduto
    {

        public required int IdComanda { get; set; }
        public required int IdProduto { get; set; } 
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }

    }
}
