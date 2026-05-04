using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._2
{
    public abstract class Docente : Pessoa
    {
        public string Departamento { get; set; }
        protected Docente(string nome, string bi, string depto) : base(nome, bi)
        {
            Departamento = depto;
        }
    }
}
