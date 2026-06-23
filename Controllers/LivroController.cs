using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API_2_.models;
using Microsoft.AspNetCore.Mvc;

namespace API_2_.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new();

        [HttpGet]

        public IActionResult Listar()
        {
            return Ok(livros);
        }

        [HttpGet("{id}")]

        public IActionResult Buscar(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if(livro == null)
            {
                return NotFound();
            }

            return Ok(livro);
        }

        [HttpPost]

        public IActionResult Cadastrar([FromBody] Livro livro)
        {
            livros.Add(livro);

            return Ok(livro);
        }

        [HttpPut("{id}")]

        public IActionResult Editar(int id, [FromBody] Livro atualizado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if(livro == null)
            {
                return NotFound();
            }

            livro.Nome = atualizado.Nome;

            return Ok(livro);
        }

        [HttpDelete("{id}")]

        public IActionResult Excluir(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if(livro == null)
            {
                return NotFound();
            }

            livros.Remove(livro);

            return Ok();
        }
    }
}