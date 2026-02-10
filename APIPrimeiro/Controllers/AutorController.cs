using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APIPrimeiro.Data;
using APIPrimeiro.Model;
using APIPrimeiro.Models;

namespace APIPrimeiro.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AutorController : ControllerBase
    {
        public readonly AppDbContext context;

        public AutorController(AppDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var result = new ResponseModel<List<AutorModel>>();

            var autor = context.Autores.ToList();

            result.Dados = autor;
            result.Menssagem = "Autores listados com sucesso";
            result.Status = true;

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var result = new ResponseModel<AutorModel>();

            var autor = context.Autores.FirstOrDefault(i => i.Id == id);

            if (autor == null)
            {
                result.Dados = null;
                result.Menssagem = "Não foi possivel enconrar o autor";
                result.Status = false;

                return NotFound(result);
            }

            result.Dados = autor;
            result.Menssagem = "Busca efetuada com sucesso";
            result.Status = true;

            return Ok(result);
        }

        [HttpPost("adicionarAutor")]
        public IActionResult PostAutor([FromBody] AutorModel autor)
        {
            var result = new ResponseModel<AutorModel>();

            if (autor == null)
            {
                result.Status = false;
                result.Menssagem = "Autor obrigatório";
                return BadRequest(result);
            }
            if (string.IsNullOrWhiteSpace(autor.Name))
            {
                result.Status = false;
                result.Menssagem = "Autor vazio";
                return BadRequest(result);
            }
            if (string.IsNullOrWhiteSpace(autor.Sobrenome))
            {
                result.Status = false;
                result.Menssagem = "Autor vazio";
                return BadRequest(result);
            }

            context.Autores.Add(autor);
            context.SaveChanges();

            result.Dados = autor;
            result.Menssagem = "Autor adicionado com sucesso";
            result.Status = true;

            return CreatedAtAction(nameof(GetPorId), new { id = autor.Id }, result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAutor(int id)
        {
            var result = new ResponseModel<AutorModel>();

            var deletar = context.Autores.Find(id);

            if (deletar == null)
            {
                result.Status = false;
                result.Menssagem = "Id nulo";
                return BadRequest(result);
            }

            context.Autores.Remove(deletar);
            context.SaveChanges();

            return Ok(result);
        }
    }
}
