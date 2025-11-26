using desafio_dev.Class.Venda;
using System.Text.Json;

namespace desafio_dev.Class.Questao
{
    internal class Questao1 : Questao
    {
        public override void Pergunta()
        {
            Console.WriteLine("1 - Considerando que o json abaixo tem registros de vendas de um time comercial, faça um programa que leia os dados e calcule a comissão de cada vendedor.");
        }

        public override void Resposta()
        {
            try
            {
                VendaInput vendaInput = new VendaInput();
                var path = $"{Environment.CurrentDirectory}\\Input\\Vendas.json".Replace(@"\\", @"\");

                using (Stream stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    if (File.Exists(path) && stream.Length > 0)
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            string content = reader.ReadToEnd();

                            if (!string.IsNullOrEmpty(content)) vendaInput = JsonSerializer.Deserialize<VendaInput>(content);

                            if (vendaInput is null) Console.WriteLine("Dados inválidos!");

                            for (int x = 0; x < vendaInput.vendas.GroupBy(v => v.vendedor).Count(); x++)
                            {
                                double comissao = 0;

                                for (int y = 0; y < vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).Count(); y++)
                                {
                                    if (vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).ToList()[y].valor > 100.00 &&
                                        vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).ToList()[y].valor < 500.00)
                                    {
                                        comissao += vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).ToList()[y].valor * 0.01;
                                    }
                                    else if (vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).ToList()[y].valor >= 500.00)
                                    {
                                        comissao += vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).ToList()[y].valor * 0.05;
                                    }
                                }

                                Console.WriteLine($"Vendedor: {vendaInput.vendas.GroupBy(v => v.vendedor).ElementAt(x).FirstOrDefault().vendedor}, comissão: R$ {comissao.ToString("F2")}.");
                            }
                        }
                    }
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