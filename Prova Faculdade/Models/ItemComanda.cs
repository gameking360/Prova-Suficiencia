using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prova_Faculdade.Models
{
    public class ItemComanda
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Comandas")]
        public int IdComanda{ get; set; }

        [ForeignKey("Produtos")]
        public int IdProduto { get; set; }
        public required string Nome { get; set; }

        public double Preco { get; set; }
    }
}
