using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._2
{
    public class Projecto : Avaliacao
    {
        public Projecto(double peso) : base("Projecto", peso) { }
        public override double CalcularContribuicao(double n) => n * Peso;
    }
}
