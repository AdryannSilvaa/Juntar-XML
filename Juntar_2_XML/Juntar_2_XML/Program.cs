using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Juntar_2_XML
{
    class Program
    {
        static void Main(string[] args)
        {
            // Carrega o XML principal (utilizado o documento fiscal MDF-e como exemplo)
            XmlDocument xmlDoc = new XmlDocument();
            string xmlFilePath = "C:\\Users\\adryan\\Desktop\\MDFe\\MDFe.xml";
            xmlDoc.Load(xmlFilePath);

            // Carrega o XML do protMDFe
            XmlDocument protMDFeDoc = new XmlDocument();
            string protMDFeFilePath = "C:\\Users\\adryan\\Desktop\\MDFe\\Aut.xml";
            protMDFeDoc.Load(protMDFeFilePath);

            // Encontra a tag <protMDFe> no XML do protMDFe (ajuste para tag que desejar)
            XmlNode protMDFeNode = protMDFeDoc.SelectSingleNode("//protMDFe");

            if (protMDFeNode != null)
            {
                // Cria um novo elemento mdfeProc com o namespace adequado
                XmlDocument newXml = new XmlDocument();
                XmlElement mdfeProc = newXml.CreateElement("mdfeProc", "http://www.portalfiscal.inf.br/mdfe");
                mdfeProc.SetAttribute("versao", "3.00");

                // Adiciona o elemento mdfeProc ao novo XML
                newXml.AppendChild(mdfeProc);

                // Cria um novo nó para o primeiro XML
                XmlNode importedXml1 = newXml.ImportNode(xmlDoc.DocumentElement, true);

                // Adiciona o nó do primeiro XML ao nó mdfeProc do novo XML
                mdfeProc.AppendChild(importedXml1);

                // Cria um novo nó para o segundo XML
                XmlNode importedXml2 = newXml.ImportNode(protMDFeNode, true);

                // Adiciona o nó do segundo XML ao nó mdfeProc do novo XML
                mdfeProc.AppendChild(importedXml2);

                // Salva o novo XML em um arquivo
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                settings.OmitXmlDeclaration = true; // Isso remove a declaração XML

                // Salva o novo arquivo XML
                string newXmlFilePath = "C:\\Users\\adryan\\Desktop\\MDFe\\new.xml";
                newXml.Save(newXmlFilePath);

                Console.WriteLine("Novo arquivo XML criado com sucesso.");
            }
        }
    }
}
