using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prova_Faculdade.Models
{
    public class Comanda
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Usuarios")]
        public int IdUsuario { get; set; }
    }
}
