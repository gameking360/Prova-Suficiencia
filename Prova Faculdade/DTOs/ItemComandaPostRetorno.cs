
namespace Prova_Faculdade.DTOs
{
    public class ItemComandaPostRetorno : PostComandas
    {
        public int ID { get; set; }


        public ItemComandaPostRetorno() { }
            

        public ItemComandaPostRetorno(int ID)
        {
            this.ID = ID;
            
        }

        
    }
}
