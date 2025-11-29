/*using System;
using System.Collections.Generic;

public class List
{

    public static void Main(string[] args)
    {
        int i = 0;

        List<string> Compras = new List<string>();

        while (i == 0)
        {

            Console.WriteLine("Insira a ação desejada: 1 - Adicionar itens; 2 - Remover; 3 - Listar itens; 4 - Quantidade de itens; 5 - Sair ");
            string acaoUsuario = Console.ReadLine();
            if (acaoUsuario == "1")
            {

                Console.WriteLine("Qual item deseja adicionar?");
                string produtoAdicional = Console.ReadLine();
                Compras.Add(produtoAdicional);
            }
            else if (acaoUsuario == "2")
            {

                if (Compras.Count > 0)
                {

                    Console.WriteLine("Qual item deseja remover? ");
                    string produtoRemovido = Console.ReadLine();
                    Compras.Remove(produtoRemovido);

                }
                else
                {

                    Console.WriteLine("Não tem produto para ser removido.");

                }
            }
            else if (acaoUsuario == "3")
            {

                foreach (string Compra in Compras)
                {

                    Console.WriteLine($"- {Compra}");

                }

            }
            else if (acaoUsuario == "4")
            {

                Console.WriteLine($"Numero de itens: {Compras.Count}");

            }
            else if (acaoUsuario == "5")
            {

                i = 1;

                Console.WriteLine("A lista foi fechada. ");

            }

        }

    }


}



using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> catalogo = new Dictionary<int, string>();
        string opcao = "";

        while (opcao != "sair")
        {
            Console.WriteLine("1 - Adicionar produto");
            Console.WriteLine("2 - Buscar produto por código");
            Console.WriteLine("3 - Listar todos os produtos");
            Console.WriteLine("sair - Encerrar");
            Console.Write("Escolha uma opção: ");
            opcao = Console.ReadLine().ToLower();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o código do produto (int): ");
                    if (!int.TryParse(Console.ReadLine(), out int codigo))
                    {
                        Console.WriteLine("Código inválido! Digite um número inteiro.");
                        break;
                    }

                    if (catalogo.ContainsKey(codigo))
                    {
                        Console.WriteLine("Este código já existe no catálogo!");
                        break;
                    }

                    Console.Write("Digite o nome do produto: ");
                    string nome = Console.ReadLine();

                    catalogo.Add(codigo, nome);
                    Console.WriteLine("Produto adicionado com sucesso!");
                    break;

                case "2":
                    Console.Write("Digite o código do produto para buscar: ");
                    if (!int.TryParse(Console.ReadLine(), out int codBusca))
                    {
                        Console.WriteLine("Código inválido!");
                        break;
                    }

                    if (catalogo.TryGetValue(codBusca, out string nomeProduto))
                    {
                        Console.WriteLine($"Produto encontrado: {nomeProduto}");
                    }
                    else
                    {
                        Console.WriteLine("Produto não encontrado.");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n=== Produtos Cadastrados ===");

                    if (catalogo.Count == 0)
                    {
                        Console.WriteLine("(Nenhum produto cadastrado)");
                    }
                    else
                    {
                        foreach (var item in catalogo)
                        {
                            Console.WriteLine($"Código: {item.Key} | Produto: {item.Value}");
                        }
                    }
                    break;

                case "sair":
                    Console.WriteLine("Encerrando...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}



using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<int> numerosUnicos = new HashSet<int>();
        int numero = -1;

        Console.WriteLine("Digite números inteiros (0 para parar):");

        while (numero != 0)
        {
            Console.Write("Número: ");

            if (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Entrada inválida! Digite um número inteiro.");
                continue;
            }

            if (numero == 0)
                break;

            if (numerosUnicos.Add(numero))
            {
                Console.WriteLine("Número adicionado!");
            }
            else
            {
                Console.WriteLine("Número já digitado (ignorado).");
            }
        }

        Console.WriteLine("\n=== Números Únicos Digitados ===");

        if (numerosUnicos.Count == 0)
        {
            Console.WriteLine("(Nenhum número foi digitado)");
        }
        else
        {
            foreach (int n in numerosUnicos)
            {
                Console.WriteLine(n);
            }
        }
    }
}



using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<string> fila = new Queue<string>();
        string opcao = "";

        while (opcao != "sair")
        {
            Console.WriteLine("1 - Adicionar cliente");
            Console.WriteLine("2 - Atender próximo cliente");
            Console.WriteLine("3 - Ver quantidade de clientes na fila");
            Console.WriteLine("sair - Encerrar");
            Console.Write("Escolha uma opção: ");
            opcao = Console.ReadLine().ToLower();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o nome do cliente: ");
                    string nome = Console.ReadLine();
                    fila.Enqueue(nome);
                    Console.WriteLine("Cliente adicionado à fila!");
                    break;

                case "2":
                    if (fila.Count == 0)
                    {
                        Console.WriteLine("A fila está vazia. Nenhum cliente para atender.");
                    }
                    else
                    {
                        string proximo = fila.Dequeue();
                        Console.WriteLine($"Atendendo: {proximo}");
                    }
                    break;

                case "3":
                    Console.WriteLine($"Clientes na fila: {fila.Count}");
                    break;

                case "sair":
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}



using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Digite uma palavra: ");
        string palavra = Console.ReadLine();

        Stack<char> pilha = new Stack<char>();

        foreach (char c in palavra)
        {
            pilha.Push(c);
        }

        string invertida = "";

        while (pilha.Count > 0)
        {
            invertida += pilha.Pop();
        }

        Console.WriteLine($"Palavra invertida: {invertida}");
    }
}