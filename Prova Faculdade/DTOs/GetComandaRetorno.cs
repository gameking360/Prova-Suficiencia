namespace Prova_Faculdade.DTOs
{
    public class GetComandaRetorno: GetComandasRetorno
    {
        public List<ItemComanda> Items { get; set; } = new List<ItemComanda>();
    }
}
