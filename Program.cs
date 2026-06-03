using System;
using System.Collections.Generic;

namespace ControleDeLoja
{
    // Interface obrigatória do TDE
    public interface IDesconto
    {
        void AplicarDesconto(double porcentagem);
    }

    // Classe Base
    public abstract class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }

        public Produto(int id, string nome, double preco)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
        }

        public abstract void MostrarDados();
    }

    // Classes Filhas
    public class Eletronico : Produto, IDesconto
    {
        public int MesesGarantia { get; set; }

        public Eletronico(int id, string nome, double preco, int mesesGarantia)
            : base(id, nome, preco)
        {
            MesesGarantia = mesesGarantia;
        }

        public override void MostrarDados()
        {
            Console.WriteLine($"[Eletrônico] ID: {Id} | {Nome} | Preço: R${Preco:F2} | Garantia: {MesesGarantia} meses");
        }

        public void AplicarDesconto(double porcentagem)
        {
            Preco = Preco - (Preco * (porcentagem / 100));
        }
    }

    public class Vestuario : Produto
    {
        public string Tamanho { get; set; }

        public Vestuario(int id, string nome, double preco, string tamanho)
            : base(id, nome, preco)
        {
            Tamanho = tamanho;
        }

        public override void MostrarDados()
        {
            Console.WriteLine($"[Vestuário] ID: {Id} | {Nome} | Preço: R${Preco:F2} | Tamanho: {Tamanho}");
        }
    }

    // Classe para gerenciar a lista
    public class CadastroLoja
    {
        // Uso do List solicitado
        public List<Produto> listaProdutos = new List<Produto>();

        public void Adicionar(Produto p)
        {
            listaProdutos.Add(p);
            Console.WriteLine("Produto cadastrado!");
        }

        public void ListarTudo()
        {
            Console.WriteLine("\n=== ESTOQUE DA LOJA ===");
            foreach (var p in listaProdutos)
            {
                p.MostrarDados(); // Polimorfismo
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            CadastroLoja sistema = new CadastroLoja();

            // Dados iniciais para o teste rodar mais rápido
            sistema.Adicionar(new Eletronico(101, "Notebook Dell", 3500.00, 12));
            sistema.Adicionar(new Vestuario(102, "Camisa Algodão", 79.90, "M"));

            int opcao = 0;

            while (opcao != 4)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Cadastrar Novo Produto");
                Console.WriteLine("2 - Listar Estoque");
                Console.WriteLine("3 - Dar Desconto em Eletrônico");
                Console.WriteLine("4 - Sair");
                Console.Write("Opção: ");

                try
                {
                    string? v = Console.ReadLine();
                    string entradaOpcao = v;
                    opcao = int.Parse(entradaOpcao ?? "0");

                    if (opcao == 1)
                    {
                        Console.Write("Tipo (1-Eletronico / 2-Vestuario): ");
                        int tipo = int.Parse(Console.ReadLine() ?? "0");

                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine() ?? "Produto Sem Nome";
                        Console.Write("Preço: ");
                        double preco = double.Parse(Console.ReadLine() ?? "0");

                        if (tipo == 1)
                        {
                            Console.Write("Meses de Garantia: ");
                            int gar = int.Parse(Console.ReadLine() ?? "0");
                            sistema.Adicionar(new Eletronico(id, nome, preco, gar));
                        }
                        else if (tipo == 2)
                        {
                            Console.Write("Tamanho (P/M/G): ");
                            string tam = Console.ReadLine() ?? "M";
                            sistema.Adicionar(new Vestuario(id, nome, preco, tam));
                        }
                    }
                    else if (opcao == 2)
                    {
                        sistema.ListarTudo();
                    }
                    else if (opcao == 3)
                    {
                        Console.Write("Digite o ID do produto: ");
                        int idBusca = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Porcentagem de desconto: ");
                        double desc = double.Parse(Console.ReadLine() ?? "0");

                        bool achou = false;
                        foreach (var prod in sistema.listaProdutos)
                        {
                            if (prod.Id == idBusca)
                            {
                                achou = true;
                                if (prod is IDesconto prodComDesconto)
                                {
                                    prodComDesconto.AplicarDesconto(desc);
                                    Console.WriteLine("Desconto aplicado com sucesso!");
                                }
                                else
                                {
                                    Console.WriteLine("Esse produto não aceita esse tipo de desconto.");
                                }
                            }
                        }

                        if (!achou)
                        {
                            Console.WriteLine("Produto não encontrado no estoque.");
                        }
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("[ERRO] Digite apenas números válidos nos campos!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO INESPERADO] {ex.Message}");
                }
            }

            Console.WriteLine("Programa encerrado.");
        }
    }
}