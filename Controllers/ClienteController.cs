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

    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente
            {
                Id = 1,
                Nome = "João",
                Cidade = "Caxias do Sul"
            },

            new Cliente
            {
                Id = 2,
                Nome = "Maria",
                Cidade = "Porto Alegre"
            },

            new Cliente
            {
                Id = 3,
                Nome = "Carlos",
                Cidade = "Gramado"
            }
        };

        [HttpGet]

        public IActionResult Listar()
        {
            return Ok(clientes);
        }

        [HttpGet("{id}")]

        public IActionResult Buscar(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }

            return Ok(cliente);
        }

        [HttpGet("pesquisar")]

        public IActionResult Pesquisar(string nome)
        {
            var resultado = clientes.Where(
                c => c.Nome.ToLower().Contains(nome.ToLower())
            );

            return Ok(resultado);
        }

        [HttpPost]

        public IActionResult Cadastrar([FromBody] Cliente cliente)
        {
            clientes.Add(cliente);

            return Ok(cliente);
        }

        [HttpPost("novo")]

        public IActionResult Criar([FromBody] Cliente cliente)
        {
            clientes.Add(cliente);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = cliente.Id },
                cliente
            );
        }

        [HttpPut("{id}")]

        public IActionResult Atualizar(int id, [FromBody] Cliente atualizado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }

            cliente.Nome = atualizado.Nome;
            cliente.Cidade = atualizado.Cidade;

            return NoContent();
        }

        [HttpDelete("{id}")]

        public IActionResult Remover(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }

            clientes.Remove(cliente);

            return Ok("Cliente removido");
        }

        [HttpDelete]

        public IActionResult ApagarTodos()
        {
            clientes.Clear();

            return Ok("Todos os clientes foram apagados");
        }
    }
}