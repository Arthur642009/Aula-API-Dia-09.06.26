using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using API_2.models;
using API_2_.models;

namespace API_2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>
        {
            new Aluno
            {
                Id = 1,
                Nome = "Pedro",
                Nota = 8
            },

            new Aluno
            {
                Id = 2,
                Nome = "Lucas",
                Nota = 9
            }
        };

        //4
        [HttpGet("{id}")]

        public IActionResult Buscar(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if(aluno == null)
            {
                return NotFound();
            }

            return Ok(aluno);
        }

        //9
        [HttpPost]

        public IActionResult Cadastrar([FromBody] Aluno aluno)
        {
            alunos.Add(aluno);

            return Ok(aluno);
        }

        //16
        [HttpPut("{id}")]

        public IActionResult Atualizar(int id, [FromBody] Aluno atualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if(aluno == null)
            {
                return NotFound();
            }

            aluno.Nome = atualizado.Nome;
            aluno.Nota = atualizado.Nota;

            return NoContent();
        }

        //21
        [HttpDelete("{id}")]

        public IActionResult Remover(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if(aluno == null)
            {
                return NotFound();
            }

            alunos.Remove(aluno);

            return Ok();
        }
    }
}