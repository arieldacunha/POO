using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio6._1
{
    public class Veiculo
    {


        private string matricula;
        private string marca;
        private string modelo;
        private int anoFabricacao;
        private double quilometragem;

        public string Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        public int AnoFabricacao
        {
            get { return anoFabricacao; }
            set { anoFabricacao = value; }
        }

        public double Quilometragem
        {
            get { return quilometragem; }
            set { quilometragem = value; }
        }

        public Veiculo()
        {
            matricula = "Default";
            marca = "Default";
            modelo = "Default";
            anoFabricacao = 2000;
            quilometragem = 0.0;
        }
        public Veiculo(string matricula, string marca, string modelo, int anoFabricacao, double quilometragem)
        {
            this.matricula = matricula;
            this.marca = marca;
            this.modelo = modelo;
            this.anoFabricacao = anoFabricacao;
            this.quilometragem = quilometragem;
        }

        public void ActualizarQuilometragem(double kmPercorridos)
        {
            if (kmPercorridos < 0)
            {
                Console.WriteLine("Erro: A quilometragem percorrida não pode ser negativa.");
                return;
            }
            quilometragem += kmPercorridos;
            Console.WriteLine($"Quilometragem atualizada com sucesso! Novo total: {quilometragem} km");
        }

        public string ApresentarDados()
        {
            return $"Matrícula: {matricula}\nMarca: {marca}\nModelo: {modelo}\nAno: {anoFabricacao}\nQuilometragem: {quilometragem} km";
        }
    }
}
