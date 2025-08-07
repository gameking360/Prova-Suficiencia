using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Prova_Faculdade.DTOs;
using Prova_Faculdade.Services;

namespace Prova_Faculdade.Controllers
{
    [ApiController]
    [Route("RestAPIFurb/[controller]")]
    public class UsuarioController : ControllerBase
    {

        UsuarioService _service;
        private string _key;

        public UsuarioController(UsuarioService usuario, IConfiguration configuration)
        {
            this._service = usuario;
            _key = configuration["Key"];
        }

        [HttpPost]
        public async Task<IActionResult> PostUsuario(CreateUsuarioDTO createUsuarioDTO)
        {
            try
            {
                await _service.CreateUsuario(createUsuarioDTO);
                return Ok("Usuário criado");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Login login)
        {

            // Validação simulada. Substitua por banco de dados real.
            try
            {
                bool valido = await _service.Login(login);
                
                var key = Encoding.UTF8.GetBytes(_key);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                    new Claim(ClaimTypes.Name, login.Usuario)
                }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwt = tokenHandler.WriteToken(token);

                return Ok(new { token = jwt });
            }catch(Exception ex)
            {
                return Unauthorized(new { error = "Usuário ou senha inválidos" });
            }
        }
    }
}
