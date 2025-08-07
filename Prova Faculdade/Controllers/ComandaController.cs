using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prova_Faculdade.DTOs;
using Prova_Faculdade.Services;

namespace Prova_Faculdade.Controllers
{
    [Route("RestAPIFurb/Comandas")]
    [ApiController]
    public class ComandaController : ControllerBase
    {
        ComandaService comandaService;

        public ComandaController(ComandaService comandaService)
        {
            this.comandaService = comandaService;
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<GetComandasRetorno>>> GetComandas()
        {
            try
            {
                var comandas = await comandaService.GetComandas();
                if (comandas.Count == 0) return NotFound();
                return Ok(comandas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetComanda(int id)
        {
            try
            {
                var comanda = await comandaService.GetComanda(id);
                if (comanda == null) return NotFound();
                return Ok(comanda);
            }
            catch (Exception ex)
            {
                return BadRequest("Comanda não encontrada");
            }
        }

        [HttpPost]
        public async Task<ActionResult> PostComandas(PostComandas comandas)
        {
            try
            {
                var resultado = await comandaService.PostComandas(comandas);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutComandas(int id,[FromBody] List<PutComandasDTO> alteracoes)
        {
            try
            {
                await comandaService.PutComandas(id, alteracoes);
                return Ok("Itens alterados com sucesso.");
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteComanda(int id)
        {
            try
            {
                await comandaService.DeleteComanda(id);
                return Ok(new { sucess = new { text = "Comanda removida" } });
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
