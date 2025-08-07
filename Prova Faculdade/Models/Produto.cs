using System.ComponentModel.DataAnnotations;

namespace Prova_Faculdade.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }
        public required string NomePadrao { get; set; }
        public double PrecoPadrao  { get; set; }
    }
}
