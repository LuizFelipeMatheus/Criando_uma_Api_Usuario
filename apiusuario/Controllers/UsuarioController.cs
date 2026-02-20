using ApiUsuario.Data;
using ApiUsuario.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApiUsuario.Controllers
{
    [ApiController]
    [Route("[controller]")] // Quando for usar outra api "/v1/api/[controkker]"
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public UsuarioController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            List<Usuario> userList = await _appDbContext.Usuarios.ToListAsync();

            return Ok(userList);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDTO dadosUsuario)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Dados invalidos");
            }


            Usuario usuarioSalvar = new Usuario
            {
                Nome = dadosUsuario.Nome,
                Email = dadosUsuario.Email,
                Senha = dadosUsuario.Senha,
                CPF = dadosUsuario.CPF,
            };

            _appDbContext.Usuarios.Add(usuarioSalvar);
            int result = await _appDbContext.SaveChangesAsync();
            if (result > 0)
            {
                return Ok("Usuario criado com sucesso");
            }

            return BadRequest("Erro ao criar usuario");

        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDTO dadosLogin) {

            if (!ModelState.IsValid)
            {
                return BadRequest("Dados de login inválidos");
            }
        Usuario? usuarioEncontrado = await _appDbContext.Usuarios.
            FirstOrDefaultAsync(usuario => usuario.Email == dadosLogin.Email);
        
            if(usuarioEncontrado == null)
            {
                return NotFound("Usuario não encontradio");

            }

            if (usuarioEncontrado.Senha == dadosLogin.Senha)
            {
                return Ok("Login realizado");
            }
            return Unauthorized("Dados de login incorretos");
        }
    }
}