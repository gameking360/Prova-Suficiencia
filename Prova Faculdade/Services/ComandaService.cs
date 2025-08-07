using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Prova_Faculdade.DTOs;
using Prova_Faculdade.Models;

namespace Prova_Faculdade.Services
{
    public class ComandaService
    {
        Banco banco;

        public ComandaService(Banco banco)
        {
            this.banco = banco;
        }


        public async Task<ICollection<GetComandasRetorno>> GetComandas()
        {
            var comandas =  await banco.Comandas.ToListAsync();
            if(comandas.Count > 0)
            {
                List<GetComandasRetorno> retorno = new List<GetComandasRetorno>();
                foreach (var com in comandas)
                {
                    GetComandasRetorno item = new GetComandasRetorno();
                    item.Id = com.Id;

                    var usuario = await banco.Usuarios.FindAsync(com.IdUsuario);
                    item.TelefoneUsuario = usuario.TelefoneUsuario;
                    item.NomeUsuario = usuario.NomeUsuario;
                    item.IdUsuario = usuario.IdUsuario;
                    retorno.Add(item);
                }
                return retorno;
            }
            return new List<GetComandasRetorno>();
        
        }

        public async Task<GetComandasRetorno> GetComanda(int id)
        {
            var comanda = await banco.Comandas.FindAsync(id);
            if (comanda == null) return null;



            var retorno = new GetComandaRetorno()
            {
                Id = comanda.Id,
                IdUsuario = comanda.IdUsuario
            };

            var usuario = await banco.Usuarios.FindAsync(comanda.IdUsuario);
            retorno.NomeUsuario = usuario.NomeUsuario;
            retorno.TelefoneUsuario = usuario.TelefoneUsuario;


            var itens = await banco.Items.Where(x => x.IdComanda == id).ToListAsync();
            foreach(var item in itens)
            {
                retorno.Items.Add(new DTOs.ItemComanda(){ Id = item.Id,Nome = item.Nome, Preco = item.Preco });
            }

            return retorno;

            

        }

        public async Task<ItemComandaPostRetorno> PostComandas(PostComandas comandas)
        {
            if (comandas.Itens == null || comandas.Itens.Count == 0)
                throw new Exception("Nenhum produto adicionado");

            using var transaction = await banco.Database.BeginTransactionAsync();
            try
            {
                // 1. Cria comanda
                var comanda = new Comanda
                {
                    IdUsuario = comandas.IdUsuario
                };

                await banco.Comandas.AddAsync(comanda);
                await banco.SaveChangesAsync(); // gera comanda.Id

                // 2. Processa e adiciona itens
                foreach (var item in comandas.Itens)
                {
                    if (item.IdProduto != 0)
                    {
                        var produto = await banco.Produtos.FindAsync(item.IdProduto);
                        if (produto == null)
                            throw new Exception($"Produto com ID {item.IdProduto} não encontrado");

                        item.Preco = produto.PrecoPadrao;
                        item.Nome = produto.NomePadrao;
                    }


                    if (item.Preco <= 0)
                        throw new Exception("Preço não pode ser 0 ou negativo");

                    if (item.IdProduto == 0)
                    {
                        var addProduto = new Produto() { NomePadrao = item.Nome, PrecoPadrao = item.Preco };
                        await banco.Produtos.AddAsync(addProduto);
                    }

                    var itemComanda = new Models.ItemComanda
                    {
                        IdComanda = comanda.Id,
                        IdProduto = item.IdProduto,
                        Nome = item.Nome,
                        Preco = item.Preco
                    };

                    await banco.Items.AddAsync(itemComanda);
                }

                await banco.SaveChangesAsync();
                await transaction.CommitAsync();

                var user = await banco.Usuarios.FindAsync(comandas.IdUsuario);

                return new ItemComandaPostRetorno
                {
                    ID = comanda.Id,
                    IdUsuario = comanda.IdUsuario,
                    NomeUsuario = user.NomeUsuario,
                    TelefoneUsuario = user.TelefoneUsuario,
                    Itens = comandas.Itens
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Erro ao criar comanda e itens: " + ex.Message);
            }
        }


        public async Task PutComandas(int id,List<PutComandasDTO> putComandasDTOs)
        {
            var comanda = await banco.Comandas.FindAsync(id);
            if (comanda == null) throw new Exception("Comanda não encontrada.");

            foreach(var item in putComandasDTOs)
            {
                var itemAlterar = await banco.Items.FirstOrDefaultAsync(i => i.IdComanda == id && i.Id == item.Id);
                if (itemAlterar == null) throw new Exception("Item não encontrado");
                if (item.Preco != null && itemAlterar.Preco != item.Preco && item.Preco > 0) itemAlterar.Preco = item.Preco.Value;
                if (item.Nome != null && itemAlterar.Nome != item.Nome && !string.IsNullOrEmpty(item.Nome)) itemAlterar.Nome = item.Nome;

                await banco.SaveChangesAsync();
            }
        }
        public async Task DeleteComanda(int id)
        {
            var itens = banco.Items.Where(i => i.IdComanda == id);
            if (itens.Count() > 0) banco.Items.RemoveRange(itens);

            var comanda = await banco.Comandas.FindAsync(id);
            if (comanda == null) throw new Exception("Comanda já excluída");

            banco.Comandas.Remove(comanda);
            await banco.SaveChangesAsync();
        }
    }




}
        
