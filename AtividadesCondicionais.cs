public class AtividadesCondicionais
{
public static void Atividade01()
    {
        
        Console.WriteLine("Informe a idade do visitante:");

        
        int idade = int.Parse(Console.ReadLine()!);

        
        if (idade >= 16)
        {
            Console.WriteLine("Entrada liberada.");
        }
        else
        {
            Console.WriteLine("Entrada permitida somente com responsável.");
        }
    }
public static void Atividade02()
    {
       
        Console.WriteLine("Informe a nota final:");

        
        int nota = int.Parse(Console.ReadLine()!);

        
        if (nota >= 7)
        {
            Console.WriteLine("Estudante aprovado.");
        }
        else if (nota >= 5)
        {
            Console.WriteLine("Estudante em recuperação.");
        }
        else
        {
            Console.WriteLine("Estudante reprovado.");
        }

    }
 
 public static void Atividade03()
    {
         Console.WriteLine("Informe a temperatura atual:");

        int temperatura = int.Parse(Console.ReadLine()!);

        if (temperatura < 18)
        {
            Console.WriteLine("Ambiente frio.");
        }
        else if (temperatura <= 26)
        {
            Console.WriteLine("Ambiente confortável.");
        }
        else
        {
            Console.WriteLine("Ambiente quente.");
        }

    }

    public static void Atividade04()
    {
        Console.WriteLine("Informe o valor total da compra:");

        int valorCompra = int.Parse(Console.ReadLine()!);

        int desconto;
        int valorFinal;

        if (valorCompra >= 200)
        {
            desconto = (int)(valorCompra * 0.10);
        }
        else
        {
            desconto = 0;
        }

        valorFinal = valorCompra - desconto;

        Console.WriteLine("Valor original: R$ " + valorCompra);
        Console.WriteLine("Desconto aplicado: R$ " + desconto);
        Console.WriteLine("Valor final: R$ " + valorFinal);
    }

    public static void Atividade05()
    {
        Console.WriteLine("Informe a quantidade de tarefas concluídas:");

        int tarefas = int.Parse(Console.ReadLine()!);

        if (tarefas >= 50)
        {
            Console.WriteLine("Meta atingida.");
            Console.WriteLine("Tarefas concluídas: " + tarefas);
        }
        else
        {
            int faltaram = 50 - tarefas;

            Console.WriteLine("Meta não atingida.");
            Console.WriteLine("Faltaram " + faltaram + " tarefas.");
        }
    }

    public static void Atividade06()
    {
       Console.WriteLine("Informe a idade:");

        int idade = int.Parse(Console.ReadLine()!);

        if (idade <= 11)
        {
            Console.WriteLine("Faixa etária: criança.");
        }
        else if (idade <= 17)
        {
            Console.WriteLine("Faixa etária: adolescente.");
        }
        else if (idade <= 59)
        {
            Console.WriteLine("Faixa etária: adulto.");
        }
        else
        {
            Console.WriteLine("Faixa etária: idoso.");
        }
    }


    public static void Atividade07()
    {
        Console.WriteLine("Informe o primeiro número:");
        int numero1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Informe o segundo número:");
        int numero2 = int.Parse(Console.ReadLine()!);

        if (numero1 > numero2)
        {
            Console.WriteLine("O primeiro número é maior.");
        }
        else if (numero2 > numero1)
        {
            Console.WriteLine("O segundo número é maior.");
        }
        else
        {
            Console.WriteLine("Os números são iguais.");
        }
    }


    public static void Atividade08()
    {
        
        Console.WriteLine("Informe a primeira pontuação:");
        int pontuacao1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Informe a segunda pontuação:");
        int pontuacao2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Informe a terceira pontuação:");
        int pontuacao3 = int.Parse(Console.ReadLine()!);

        if (pontuacao1 == pontuacao2 && pontuacao2 == pontuacao3)
        {
            Console.WriteLine("As três pontuações são iguais.");
        }
        else if (pontuacao1 >= pontuacao2 && pontuacao1 >= pontuacao3)
        {
            Console.WriteLine("Maior pontuação: " + pontuacao1);
        }
        else if (pontuacao2 >= pontuacao1 && pontuacao2 >= pontuacao3)
        {
            Console.WriteLine("Maior pontuação: " + pontuacao2);
        }
        else
        {
            Console.WriteLine("Maior pontuação: " + pontuacao3);
        }
    }


    public static void Atividade09()
    {
        
        Console.WriteLine("Informe um número inteiro:");

        int numero = Convert.ToInt32(Console.ReadLine());

        if (numero % 2 == 0)
        {
            Console.WriteLine("O número informado é par.");
        }
        else
        {
            Console.WriteLine("O número informado é ímpar.");
        }
    }


    public static void Atividade10()
    {
        Console.WriteLine("Informe a idade do passageiro:");
        int idade = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o valor normal da passagem:");
        double valorPassagem = Convert.ToDouble(Console.ReadLine());

        double valorPagar;

        if (idade <= 5)
        {
            valorPagar = 0;
        }
        else if (idade >= 60)
        {
            valorPagar = valorPassagem / 2;
        }
        else
        {
            valorPagar = valorPassagem;
        }

        Console.WriteLine("Valor normal da passagem: R$ " + valorPassagem);
        Console.WriteLine("Valor a pagar: R$ " + valorPagar);
    
    }
}
public class AtividadesRepeticao
{
    public static void Atividade11()
    {
        
        Console.WriteLine("Informe o número final da contagem:");

        int numeroFinal = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= numeroFinal; i++)
        {
            Console.WriteLine(i);
        }
    }


    public static void Atividade12()
    {
        
        Console.WriteLine("Informe o número inicial da contagem regressiva:");

        int numero = Convert.ToInt32(Console.ReadLine());

        for (int i = numero; i >= 0; i--)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Fim da contagem.");
    }


    public static void Atividade13()
    {
        
         Console.WriteLine("Informe o número da tabuada:");

        int numero = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(numero + " * " + i + " = " + (numero * i));
        }
    }


    public static void Atividade14()
    {
        Console.WriteLine("Informe o primeiro valor:");
        int valor1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o segundo valor:");
        int valor2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o terceiro valor:");
        int valor3 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o quarto valor:");
        int valor4 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o quinto valor:");
        int valor5 = Convert.ToInt32(Console.ReadLine());

        int soma = valor1 + valor2 + valor3 + valor4 + valor5;

        double media = soma / 5.0;

        Console.WriteLine("Soma dos valores: " + soma);
        Console.WriteLine("Média dos valores: " + media);
    
    }


    public static void Atividade15()
    {
        int positivos = 0;
        int negativos = 0;
        int zeros = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Informe um número:");

            int numero = Convert.ToInt32(Console.ReadLine());

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                zeros++;
            }
        }

        Console.WriteLine("Quantidade de positivos: " + positivos);
        Console.WriteLine("Quantidade de negativos: " + negativos);
        Console.WriteLine("Quantidade de zeros: " + zeros);
    
    }


    public static void Atividade16()
    {
        const int senhaCorreta = 1234;

        Console.WriteLine("Digite a senha numérica para acesso:");

        int senha = Convert.ToInt32(Console.ReadLine());

        if (senha == senhaCorreta)
        {
            Console.WriteLine("Acesso permitido.");
        }
        else
        {
            Console.WriteLine("Acesso negado. Senha incorreta.");
        }
    }


    public static void Atividade17()
    {
      
        int nota;

        Console.WriteLine("Informe uma nota de 0 a 10:");
        nota = Convert.ToInt32(Console.ReadLine());

        while (nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida. Informe novamente.");
            nota = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Nota registrada: " + nota);
    
    }


    public static void Atividade18()
    { 
        int quantidadeClientes;
        int tempoAtendimento;
        int tempoTotal = 0;
        int tempoMedio;

        Console.WriteLine("Informe a quantidade de clientes atendidos:");
        quantidadeClientes = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= quantidadeClientes; i++)
        {
            Console.WriteLine("Informe o tempo do atendimento:");
            tempoAtendimento = Convert.ToInt32(Console.ReadLine());

            tempoTotal = tempoTotal + tempoAtendimento;
        }

        tempoMedio = tempoTotal / quantidadeClientes;

        Console.WriteLine("Tempo total de atendimento: " + tempoTotal + " minutos");
        Console.WriteLine("Tempo médio por cliente: " + tempoMedio + " minutos");
    }
}
public class AtividadesSistemas
{
    public static void Atividade19()
    {
        int saldo;
        int operacao;
        int valor;

        Console.WriteLine("Informe o saldo inicial:");
        saldo = Convert.ToInt32(Console.ReadLine());

        operacao = 0;

        while (operacao != 3)
        {
            Console.WriteLine("Escolha a operação:");
            Console.WriteLine("1 - Entrada de dinheiro");
            Console.WriteLine("2 - Saída de dinheiro");
            Console.WriteLine("3 - Encerrar");

            operacao = Convert.ToInt32(Console.ReadLine());

            if (operacao == 1)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                valor = Convert.ToInt32(Console.ReadLine());

                saldo = saldo + valor;

                Console.WriteLine("Entrada registrada. Saldo atual: R$ " + saldo);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                valor = Convert.ToInt32(Console.ReadLine());

                if (valor <= saldo)
                {
                    saldo = saldo - valor;
                    Console.WriteLine("Saída registrada. Saldo atual: R$ " + saldo);
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente.");
                }
            }
            else if (operacao == 3)
            {
                Console.WriteLine("Saldo final: R$ " + saldo);
            }
            else
            {
                Console.WriteLine("Operação inválida.");
            }
        }
    }


    public static void Atividade20()
    {
        int estoque;
        int operacao;
        int quantidade;

        Console.WriteLine("Informe a quantidade inicial em estoque:");
        estoque = Convert.ToInt32(Console.ReadLine());

        operacao = 0;

        while (operacao != 4)
        {
            Console.WriteLine("\nEscolha a operação:");
            Console.WriteLine("1 - Entrada de produtos");
            Console.WriteLine("2 - Saída de produtos");
            Console.WriteLine("3 - Consultar estoque");
            Console.WriteLine("4 - Encerrar");

            operacao = Convert.ToInt32(Console.ReadLine());

            if (operacao == 1)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                quantidade = Convert.ToInt32(Console.ReadLine());

                estoque = estoque + quantidade;

                Console.WriteLine("Entrada registrada. Estoque atual: " + estoque);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                quantidade = Convert.ToInt32(Console.ReadLine());

                if (quantidade <= estoque)
                {
                    estoque = estoque - quantidade;

                    Console.WriteLine("Saída registrada. Estoque atual: " + estoque);
                }
                else
                {
                    Console.WriteLine("Quantidade insuficiente em estoque.");
                }
            }
            else if (operacao == 3)
            {
                Console.WriteLine("Estoque atual: " + estoque);
            }
            else if (operacao == 4)
            {
                Console.WriteLine("Estoque final: " + estoque);
            }
            else
            {
                Console.WriteLine("Operação inválida.");
            }
        }
    }    
}
