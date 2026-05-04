using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._2
{
    public class ExameFinal : Avaliacao
    {
        public ExameFinal(double peso) : base("Exame Final", peso) { }
        public override double CalcularContribuicao(double n) => n * Peso;
    }
}
