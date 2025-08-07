using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prova_Faculdade.DTOs
{
    public class ItemComandaPost
    {

        public int IdProduto { get; set; } = 0;
        public required string Nome { get; set; }

        public double Preco { get; set; }
    }
}
