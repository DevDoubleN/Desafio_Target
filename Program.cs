using desafio_dev.Class.Questao;

try
{
    bool continuar = true;
    Questao1 q1 = new Questao1();
    Questao2 q2 = new Questao2();
    Questao3 q3 = new Questao3();

    do
    {
        Console.WriteLine("******** Página inicial ********");
        Console.WriteLine("");
        Console.WriteLine("Lista de questões:");
        q1.Pergunta();
        Console.WriteLine("");

        q2.Pergunta();
        Console.WriteLine("");


        q3.Pergunta();
        Console.WriteLine("");

        Console.WriteLine("4 - Sair");
        Console.WriteLine("");

        Console.Write("Escolha uma das opções para visualizar a resposta: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int result))
        {
            Console.Clear();

            switch (result)
            {
                case 1:
                    Console.WriteLine("Resposta da questão 1:");
                    q1.Resposta();

                    break;
                case 2:
                    Console.WriteLine("Resposta da questão 2:");
                    q2.Resposta();

                    break;
                case 3:
                    Console.WriteLine("Resposta da questão 3:");
                    q3.Resposta();

                    break;
                case 4:
                    Console.WriteLine("Programa encerrado...");
                    continuar = false;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Opção inválida! Tente novamente...");
                    Console.WriteLine("");
                    Console.WriteLine("");

                    break;
            }
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Opção inválida! Tente novamente...");
            Console.WriteLine("");
            Console.WriteLine("");
        }
    }
    while (continuar);    
}
catch (Exception ex)
{
    Console.WriteLine($"Ocorreu um erro ao processar as respostas. \n Mensagem: {ex.Message} \n StackTrace: {ex.StackTrace}");
}