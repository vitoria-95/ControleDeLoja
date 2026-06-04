using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;

namespace ControleDeLoja
{
    // Interface obrigatória do TDE
    public interface IDesconto
    {
        void AplicarDesconto(double porcentagem);
    }

    // Classe Base
    [JsonDerivedType(typeof(Eletronico), typeDiscriminator: "eletronico")]
    [JsonDerivedType(typeof(Vestuario), typeDiscriminator: "vestuario")]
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

    // Classe auxiliar para serialização
    public class DadosLoja
    {
        public int ProximoId { get; set; }
        public List<Produto> Produtos { get; set; } = new();
    }

    // Classe para gerenciar a lista
    public class CadastroLoja
    {
        private const string ArquivoJson = "estoque.json";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private int _proximoId;

        // Uso do List solicitado
        public List<Produto> listaProdutos = new List<Produto>();

        public CadastroLoja()
        {
            CarregarDados();
        }

        public void Adicionar(Produto p)
        {
            p.Id = _proximoId++;
            listaProdutos.Add(p);
            SalvarDados();
        }

        public void ListarTudo()
        {
            Console.WriteLine("\n=== ESTOQUE DA LOJA ===");
            foreach (var p in listaProdutos)
            {
                p.MostrarDados(); // Polimorfismo
            }
        }

        public void SalvarDados()
        {
            var dados = new DadosLoja
            {
                ProximoId = _proximoId,
                Produtos = listaProdutos
            };
            string json = JsonSerializer.Serialize(dados, JsonOptions);
            File.WriteAllText(ArquivoJson, json);
        }

        private void CarregarDados()
        {
            if (File.Exists(ArquivoJson))
            {
                try
                {
                    string json = File.ReadAllText(ArquivoJson);
                    var dados = JsonSerializer.Deserialize<DadosLoja>(json);
                    if (dados != null)
                    {
                        _proximoId = dados.ProximoId;
                        listaProdutos = dados.Produtos;
                        return;
                    }
                }
                catch
                {
                    Console.WriteLine("[AVISO] Arquivo de dados corrompido. Iniciando do zero.");
                }
            }

            _proximoId = 1;
            Adicionar(new Eletronico(0, "Notebook Dell", 3500.00, 12));
            Adicionar(new Vestuario(0, "Camisa Algodão", 79.90, "M"));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            CadastroLoja sistema = new CadastroLoja();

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
                    opcao = int.Parse(v ?? "0");

                    if (opcao == 1)
                    {
                        Console.Write("Tipo (1-Eletronico / 2-Vestuario): ");
                        int tipo = int.Parse(Console.ReadLine() ?? "0");

                        Console.Write("Nome: ");
                        string nome = Console.ReadLine() ?? "Produto Sem Nome";
                        Console.Write("Preço: ");
                        double preco = double.Parse(Console.ReadLine() ?? "0");

                        if (tipo == 1)
                        {
                            Console.Write("Meses de Garantia: ");
                            int gar = int.Parse(Console.ReadLine() ?? "0");
                            sistema.Adicionar(new Eletronico(0, nome, preco, gar));
                            Console.WriteLine("Produto cadastrado!");
                        }
                        else if (tipo == 2)
                        {
                            Console.Write("Tamanho (P/M/G): ");
                            string tam = Console.ReadLine() ?? "M";
                            sistema.Adicionar(new Vestuario(0, nome, preco, tam));
                            Console.WriteLine("Produto cadastrado!");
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
                                    sistema.SalvarDados();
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