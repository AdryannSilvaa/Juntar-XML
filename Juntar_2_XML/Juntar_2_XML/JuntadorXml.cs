using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Juntar_2_XML
{
    /// <summary>
    /// Monta o XML de distribuição de um documento fiscal eletrônico
    /// (mdfeProc, nfeProc ou cteProc) a partir do XML assinado do documento
    /// e do XML de retorno/autorização que contém o protocolo (protMDFe, protNFe, protCTe).
    /// </summary>
    public static class JuntadorXml
    {
        private static readonly (string Documento, string Protocolo, string Processo)[] Tipos =
        {
            ("MDFe", "protMDFe", "mdfeProc"),
            ("NFe",  "protNFe",  "nfeProc"),
            ("CTe",  "protCTe",  "cteProc"),
        };

        public static XmlDocument Juntar(XmlDocument documento, XmlDocument retorno)
        {
            if (documento?.DocumentElement == null) throw new ArgumentException("XML do documento vazio.", nameof(documento));
            if (retorno?.DocumentElement == null) throw new ArgumentException("XML de retorno vazio.", nameof(retorno));

            foreach (var tipo in Tipos)
            {
                // CORREÇÃO: os XMLs fiscais usam o namespace http://www.portalfiscal.inf.br/...
                // Um XPath sem namespace ("//protMDFe") nunca encontra o nó nesses arquivos.
                // local-name() ignora o namespace e funciona nos dois casos.
                XmlElement doc = BuscarElemento(documento, tipo.Documento);
                if (doc == null) continue;

                XmlElement prot = BuscarElemento(retorno, tipo.Protocolo)
                    ?? throw new InvalidOperationException($"Tag <{tipo.Protocolo}> não encontrada no XML de retorno.");

                string ns = doc.NamespaceURI;
                // CORREÇÃO: a versão era fixa ("3.00"); agora vem do próprio protocolo/documento.
                string versao = prot.GetAttribute("versao");
                if (string.IsNullOrEmpty(versao))
                {
                    var inf = doc.FirstChild as XmlElement;
                    versao = inf?.GetAttribute("versao") ?? "";
                }

                var resultado = new XmlDocument { PreserveWhitespace = false };
                XmlElement proc = resultado.CreateElement(tipo.Processo, ns);
                if (!string.IsNullOrEmpty(versao)) proc.SetAttribute("versao", versao);
                resultado.AppendChild(proc);
                proc.AppendChild(resultado.ImportNode(doc, true));
                proc.AppendChild(resultado.ImportNode(prot, true));
                return resultado;
            }

            throw new InvalidOperationException("O XML do documento não é um MDF-e, NF-e ou CT-e reconhecido.");
        }

        public static void Salvar(XmlDocument xml, string caminho, bool omitirDeclaracao = true)
        {
            // CORREÇÃO: as XmlWriterSettings eram criadas mas não usadas (newXml.Save ignorava),
            // então a declaração XML não era removida. Agora o XmlWriter usa as configurações.
            var settings = new XmlWriterSettings
            {
                Indent = false, // XML fiscal não deve ser reindentado após assinado
                OmitXmlDeclaration = omitirDeclaracao,
                Encoding = new UTF8Encoding(false),
            };
            using var writer = XmlWriter.Create(caminho, settings);
            xml.Save(writer);
        }

        public static XmlDocument Carregar(string caminho)
        {
            if (!File.Exists(caminho)) throw new FileNotFoundException($"Arquivo não encontrado: {caminho}", caminho);
            var xml = new XmlDocument { PreserveWhitespace = true };
            xml.Load(caminho);
            return xml;
        }

        private static XmlElement BuscarElemento(XmlDocument xml, string nomeLocal)
        {
            if (xml.DocumentElement.LocalName == nomeLocal) return xml.DocumentElement;
            return xml.SelectSingleNode($"//*[local-name()='{nomeLocal}']") as XmlElement;
        }
    }
}
