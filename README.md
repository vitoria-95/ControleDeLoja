# ControleDeLoja

Sistema de cadastro e gerenciamento de produtos em console, desenvolvido em **C# .NET 10.0** como TDE da disciplina de **Programação Orientada a Objetos**.

## Tecnologias

- **.NET 10.0** — runtime e SDK
- **C# 13** — linguagem
- **System.Text.Json** — serialização para persistência local
- **Console Application** — interface de usuário via terminal

## Estrutura do Projeto

```
ControleDeLoja/
├── Program.cs              ← Código-fonte completo
├── ControleDeLoja.csproj   ← Projeto .NET 10.0
├── ControleDeLoja.slnx     ← Solução (formato XML)
├── estoque.json            ← Persistência (gerado automaticamente)
├── bin/                    ← Build artifacts
├── obj/                    ← Objetos de compilação
├── .gitignore
├── .gitattributes
└── README.md
```

## Diagrama de Classes

```mermaid
classDiagram
    class IDesconto {
        <<interface>>
        +AplicarDesconto(double porcentagem)
    }
    class Produto {
        <<abstract>>
        +int Id
        +string Nome
        +double Preco
        +MostrarDados()*
    }
    class Eletronico {
        +int MesesGarantia
        +AplicarDesconto()
        +MostrarDados()
    }
    class Vestuario {
        +string Tamanho
        +MostrarDados()
    }
    Produto <|-- Eletronico
    Produto <|-- Vestuario
    IDesconto <|.. Eletronico
```

```mermaid
classDiagram
    class CadastroLoja {
        -int _proximoId
        +List~Produto~ listaProdutos
        +Adicionar(Produto p)
        +ListarTudo()
        +SalvarDados()
        -CarregarDados()
    }
    class DadosLoja {
        +int ProximoId
        +List~Produto~ Produtos
    }
```

## Conceitos de POO Demonstrados

| Conceito | Implementação |
|---|---|
| **Abstração** | Classe abstrata `Produto` com método abstrato `MostrarDados()` |
| **Herança** | `Eletronico : Produto` e `Vestuario : Produto` |
| **Polimorfismo** | `foreach` chamando `MostrarDados()` em cada subclasse |
| **Interface** | `IDesconto` com método `AplicarDesconto()` |
| **Encapsulamento** | Properties `{ get; set; }` e campos privados (`_proximoId`) |
| **Coleções Genéricas** | `List<Produto>` para gerenciar o estoque |
| **Tratamento de Exceções** | `try-catch` para entradas inválidas |

## Funcionalidades

### Menu Principal

```
--- MENU ---
1 - Cadastrar Novo Produto
2 - Listar Estoque
3 - Dar Desconto em Eletrônico
4 - Sair
```

### 1 — Cadastrar Produto
- Escolhe entre **Eletrônico** (com meses de garantia) ou **Vestuário** (com tamanho P/M/G)
- ID é atribuído automaticamente de forma sequencial

### 2 — Listar Estoque
- Exibe todos os produtos cadastrados com seus dados completos
- Usa polimorfismo via `MostrarDados()`

### 3 — Aplicar Desconto
- Busca produto por ID
- Desconto só é aplicado se o produto implementar `IDesconto` (apenas `Eletronico`)
- Preço atualizado é persistido automaticamente

## Persistência

Os dados são salvos em **`estoque.json`** utilizando `System.Text.Json`:

```json
{
  "ProximoId": 3,
  "Produtos": [
    {
      "$type": "eletronico",
      "Id": 1,
      "Nome": "Notebook Dell",
      "Preco": 3500,
      "MesesGarantia": 12
    }
  ]
}
```

- **Salvamento automático** ao cadastrar ou aplicar desconto
- **Carregamento automático** ao iniciar o programa
- Se o arquivo não existir, dois produtos iniciais são criados

## Como Executar

### Requisitos
- SDK .NET 10.0 ou superior

### Comandos

```bash
# Compilar
dotnet build

# Executar
dotnet run

# Executar binário compilado
./bin/Debug/net10.0/ControleDeLoja
```

## Produtos Iniciais

Na primeira execução, o sistema cria automaticamente:

| Tipo | Nome | Preço | Extra |
|---|---|---|---|
| Eletrônico | Notebook Dell | R$ 3.500,00 | 12 meses de garantia |
| Vestuário | Camisa Algodão | R$ 79,90 | Tamanho M |
