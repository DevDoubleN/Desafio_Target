using desafio_dev.Class.Estoque;
using System.Text.Json;

namespace desafio_dev.Class.Questao
{
    internal class Questao2 : Questao
    {
        public override void Pergunta()
        {
            Console.WriteLine("2 - Faça um programa onde eu possa lançar movimentações de estoque dos produtos que estão no json abaixo, dando entrada ou saída da mercadoria no meu depósito, onde cada movimentação deve ter:");
            Console.WriteLine("\t- Um número identificador único;");
            Console.WriteLine("\t- Uma descrição para identificar o tipo da movimentação realizada.");
            Console.WriteLine("E que ao final da movimentação me retorne a qtde final do estoque do produto movimentado.");
        }

        public override void Resposta()
        {
            try
            {
                EstoqueInput estoqueInput = new EstoqueInput();
                var path = $"{Environment.CurrentDirectory}\\Input\\Estoque.json".Replace(@"\\", @"\");

                using (Stream stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    if (File.Exists(path) && stream.Length > 0)
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            string content = reader.ReadToEnd();

                            if (!string.IsNullOrEmpty(content)) estoqueInput = JsonSerializer.Deserialize<EstoqueInput>(content);

                            if (estoqueInput is null) Console.WriteLine("Dados inválidos!");
                        }
                    }
                }

                if (estoqueInput.estoque.Any())
                {
                    bool continuar = true;
                    string inputCodigo = "";
                    int auxInput = 0;

                    do
                    {
                        Console.WriteLine("");
                        Console.WriteLine("Estoque atual:");
                        Console.WriteLine("");

                        for (int x = 0; x < estoqueInput.estoque.Count; x++)
                        {
                            Console.WriteLine($"Produto: {estoqueInput.estoque[x].codigoProduto} - {estoqueInput.estoque[x].descricaoProduto}");
                            Console.WriteLine($"Quantidade: {estoqueInput.estoque[x].estoque}");
                        }

                        Console.WriteLine("");
                        Console.WriteLine("");

                        Console.WriteLine("[1] - Entrada de mercadoria");
                        Console.WriteLine("[2] - Saída de mercadoria");
                        Console.WriteLine("[3] - Sair");
                        Console.WriteLine("");
                        Console.Write("Selecione uma opção: ");
                        string input = Console.ReadLine();

                        int aux = 0;
                        if (int.TryParse(input, out aux))
                        {
                            switch (aux)
                            {
                                case 1:
                                    Console.Write("Digite o código do produto que deseja dar entrada de mercadoria: ");
                                    inputCodigo = Console.ReadLine();
                                    auxInput = 0;

                                    if (int.TryParse(inputCodigo, out auxInput))
                                    {
                                        if (estoqueInput.estoque.Any(e => e.codigoProduto == auxInput))
                                        {
                                            Console.Write("Digite a quantidade que deseja adicionar ao estoque: ");
                                            string inputQtd = Console.ReadLine();
                                            int auxQtd = 0;

                                            if (int.TryParse(inputQtd, out auxQtd))
                                            {
                                                int qtdAnterior = estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque;
                                                estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque += auxQtd;

                                                Console.WriteLine("");
                                                Console.WriteLine("Entrada realizada com sucesso!");
                                                Console.WriteLine("");
                                                Console.WriteLine($"Produto: {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).codigoProduto} - {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).descricaoProduto}");
                                                Console.WriteLine($"Quantidade anterior: {qtdAnterior}");
                                                Console.WriteLine($"Quantidade atual: {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque}");
                                                Console.WriteLine("");
                                            }
                                            else
                                            {
                                                Console.WriteLine("Quantidade à adicionar digitada inválida!");
                                            }
                                        }
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine($"Não foi encontrado um produto com o código {auxInput} no estoque.");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Código do produto digitado inválido!");
                                    }
                                    break;
                                case 2:
                                    Console.Write("Digite o código do produto que deseja dar entrada de mercadoria: ");
                                    inputCodigo = Console.ReadLine();
                                    auxInput = 0;

                                    if (int.TryParse(inputCodigo, out auxInput))
                                    {
                                        if (estoqueInput.estoque.Any(e => e.codigoProduto == auxInput))
                                        {
                                            Console.Write("Digite a quantidade que deseja retirar do estoque: ");
                                            string inputQtd = Console.ReadLine();
                                            int auxQtd = 0;

                                            if (int.TryParse(inputQtd, out auxQtd))
                                            {
                                                int qtdAnterior = estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque;

                                                if (qtdAnterior - auxQtd < 0)
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine("Saída não realizada devido a quantidade insuficiente para retirada!");
                                                    Console.WriteLine($"Produto: {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).codigoProduto} - {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).descricaoProduto}");
                                                    Console.WriteLine($"Quantidade atual: {qtdAnterior}");
                                                    Console.WriteLine($"Quantidade desejada para retirada: {auxQtd}");
                                                    Console.WriteLine("");
                                                }
                                                else
                                                {

                                                    estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque -= auxQtd;

                                                    Console.Clear();
                                                    Console.WriteLine("Saída realizada com sucesso!");
                                                    Console.WriteLine("");
                                                    Console.WriteLine($"Produto: {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).codigoProduto} - {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).descricaoProduto}");
                                                    Console.WriteLine($"Quantidade anterior: {qtdAnterior}");
                                                    Console.WriteLine($"Quantidade atual: {estoqueInput.estoque.FirstOrDefault(e => e.codigoProduto == auxInput).estoque}");
                                                    Console.WriteLine("");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Quantidade à retirar digitada inválida!");
                                            }
                                        }
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine($"Não foi encontrado um produto com o código {auxInput} no estoque.");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Código do produto digitado inválido!");
                                    }

                                    break;
                                case 3:
                                    continuar = false; 
                                    break;
                                default:
                                    Console.Clear();
                                    Console.WriteLine("Opção inválida!!!");
                                    Console.WriteLine();
                                    break;
                            }
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Valor digitado inválido!");
                            Console.WriteLine();
                        }
                    }
                    while (continuar);
                }

                Console.ReadLine();
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro no processamento do arquivo! \n Mensagem: {ex.Message} \n StackTrace: {ex.StackTrace}");
            }
        }
    }
}