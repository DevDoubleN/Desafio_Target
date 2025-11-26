namespace desafio_dev.Class.Questao
{
    internal class Questao3 : Questao
    {
        public override void Pergunta()
        {
            Console.WriteLine("3 - Faça um programa que a partir de um valor e de uma data de vencimento, calcule o valor dos juros na data de hoje considerando que a multa seja de 2,5% ao dia.");
        }

        public override void Resposta()
        {
            bool valorValido = true;

            do
            {
                Console.Write("Digite um valor: R$ ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double result))
                {
                    bool dataValida = true;

                    do
                    {
                        Console.Write("Digite uma data de vencimento (Ex: 25/11/2025): ");
                        input = Console.ReadLine();

                        if (DateTime.TryParse(input, out DateTime res))
                        {
                            dataValida = true;

                            if (res < DateTime.Today)
                            {
                                Console.WriteLine("");
                                Console.WriteLine($"Para o valor de R$ {result.ToString("F2")}, com vencimento em {res.ToString("dd/MM/yyyy")}, o valor total de juros na data de hoje é de R$ {(((result / 100) * 2.5) * (new TimeSpan(DateTime.Today.Ticks - res.Ticks).TotalDays)).ToString("F2")}.");
                                Console.WriteLine("");
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("A data de vencimento não gerou juros por atraso.");
                            }
                        }
                        else
                        {
                            dataValida = false;

                            Console.Clear();
                            Console.WriteLine("Data de vencimento digitada inválida!!!");
                            Console.WriteLine("");
                        }
                    }
                    while (dataValida);
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Valor digitado inválido!!!");
                    Console.WriteLine("");
                }

                Console.ReadLine();
                Console.Clear();
            }
            while (valorValido);
        }
    }
}