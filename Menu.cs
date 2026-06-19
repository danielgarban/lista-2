using System;


public class Menu
{
    public static void Exibir()
    {
        int opcao;


        do
        {
            Console.Clear();


            Console.WriteLine("===== MENU PRINCIPAL =====");
            Console.WriteLine("1 - Verificação de idade para entrada em evento");
            Console.WriteLine("2 - Situação final do estudante");
            Console.WriteLine("3 - Classificação de temperatura ambiente");
            Console.WriteLine("4 - Cálculo de compra com desconto");
            Console.WriteLine("5 - Verificação de meta de produtividade");
            Console.WriteLine("6 - Classificação por faixa etária");
            Console.WriteLine("7 - Maior valor entre dois números");
            Console.WriteLine("8 - Maior valor entre três números");
            Console.WriteLine("9 - Identificação de número par ou ímpar");
            Console.WriteLine("10 - Cálculo de passagem por idade");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");


            opcao = int.Parse(Console.ReadLine());


            Console.Clear();


            switch (opcao)
        {
                case 1:
                    AtividadesCondicionais.Atividade01();
                    break;


                case 2:
                    AtividadesCondicionais.Atividade02();
                    break;


                case 3:
                    AtividadesCondicionais.Atividade03();
                    break;
  case 0:
                    Console.WriteLine("Programa encerrado.");
                    break;


                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }


            if (opcao != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }


        } while (opcao != 0);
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
