namespace Prova_Faculdade.DTOs
{
    public class CreateUsuarioDTO
    {
        public required string Nome { get; set; }
        public required string Senha { get; set; }
        public string? Telefone { get; set; }
    }
}
