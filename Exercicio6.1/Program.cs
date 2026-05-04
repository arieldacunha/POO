using System;
using System.Collections.Generic;

namespace Exercicio6._1
{

    class Program
    {
        static void Main(string[] args)
        {

            List<Veiculo> veiculos = new();

            Veiculo v1 = new("LD-12-34", "Renault", "Clio", 2020, 15000);
            veiculos.Add(v1);

            Veiculo v2 = new Veiculo("CD-56-78", "Toyota", "Corola", 2022, 8000);
            veiculos.Add(v2);

            Veiculo v3 = new Veiculo();
            v3.Matricula = "EF-90-12";
            v3.Marca = "BMW";
            v3.Modelo = "Série 3";
            v3.AnoFabricacao = 2023;
            v3.Quilometragem = 0;
            veiculos.Add(v3);

            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("Sistema de Aluguer de Automóveis\n");
                Console.WriteLine("1 Listar todos os veículos");
                Console.WriteLine("2 Actualizar quilometragem de um veículo");
                Console.WriteLine("3 Ver detalhes de um veículo específico");
                Console.WriteLine("0 Sair");
                Console.Write("Escolha uma opção: ");
                int opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("\nLista de Veículos");
                        for (int i = 0; i < veiculos.Count; i++)
                        {
                            Console.WriteLine($"\nVeículo {i + 1}:");
                            Console.WriteLine(veiculos[i].ApresentarDados());
                        }
                        break;

                    case 2:
                        Console.Write("\nDigite a matrícula do veículo: ");
                        string matriculaBusca = Console.ReadLine();
                        Veiculo encontrado = veiculos.Find(v => v.Matricula.Equals(matriculaBusca));
                        if (encontrado != null)
                        {
                            Console.Write("Quantos KM foram percorridos no aluguer? ");
                            double km = double.Parse(Console.ReadLine());
                            encontrado.ActualizarQuilometragem(km);
                            Console.WriteLine("Quilometragem actualizada com sucesso");
                        }
                        else
                        {
                            Console.WriteLine("Veículo não encontrado.");
                        }
                        break;

                    case 3:
                        Console.Write("\nDigite a matrícula do veículo: ");
                        string matriculaDetalhe = Console.ReadLine();
                        Veiculo vDetalhe = veiculos.Find(v => v.Matricula.Equals(matriculaDetalhe));
                        if (vDetalhe != null)
                        {
                            Console.WriteLine("\nDados do Veículo");
                            Console.WriteLine(vDetalhe.ApresentarDados());
                        }
                        else
                        {
                            Console.WriteLine("Veículo não encontrado.");
                        }
                        break;

                    case 0:
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }
    }
}