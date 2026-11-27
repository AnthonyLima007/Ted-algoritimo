using System;
using System.Collections.Generic;
using System.Globalization;

namespace LocadoraCarros
{
    public class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Categoria { get; set; }
        public int Ano { get; set; }
        public double Diaria { get; set; }
        public bool Disponivel { get; set; }

        public Veiculo(string placa, string modelo, string categoria, int ano, double diaria, bool disponivel)
        {
            Placa = placa.ToUpper();
            Modelo = modelo;
            Categoria = categoria;
            Ano = ano;
            Diaria = diaria;
            Disponivel = disponivel;
        }

        public override string ToString()
        {
            string status = Disponivel ? "Disponível" : "Alugado";
            return $"[{Placa}] {Modelo,-16} | Cat: {Categoria,-10} | Ano: {Ano} | Diária: R$ {Diaria,6:F2} | {status}";
        }
    }

    public class FrotaLinear
    {
        private List<Veiculo> _veiculos;

        public FrotaLinear()
        {
            _veiculos = new List<Veiculo>();
        }

        public void Adicionar(Veiculo v)
        {
            _veiculos.Add(v);
        }

        public List<Veiculo> ObterTodos()
        {
            return _veiculos;
        }
        public void OrdenarPorDiariaQuickSort()
        {
            if (_veiculos.Count > 1)
                QuickSortDiaria(0, _veiculos.Count - 1);
        }

        private void QuickSortDiaria(int inicio, int fim)
        {
            int i = inicio, j = fim;
            double pivo = _veiculos[(inicio + fim) / 2].Diaria;

            while (i <= j)
            {
                while (_veiculos[i].Diaria < pivo) i++;
                while (_veiculos[j].Diaria > pivo) j--;

                if (i <= j)
                {
                    Veiculo temp = _veiculos[i];
                    _veiculos[i] = _veiculos[j];
                    _veiculos[j] = temp;
                    i++;
                    j--;
                }
            }

            if (inicio < j) QuickSortDiaria(inicio, j);
            if (i < fim) QuickSortDiaria(i, fim);
        }

        public void OrdenarPorAnoMergeSort()
        {
            if (_veiculos.Count > 1)
                _veiculos = MergeSortAno(_veiculos);
        }

        private List<Veiculo> MergeSortAno(List<Veiculo> lista)
        {
            if (lista.Count <= 1)
                return lista;

            int meio = lista.Count / 2;
            List<Veiculo> esquerda = MergeSortAno(lista.GetRange(0, meio));
            List<Veiculo> direita = MergeSortAno(lista.GetRange(meio, lista.Count - meio));

            return IntercalarAno(esquerda, direita);
        }

        private List<Veiculo> IntercalarAno(List<Veiculo> esq, List<Veiculo> dir)
        {
            List<Veiculo> resultado = new List<Veiculo>();
            int i = 0, j = 0;

            while (i < esq.Count && j < dir.Count)
            {
                if (esq[i].Ano >= dir[j].Ano)
                {
                    resultado.Add(esq[i]);
                    i++;
                }
                else
                {
                    resultado.Add(dir[j]);
                    j++;
                }
            }

            while (i < esq.Count) resultado.Add(esq[i++]);
            while (j < dir.Count) resultado.Add(dir[j++]);

            return resultado;
        }
        private void OrdenarPorPlacaInsertionSort()
        {
            for (int i = 1; i < _veiculos.Count; i++)
            {
                Veiculo chave = _veiculos[i];
                int j = i - 1;

                while (j >= 0 && string.Compare(_veiculos[j].Placa, chave.Placa, StringComparison.Ordinal) > 0)
                {
                    _veiculos[j + 1] = _veiculos[j];
                    j--;
                }
                _veiculos[j + 1] = chave;
            }
        }
        public Veiculo BuscarPorPlacaBinaria(string placaAlvo)
        {
            placaAlvo = placaAlvo.Trim().ToUpper();
            OrdenarPorPlacaInsertionSort();

            int inicio = 0;
            int fim = _veiculos.Count - 1;

            while (inicio <= fim)
            {
                int meio = (inicio + fim) / 2;
                int comparacao = string.Compare(_veiculos[meio].Placa, placaAlvo, StringComparison.Ordinal);

                if (comparacao == 0)
                    return _veiculos[meio];
                else if (comparacao < 0)
                    inicio = meio + 1;
                else
                    fim = meio - 1;
            }

            return null;
        }

        public List<Veiculo> BuscarPorModeloSequencial(string termoModelo)
        {
            List<Veiculo> encontrados = new List<Veiculo>();
            string termo = termoModelo.Trim().ToLower();

            for (int i = 0; i < _veiculos.Count; i++)
            {
                if (_veiculos[i].Modelo.ToLower().Contains(termo))
                {
                    encontrados.Add(_veiculos[i]);
                }
            }

            return encontrados;
        }
        public List<Veiculo> SelecionarPorCategoriaEDiaria(string categoria, double diariaMaxima)
        {
            List<Veiculo> selecionados = new List<Veiculo>();
            string catFiltro = categoria.Trim().ToLower();

            for (int i = 0; i < _veiculos.Count; i++)
            {
                Veiculo v = _veiculos[i];
                bool mesmaCategoria = v.Categoria.ToLower() == catFiltro;
                bool dentroDoOrcamento = v.Diaria <= diariaMaxima;

                if (v.Disponivel && mesmaCategoria && dentroDoOrcamento)
                {
                    selecionados.Add(v);
                }
            }

            return selecionados;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            FrotaLinear frota = new FrotaLinear();
            InicializarFrota(frota);

            int opcao = -1;
            while (opcao != 0)
            {
                Console.WriteLine("\n=====================================================================");
                Console.WriteLine("   SISTEMA DE GESTÃO DE LOCADORA DE CARROS - ESTRUTURAS LINEARES");
                Console.WriteLine("   UNISAPIENS | Engenharia da Computação");
                Console.WriteLine("=====================================================================");
                Console.WriteLine("1. Listar toda a frota");
                Console.WriteLine("2. Cadastrar novo veículo");
                Console.WriteLine("3. [ORDENAÇÃO - Parâmetro 1] Ordenar por Diária (QuickSort)");
                Console.WriteLine("4. [ORDENAÇÃO - Parâmetro 2] Ordenar por Ano (MergeSort)");
                Console.WriteLine("5. [BUSCA - Parâmetro 1] Buscar por Placa (Busca Binária)");
                Console.WriteLine("6. [BUSCA - Parâmetro 2] Buscar por Modelo (Busca Sequencial)");
                Console.WriteLine("7. [SELEÇÃO - 2 Parâmetros] Filtrar por Categoria + Diária Máxima");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Entrada inválida! Digite um número inteiro.");
                    continue;
                }

                Console.WriteLine();
                switch (opcao)
                {
                    case 1:
                        ExibirLista(frota.ObterTodos(), "FROTA COMPLETA");
                        break;

                    case 2:
                        CadastrarVeiculo(frota);
                        break;

                    case 3:
                        frota.OrdenarPorDiariaQuickSort();
                        ExibirLista(frota.ObterTodos(), "FROTA ORDENADA POR DIÁRIA (QUICKSORT - CRESCENTE)");
                        break;

                    case 4:
                        frota.OrdenarPorAnoMergeSort();
                        ExibirLista(frota.ObterTodos(), "FROTA ORDENADA POR ANO (MERGESORT - DECRESCENTE)");
                        break;

                    case 5:
                        Console.Write("Digite a placa exata (ex: ABC1D23): ");
                        string placa = Console.ReadLine() ?? "";
                        Veiculo encontrado = frota.BuscarPorPlacaBinaria(placa);
                        if (encontrado != null)
                        {
                            Console.WriteLine("\nVeículo localizado via Busca Binária:");
                            Console.WriteLine(encontrado);
                        }
                        else
                        {
                            Console.WriteLine("\nNenhum veículo encontrado com essa placa.");
                        }
                        break;

                    case 6:
                        Console.Write("Digite o modelo ou parte do nome (ex: Onix): ");
                        string modelo = Console.ReadLine() ?? "";
                        List<Veiculo> resultadosModelo = frota.BuscarPorModeloSequencial(modelo);
                        ExibirLista(resultadosModelo, $"RESULTADOS DA BUSCA SEQUENCIAL POR MODELO ('{modelo}')");
                        break;

                    case 7:
                        Console.Write("Informe a Categoria (Hatch, Sedan, SUV): ");
                        string cat = Console.ReadLine() ?? "";
                        Console.Write("Informe o valor máximo da diária (R$): ");
                        if (double.TryParse(Console.ReadLine(), out double maxDiaria))
                        {
                            List<Veiculo> selecionados = frota.SelecionarPorCategoriaEDiaria(cat, maxDiaria);
                            ExibirLista(selecionados, $"SELEÇÃO: DISPONÍVEIS | CATEGORIA: {cat.ToUpper()} | ATÉ R$ {maxDiaria:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Valor de diária inválido.");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Encerrando o sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inexistente.");
                        break;
                }
            }
        }

        static void InicializarFrota(FrotaLinear frota)
        {
            frota.Adicionar(new Veiculo("ABC1D23", "Chevrolet Onix", "Hatch", 2023, 115.00, true));
            frota.Adicionar(new Veiculo("XYZ9K88", "Toyota Corolla", "Sedan", 2024, 240.00, true));
            frota.Adicionar(new Veiculo("JKL4M56", "Jeep Compass", "SUV", 2022, 290.00, false));
            frota.Adicionar(new Veiculo("QWE7R12", "Hyundai HB20", "Hatch", 2024, 125.00, true));
            frota.Adicionar(new Veiculo("MNO3P45", "Honda Civic", "Sedan", 2021, 210.00, true));
            frota.Adicionar(new Veiculo("RTY6U78", "Fiat Pulse", "SUV", 2023, 195.00, true));
            frota.Adicionar(new Veiculo("GHJ2V90", "Volkswagen Polo", "Hatch", 2022, 110.00, false));
            frota.Adicionar(new Veiculo("BNM8C34", "Nissan Kicks", "SUV", 2024, 205.00, true));
        }

        static void CadastrarVeiculo(FrotaLinear frota)
        {
            Console.Write("Placa: ");
            string placa = Console.ReadLine() ?? "";
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine() ?? "";
            Console.Write("Categoria (Hatch/Sedan/SUV): ");
            string categoria = Console.ReadLine() ?? "";

            Console.Write("Ano: ");
            if (!int.TryParse(Console.ReadLine(), out int ano))
            {
                Console.WriteLine("Ano inválido. Cadastro cancelado.");
                return;
            }

            Console.Write("Valor da Diária (R$): ");
            if (!double.TryParse(Console.ReadLine(), out double diaria))
            {
                Console.WriteLine("Valor inválido. Cadastro cancelado.");
                return;
            }

            frota.Adicionar(new Veiculo(placa, modelo, categoria, ano, diaria, true));
            Console.WriteLine("Veículo cadastrado com sucesso na estrutura linear!");
        }

        static void ExibirLista(List<Veiculo> lista, string titulo)
        {
            Console.WriteLine($"--- {titulo} ({lista.Count} registro(s)) ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("Nenhum registro encontrado para os critérios informados.");
                return;
            }

            foreach (var v in lista)
            {
                Console.WriteLine(v);
            }
        }
    }
}
