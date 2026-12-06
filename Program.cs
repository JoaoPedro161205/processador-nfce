using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        string pasta = "xmls";

        List<string> arquivos = ProcessarPasta(pasta);

        List<NotaValida> notasValidas = new List<NotaValida>();

        foreach (string arquivo in arquivos)
        {
            NotaValida nota = ValidarXml(arquivo);

            if (nota != null)
            {
                notasValidas.Add(nota);
            }
        }

        string json = GerarJson(notasValidas);

        Console.WriteLine(json);
        File.WriteAllText("resultado.json", json);
    }

    static List<string> ProcessarPasta(string caminhoPasta)
    {
        List<string> arquivosXml = new List<string>();

        if (!Directory.Exists(caminhoPasta))
        {
            Console.WriteLine("Pasta nao encontrada: " + caminhoPasta);
            return arquivosXml;
        }

        string[] todosArquivos = Directory.GetFiles(caminhoPasta);

        foreach (string arquivo in todosArquivos)
        {
            if (arquivo.ToLower().EndsWith(".xml"))
            {
                arquivosXml.Add(arquivo);
            }
        }

        return arquivosXml;
    }

    static NotaValida ValidarXml(string caminhoArquivo)
    {
        try
        {
            XDocument documento = XDocument.Load(caminhoArquivo);
            XNamespace ns = "http://www.portalfiscal.inf.br/nfe";

            XElement infNFe = null;

            foreach (XElement elemento in documento.Descendants(ns + "infNFe"))
            {
                infNFe = elemento;
                break;
            }

            if (infNFe == null)
            {
                return null;
            }

            XAttribute atributoId = infNFe.Attribute("Id");

            if (atributoId == null)
            {
                return null;
            }

            string chave = atributoId.Value;

            if (chave.StartsWith("NFe"))
            {
                chave = chave.Substring(3);
            }

            XElement ide = infNFe.Element(ns + "ide");

            if (ide == null)
            {
                return null;
            }

            XElement mod = ide.Element(ns + "mod");

            if (mod == null)
            {
                return null;
            }

            if (mod.Value != "65")
            {
                return null;
            }

            XElement total = infNFe.Element(ns + "total");

            if (total == null)
            {
                return null;
            }

            XElement icmsTot = total.Element(ns + "ICMSTot");

            if (icmsTot == null)
            {
                return null;
            }

            XElement vNF = icmsTot.Element(ns + "vNF");

            if (vNF == null)
            {
                return null;
            }

            decimal credito = decimal.Parse(vNF.Value, CultureInfo.InvariantCulture);

            NotaValida nota = new NotaValida();
            nota.Chave = chave;
            nota.CreditoDisponivel = credito;

            return nota;
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro ao ler o arquivo " + caminhoArquivo + ": " + erro.Message);
            return null;
        }
    }

    static string GerarJson(List<NotaValida> notas)
    {
        JsonSerializerOptions opcoes = new JsonSerializerOptions();
        opcoes.WriteIndented = true;

        string json = JsonSerializer.Serialize(notas, opcoes);

        return json;
    }
}

class NotaValida
{
    public string Chave { get; set; }
    public decimal CreditoDisponivel { get; set; }
}
