# Sistema de Gerenciamento de Locadora de Carros

Aplicação de console desenvolvida em C# para demonstrar na prática o uso de estruturas de dados lineares, busca, seleção e algoritmos de ordenação em um cenário de gerenciamento de veículos.

## 📋 Descrição

O sistema permite controlar uma frota composta por oito veículos pré-cadastrados, além de possibilitar o cadastro de novos registros durante a execução. Por meio de um menu interativo no terminal, o usuário pode listar o inventário, localizar veículos por placa ou modelo, filtrar opções disponíveis por categoria e valor da diária e ordenar a frota por preço ou ano de fabricação.

## 🎯 Objetivos

- Aplicar uma estrutura de dados linear dinâmica em memória.
- Implementar busca binária e busca sequencial.
- Realizar seleção de registros por categoria e teto da diária.
- Aplicar QuickSort na ordenação por valor da diária.
- Aplicar MergeSort na ordenação por ano de fabricação.
- Demonstrar o uso de Programação Orientada a Objetos em uma aplicação CLI.

## 🛠️ Tecnologias utilizadas

- C#
- .NET 10
- Programação Orientada a Objetos
- Aplicação console (CLI)
- Coleção genérica `List<T>`

## 🧱 Estrutura de dados

A classe `FrotaLinear` mantém os veículos em uma lista sequencial dinâmica:

```csharp
private List<Veiculo> _veiculos;
```

A estrutura permite adicionar veículos, percorrer a frota e ordenar ou filtrar os registros em memória. Cada veículo é representado pela classe `Veiculo`, com os seguintes dados:

| Atributo | Tipo | Descrição |
| --- | --- | --- |
| `Placa` | `string` | Identificador do veículo, armazenado em letras maiúsculas |
| `Modelo` | `string` | Nome ou descrição do modelo |
| `Categoria` | `string` | Categoria do veículo |
| `Ano` | `int` | Ano de fabricação |
| `Diaria` | `double` | Valor da diária em reais |
| `Disponivel` | `bool` | Indica se o veículo está disponível ou alugado |

## ⚙️ Funcionalidades

1. Listar todos os veículos da frota.
2. Cadastrar um novo veículo informando placa, modelo, categoria, ano e diária.
3. Buscar um veículo pela placa exata com busca binária.
4. Buscar veículos pelo nome ou por parte do modelo com busca sequencial.
5. Selecionar veículos disponíveis de uma categoria cujo valor da diária não exceda um limite informado.
6. Ordenar a frota por diária crescente com QuickSort.
7. Ordenar a frota por ano decrescente com MergeSort.

## 📐 Algoritmos e complexidade

| Operação | Implementação | Complexidade temporal |
| --- | --- | --- |
| Busca por placa | Insertion Sort da lista por placa, seguido de Busca Binária | O(n²) para ordenar + O(log n) para buscar |
| Busca por modelo | Percorre a lista e verifica correspondência parcial | O(n) |
| Seleção por categoria e diária | Percorre a lista aplicando os filtros | O(n) |
| Ordenação por diária | QuickSort | O(n log n) em média; O(n²) no pior caso |
| Ordenação por ano | MergeSort | O(n log n) |

A busca por placa chama internamente `OrdenarPorPlacaInsertionSort()` antes de executar a busca binária. O Insertion Sort modifica a ordem da frota pela placa. O QuickSort organiza a diária do menor para o maior. O MergeSort organiza o ano do mais novo para o mais antigo.

## 🗂️ Estrutura do projeto

```text
Ted-algoritimo/
├── README.md
└── ted-algoritimo/
    └── ConsoleApp1/
        ├── ConsoleApp1.csproj
        └── Program.cs
```

### Principais classes e métodos

#### `Veiculo`

- `Placa`, `Modelo`, `Categoria`, `Ano`, `Diaria` e `Disponivel`.
- `ToString()` — formata o veículo para exibição no terminal.

#### `FrotaLinear`

- `Adicionar(Veiculo v)` — adiciona um veículo à lista.
- `ObterTodos()` — retorna todos os veículos.
- `BuscarPorPlacaBinaria(string placaAlvo)` — busca pela placa exata.
- `BuscarPorModeloSequencial(string termoModelo)` — busca correspondências parciais no modelo.
- `SelecionarPorCategoriaEDiaria(string categoria, double diariaMaxima)` — filtra veículos disponíveis pela categoria e pela diária máxima.
- `OrdenarPorDiariaQuickSort()` — ordena por diária crescente.
- `OrdenarPorAnoMergeSort()` — ordena por ano decrescente.

O método `Main()` controla o menu e liga as opções da interface aos métodos da classe `FrotaLinear`.

## ▶️ Como executar

### Opção 1: Visual Studio ou Visual Studio Code

1. Instale o SDK do .NET 10.
2. Clone ou baixe este repositório:

```bash
git clone https://github.com/AnthonyLima007/Ted-algoritimo.git
cd Ted-algoritimo/ted-algoritimo/ConsoleApp1
```

3. Compile o projeto:

```bash
dotnet build
```

4. Execute o projeto:

```bash
dotnet run
```

### Opção 2: OnlineGDB

O código também está disponível em: https://onlinegdb.com/78zEB8zzL

## 💻 Exemplos de utilização

### Menu principal

```text
1. Listar toda a frota
2. Cadastrar novo veículo
3. [ORDENAÇÃO - Parâmetro 1] Ordenar por Diária (QuickSort)
4. [ORDENAÇÃO - Parâmetro 2] Ordenar por Ano (MergeSort)
5. [BUSCA - Parâmetro 1] Buscar por Placa (Busca Binária)
6. [BUSCA - Parâmetro 2] Buscar por Modelo (Busca Sequencial)
7. [SELEÇÃO - 2 Parâmetros] Filtrar por Categoria + Diária Máxima
0. Sair
```

### Buscar por placa

```text
Escolha uma opção: 5
Digite a placa exata (ex: ABC1D23): ABC1D23

Veículo localizado via Busca Binária:
[ABC1D23] Chevrolet Onix  | Cat: Hatch      | Ano: 2023 | Diária: R$ 115.00 | Disponível
```

A busca normaliza a placa digitada removendo espaços externos e convertendo as letras para maiúsculas.

### Buscar por modelo

```text
Escolha uma opção: 6
Digite o modelo ou parte do nome (ex: Onix): Onix

--- RESULTADOS DA BUSCA SEQUENCIAL POR MODELO ('Onix') (1 registro(s)) ---
[ABC1D23] Chevrolet Onix  | Cat: Hatch      | Ano: 2023 | Diária: R$ 115.00 | Disponível
```

### Filtrar por categoria e diária máxima

```text
Escolha uma opção: 7
Informe a Categoria (Hatch, Sedan, SUV): Hatch
Informe o valor máximo da diária (R$): 120

SELEÇÃO: DISPONÍVEIS | CATEGORIA: HATCH | ATÉ R$ 120.00
[ABC1D23] Chevrolet Onix  | Cat: Hatch      | Ano: 2023 | Diária: R$ 115.00 | Disponível
```

A seleção considera somente veículos marcados como disponíveis.

### Cadastrar veículo

```text
Escolha uma opção: 2
Placa: DEF5G67
Modelo: Renault Kwid
Categoria (Hatch/Sedan/SUV): Hatch
Ano: 2025
Valor da Diária (R$): 100

Veículo cadastrado com sucesso na estrutura linear!
```

Os veículos cadastrados são incluídos na frota como disponíveis.

## 🧪 Testes

A frota inicial contém oito veículos pré-cadastrados, com diferentes modelos, categorias, anos, tarifas e situações de disponibilidade. Os testes devem verificar:

- Listagem completa da frota e quantidade de registros.
- Cadastro de veículos válidos e tratamento de ano ou diária inválidos.
- Busca por placas existentes e inexistentes.
- Busca por nome completo ou parte do modelo.
- Filtragem por categoria, orçamento e disponibilidade.
- Ordenação crescente da diária com QuickSort.
- Ordenação decrescente do ano com MergeSort.
- Tratamento de opções e tipos numéricos inválidos no menu.

As regras de exibição informam quando nenhum veículo corresponde aos critérios informados.

## 👥 Integrantes

- Ana Laura Alves Azeredo
- Anthony Rehael Izel Lima
- Kaike Cardoso Duran Rack

## 🏫 Instituição

**UNISAPIENS – Engenharia da Computação**

**Cidade:** Porto Velho – RO  
**Ano:** 2026

## 🔗 Código-fonte

- [Executar no OnlineGDB](https://onlinegdb.com/78zEB8zzL)
- [Repositório no GitHub](https://github.com/AnthonyLima007/Ted-algoritimo)
