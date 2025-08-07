using Microsoft.EntityFrameworkCore;
using Prova_Faculdade.Models;

namespace Prova_Faculdade
{
    public class Banco: DbContext
    {
        public Banco(DbContextOptions<Banco> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Comanda> Comandas { get; set; }
        public DbSet<ItemComanda> Items     { get; set; }

        
    }
}
