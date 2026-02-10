using APIPrimeiro.Data;
using APIPrimeiro.Model;
using APIPrimeiro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIPrimeiro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        public readonly AppDbContext context;

        public LivroController(AppDbContext _context)
        {
            context = _context;
        }


        [HttpGet]
        public IActionResult Get()
        {
            var result = new ResponseModel<List<LivroModel>>();

            var livro = context.Livros.ToList();

            result.Dados = livro;
            result.Menssagem = "Livros listados com sucesso";
            result.Status = true;

            return Ok(result);
        }


        [HttpGet ("{id}")]
        public IActionResult GetPorId(int id)
        {
            var result = new ResponseModel<LivroModel>();

            var livro = context.Livros.FirstOrDefault(i  => i.Id == id);

            if (livro == null)
            {
                result.Dados = livro;
                result.Menssagem = "Livro não encontrado";
                result.Status = false;

                return NotFound(result);
            }

            result.Dados = livro;
            result.Menssagem = "Livro encontrado com sucesso";
            result.Status = true;

            return Ok(result);
        }

        [HttpPost ("adicionarLivro")]
        public IActionResult PostLivro([FromBody] LivroModel livro)
        {
            var result = new ResponseModel<LivroModel>();

            if (livro == null)
            {
                result.Status = false;
                result.Menssagem = "Titulo obrigatório";
                return BadRequest(result);
            }
            if (string.IsNullOrWhiteSpace(livro.Titulo))
            {
                result.Status = false;
                result.Menssagem = "Titulo vazio";
                return BadRequest(result);
            }

            livro.Autor = null;
            context.Livros.Add(livro);
            context.SaveChanges();

            result.Dados = livro;
            result.Menssagem = "Livro adicionado com sucesso";
            result.Status = true;

            return Ok(result);
        }
    }
}
