using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_2_.models
{
    public class Filme
    {
         public int Id { get; set; }

        public string Nome { get; set; }

        public string Genero { get; set; }

        public int Ano { get; set; }
    }
}