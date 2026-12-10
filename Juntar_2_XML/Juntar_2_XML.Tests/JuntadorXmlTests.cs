using System.Xml;
using Juntar_2_XML;
using Xunit;

namespace Juntar_2_XML.Tests;

public class JuntadorXmlTests
{
    private const string Ns = "http://www.portalfiscal.inf.br/mdfe";

    private static XmlDocument Xml(string conteudo)
    {
        var doc = new XmlDocument();
        doc.LoadXml(conteudo);
        return doc;
    }

    private static readonly string Mdfe =
        $"<MDFe xmlns=\"{Ns}\"><infMDFe versao=\"3.00\" Id=\"MDFe123\"><ide><cUF>35</cUF></ide></infMDFe></MDFe>";

    private static readonly string Retorno =
        $"<retConsReciMDFe xmlns=\"{Ns}\" versao=\"3.00\"><protMDFe versao=\"3.00\"><infProt><cStat>100</cStat></infProt></protMDFe></retConsReciMDFe>";

    [Fact]
    public void Junta_MDFe_e_protocolo_com_namespace_fiscal()
    {
        XmlDocument resultado = JuntadorXml.Juntar(Xml(Mdfe), Xml(Retorno));

        Assert.Equal("mdfeProc", resultado.DocumentElement.LocalName);
        Assert.Equal(Ns, resultado.DocumentElement.NamespaceURI);
        Assert.Equal("3.00", resultado.DocumentElement.GetAttribute("versao"));
        Assert.Equal("MDFe", resultado.DocumentElement.ChildNodes[0].LocalName);
        Assert.Equal("protMDFe", resultado.DocumentElement.ChildNodes[1].LocalName);
    }

    [Fact]
    public void Aceita_protocolo_como_raiz_do_arquivo_de_retorno()
    {
        string somenteProt = $"<protMDFe xmlns=\"{Ns}\" versao=\"3.00\"><infProt><cStat>100</cStat></infProt></protMDFe>";

        XmlDocument resultado = JuntadorXml.Juntar(Xml(Mdfe), Xml(somenteProt));

        Assert.Equal("protMDFe", resultado.DocumentElement.ChildNodes[1].LocalName);
    }

    [Fact]
    public void Junta_NFe_gerando_nfeProc()
    {
        const string nsNfe = "http://www.portalfiscal.inf.br/nfe";
        string nfe = $"<NFe xmlns=\"{nsNfe}\"><infNFe versao=\"4.00\" Id=\"NFe1\" /></NFe>";
        string prot = $"<retConsSitNFe xmlns=\"{nsNfe}\"><protNFe versao=\"4.00\"><infProt /></protNFe></retConsSitNFe>";

        XmlDocument resultado = JuntadorXml.Juntar(Xml(nfe), Xml(prot));

        Assert.Equal("nfeProc", resultado.DocumentElement.LocalName);
        Assert.Equal("4.00", resultado.DocumentElement.GetAttribute("versao"));
    }

    [Fact]
    public void Erro_claro_quando_nao_existe_protocolo()
    {
        string semProt = $"<retConsReciMDFe xmlns=\"{Ns}\"><cStat>105</cStat></retConsReciMDFe>";

        var ex = Assert.Throws<InvalidOperationException>(() => JuntadorXml.Juntar(Xml(Mdfe), Xml(semProt)));
        Assert.Contains("protMDFe", ex.Message);
    }

    [Fact]
    public void Salvar_omite_declaracao_xml()
    {
        XmlDocument resultado = JuntadorXml.Juntar(Xml(Mdfe), Xml(Retorno));
        string caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");

        JuntadorXml.Salvar(resultado, caminho);
        string conteudo = File.ReadAllText(caminho);
        File.Delete(caminho);

        Assert.StartsWith("<mdfeProc", conteudo);
    }
}
