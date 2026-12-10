# 🧾 Juntar XML (MDF-e) em C#

Ferramenta de console em **C# (.NET Framework)** que **une dois arquivos XML em um só**, usando como exemplo o **MDF-e** (Manifesto Eletrônico de Documentos Fiscais).

## 💡 Problema que resolve

Depois que um MDF-e é autorizado pela SEFAZ, o XML do manifesto e o XML da autorização (`protMDFe`) costumam ficar em arquivos separados. Para guardar ou enviar o documento completo é preciso montar o **XML de distribuição (`mdfeProc`)**, juntando os dois.

## ⚙️ Como funciona

1. Carrega o XML do MDF-e e o XML de autorização com `XmlDocument`
2. Localiza a tag `<protMDFe>` via XPath (`SelectSingleNode`)
3. Cria o elemento raiz `<mdfeProc>` com o namespace `http://www.portalfiscal.inf.br/mdfe`
4. Importa os dois nós para o novo documento (`ImportNode`)
5. Salva o novo arquivo XML

A mesma lógica pode ser adaptada para outros documentos fiscais (NF-e, CT-e) trocando as tags e o namespace.

## ▶️ Como executar

1. Clone o repositório e abra a solução da pasta `Juntar_2_XML` no **Visual Studio**
2. Em `Program.cs`, ajuste os caminhos dos arquivos de entrada e de saída
3. Execute com **F5**

## 🛠️ Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-512BD4?style=flat&logo=dotnet&logoColor=white)
![XML](https://img.shields.io/badge/XML-005FAD?style=flat&logo=xml&logoColor=white)
