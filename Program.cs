using System;
using System.Collections.Generic;

List<string> produtos = new List<string>();
string input;

Console.WriteLine("=== LISTA DE COMPRAS INTELIGENTE ===");
Console.WriteLine("Digite 'fim' para encerrar\n");

while (true)
{
    Console.Write("Digite o nome do produto: ");
    input = Console.ReadLine();

    if (input.ToLower() == "fim")
        break;

    produtos.Add(input);  
}

Console.WriteLine("\n=== PROCESSANDO LISTA ===");


produtos.Sort();

Console.WriteLine("\n=== PRODUTOS COM 'A' (ordem alfabética) ===");
bool encontrou = false;

foreach (string produto in produtos)  

    if (produto.ToUpper().StartsWith("A"))
    {
        Console.WriteLine($"- {produto}");
        encontrou = true;
    }

if (!encontrou)
    Console.WriteLine("Nenhum produto com 'A' encontrado!");

Console.ReadKey();m