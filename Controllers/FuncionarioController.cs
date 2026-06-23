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
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new();

        
        [HttpPost]

        public IActionResult Cadastrar([FromBody] Funcionario funcionario)
        {
            funcionarios.Add(funcionario);

            return Ok(funcionario);
        }
    }
}