using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using API_2.models;

namespace API_2.Controllers
{
    [ApiController]

    [Route("[controller]")]

    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto
            {
                Id = 1,
                Nome = "Teclado",
                Preco = 150,
                Estoque = 10
            },

            new Produto
            {
                Id = 2,
                Nome = "Mouse",
                Preco = 80,
                Estoque = 20
            },

            new Produto
            {
                Id = 3,
                Nome = "Monitor",
                Preco = 900,
                Estoque = 5
            }
        };

        [HttpGet]

        public IActionResult Listar()
        {
            return Ok(produtos);
        }

        [HttpGet("{id}")]

        public IActionResult Buscar(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado");
            }

            return Ok(produto);
        }

        [HttpGet("preco-maior-100")]

        public IActionResult BuscarPreco()
        {
            var resultado = produtos.Where(p => p.Preco > 100);

            return Ok(resultado);
        }

        [HttpGet("pesquisar")]

        public IActionResult Pesquisar(string nome)
        {
            var resultado = produtos.Where(
                p => p.Nome.ToLower().Contains(nome.ToLower())
            );

            return Ok(resultado);
        }

        [HttpPost]

        public IActionResult Cadastrar([FromBody] Produto produto)
        {
            produtos.Add(produto);

            return Ok(produto);
        }

        [HttpPost("novo")]

        public IActionResult Criar([FromBody] Produto produto)
        {
            produtos.Add(produto);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = produto.Id },
                produto
            );
        }

        [HttpPut("{id}/nome")]

        public IActionResult AlterarNome(int id, string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Nome = nome;

            return Ok(produto);
        }

        [HttpPut("{id}/preco")]

        public IActionResult AlterarPreco(int id, double preco)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Preco = preco;

            return Ok(produto);
        }

        [HttpPut("{id}/estoque")]

        public IActionResult AlterarEstoque(int id, int estoque)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Estoque = estoque;

            return Ok(produto);
        }

        [HttpPut("{id}")]

        public IActionResult Atualizar(int id, [FromBody] Produto atualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Nome = atualizado.Nome;
            produto.Preco = atualizado.Preco;
            produto.Estoque = atualizado.Estoque;

            return NoContent();
        }

        [HttpDelete("{id}")]

        public IActionResult Remover(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado");
            }

            produtos.Remove(produto);

            return Ok("Produto removido");
        }

        [HttpDelete]

        public IActionResult ApagarTodos()
        {
            produtos.Clear();

            return Ok("Todos os produtos foram apagados");
        }
    }
}