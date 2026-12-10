# 🧾 Juntar XML (MDF-e, NF-e e CT-e) em C#

[![build-e-testes](https://github.com/AdryannSilvaa/Juntar-XML/actions/workflows/dotnet.yml/badge.svg)](https://github.com/AdryannSilvaa/Juntar-XML/actions/workflows/dotnet.yml)

Ferramenta de linha de comando em **C# (.NET 8)** que **une o XML do documento fiscal com o XML de autorização** e gera o XML de distribuição: `mdfeProc`, `nfeProc` ou `cteProc`.

## 💡 Problema que resolve

Depois que um MDF-e, uma NF-e ou um CT-e é autorizado pela SEFAZ, o XML assinado do documento e o protocolo de autorização (`protMDFe`, `protNFe`, `protCTe`) costumam ficar em arquivos separados. Para guardar, enviar ao destinatário ou importar em outro sistema é preciso o **XML de distribuição**, com os dois juntos.

## ⚙️ Como funciona

1. Carrega os dois arquivos com `XmlDocument`
2. Identifica o tipo de documento (MDF-e, NF-e ou CT-e)
3. Localiza o protocolo com XPath usando `local-name()`, que funciona com o namespace `http://www.portalfiscal.inf.br/...`
4. Cria o elemento raiz (`mdfeProc`/`nfeProc`/`cteProc`) com o mesmo namespace e a versão do protocolo
5. Importa os dois nós (`ImportNode`) e salva o arquivo sem reindentar, para não invalidar a assinatura

## ▶️ Como usar

```bash
cd Juntar_2_XML/Juntar_2_XML
dotnet run -- MDFe.xml Aut.xml MDFe-proc.xml
```

| Argumento | Descrição |
|---|---|
| `xml-do-documento` | XML assinado do MDF-e / NF-e / CT-e |
| `xml-de-retorno` | XML com o protocolo de autorização (retorno da SEFAZ ou o próprio `prot*`) |
| `arquivo-de-saida` | Opcional. Padrão: `<documento>-proc.xml` na mesma pasta |

## 🧪 Testes

```bash
dotnet test Juntar_2_XML/Juntar_2_XML.Tests
```

Os testes rodam no GitHub Actions a cada push.

## 🛠️ Correções feitas

- O XPath `//protMDFe` **não encontrava a tag** em XMLs reais, porque eles usam o namespace do portal fiscal. Agora a busca usa `local-name()`.
- As `XmlWriterSettings` eram criadas mas **não eram aplicadas**, então a declaração XML não era removida.
- Os caminhos ficavam fixos no código. Agora são passados por argumento.
- A versão `3.00` era fixa. Agora vem do próprio protocolo.
- Erros são exibidos com mensagem clara, em vez de derrubar o programa.
- O projeto foi migrado de .NET Framework para .NET 8 (multiplataforma) e as pastas `obj/` foram removidas do repositório.

## 🛠️ Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![XML](https://img.shields.io/badge/XML-005FAD?style=flat&logo=xml&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-testes-5E2750?style=flat)
