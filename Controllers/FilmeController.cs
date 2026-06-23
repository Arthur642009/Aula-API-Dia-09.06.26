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
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new();

        
        [HttpGet]

        public IActionResult Listar()
        {
            return Ok(filmes);
        }

        
        [HttpPost]

        public IActionResult Cadastrar([FromBody] Filme filme)
        {
            filmes.Add(filme);

            return Ok(filme);
        }

        
        [HttpPut("{id}")]

        public IActionResult Editar(int id, [FromBody] Filme atualizado)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if(filme == null)
            {
                return NotFound();
            }

            filme.Nome = atualizado.Nome;

            return Ok(filme);
        }

        
        [HttpDelete("{id}")]

        public IActionResult Excluir(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if(filme == null)
            {
                return NotFound();
            }

            filmes.Remove(filme);

            return Ok();
        }
    }
}