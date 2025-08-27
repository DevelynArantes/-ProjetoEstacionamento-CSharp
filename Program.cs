// See https://aka.ms/new-console-template for more information
using Projeto.NETDIO.Models;
List<string> listaString = new List<string>();

        // Adicionando valores
        listaString.Add("SP");
        listaString.Add("BA");
        listaString.Add("MA");

        // Laço for para exibir
        for (int contador = 0; contador < listaString.Count; contador++)
        {
            Console.WriteLine($"A posição {contador} - {listaString[contador]}");
        }
    