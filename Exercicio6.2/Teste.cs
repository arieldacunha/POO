using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._2
{
    public class Teste : Avaliacao
    {
        public Teste(double peso) : base("Teste", peso) { }
        public override double CalcularContribuicao(double n) => n * Peso;
    }
}
