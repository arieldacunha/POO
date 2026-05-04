using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._2
{
    public abstract class Pessoa
    {
        public string Nome { get; set; }
        public string BI { get; set; }
        protected Pessoa(string nome, string bi) 
        { 
            Nome = nome; 
            BI = bi; 
        }
    }
}
