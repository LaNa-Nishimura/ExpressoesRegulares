using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
static void Main()
{
string[] linhas = File.ReadAllLines("entrada.txt");

    for (int i = 0; i < linhas.Length; i++)
    {
        string linha = linhas[i];
        int numeroLinha = i + 1;

        Procurar("Nome do aluno", linha,
            @"(?<=Aluno:\s)[A-ZÁÀÂÃÉÊÍÓÔÕÚÇ][a-záàâãéêíóôõúç]+(?:\s+[A-ZÁÀÂÃÉÊÍÓÔÕÚÇ][a-záàâãéêíóôõúç]+)+",
            numeroLinha);

        Procurar("CEP", linha,
            @"\b\d{5}-?\d{3}\b", numeroLinha);

        Procurar("E-mail", linha,
            @"\b[\w.%+-]+@[\w.-]+\.(?:com\.br|br)\b",
            numeroLinha);

        Procurar("CPF", linha,
            @"\b\d{3}\.?\d{3}\.?\d{3}-?\d{2}\b",
            numeroLinha);

        Procurar("CNPJ", linha,
            @"\b\d{2}\.?\d{3}\.?\d{3}/?\d{4}-?\d{2}\b",
            numeroLinha);

        Procurar("Telefone de SC", linha,
            @"\(?4[124789]\)?[\s-]?9?\d{4}[\s-]?\d{4}",
            numeroLinha);

        Procurar("Placa antiga", linha,
            @"\b[A-Z]{3}-?[0-9]{4}\b",
            numeroLinha);

        Procurar("Placa Mercosul", linha,
            @"\b[A-Z]{3}[0-9][A-Z][0-9]{2}\b",
            numeroLinha);
    }
}

static void Procurar(string tipo, string texto, string padrao, int linha)
{
    MatchCollection resultados =
        Regex.Matches(texto, padrao, RegexOptions.IgnoreCase);

    foreach (Match resultado in resultados)
    {
        if (tipo == "Nome do aluno")
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------");
        }

        Console.WriteLine(
            tipo + ": " + resultado.Value +
            " | Linha: " + linha);
    }
}

}