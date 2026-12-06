# Processador de NFC-e / NF-e

Programa de console em C# que lê uma pasta de XMLs de notas fiscais eletrônicas, valida cada arquivo e exporta as notas válidas em JSON.

## O que faz

1. Procura todos os arquivos `.xml` da pasta `xmls/`
2. Lê cada XML com `System.Xml.Linq` e valida os campos da nota
3. Ignora arquivos inválidos ou incompletos, sem parar o processamento
4. Gera `resultado.json` com as notas válidas e mostra o resultado no console

## Como usar

```bash
# coloque seus XMLs em ./xmls
dotnet run
```

> Nenhuma nota real está incluída no repositório. Use XMLs de teste (homologação) ou os seus próprios.

## Stack

C# · .NET · LINQ to XML · System.Text.Json
