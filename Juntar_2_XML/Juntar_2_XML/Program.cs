using System;
using System.IO;

namespace Juntar_2_XML
{
    class Program
    {
        // Uso:
        //   Juntar_2_XML <xml-do-documento> <xml-de-retorno> [arquivo-de-saida]
        //
        // Exemplo:
        //   Juntar_2_XML MDFe.xml Aut.xml MDFe-proc.xml
        //
        // CORREÇÃO: antes os caminhos eram fixos no código (C:\Users\adryan\Desktop\...),
        // o que obrigava a recompilar para cada arquivo e expunha o nome do usuário.
        static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Uso: Juntar_2_XML <xml-do-documento> <xml-de-retorno> [arquivo-de-saida]");
                Console.WriteLine("Ex.: Juntar_2_XML MDFe.xml Aut.xml MDFe-proc.xml");
                return 1;
            }

            string caminhoDocumento = args[0];
            string caminhoRetorno = args[1];
            string caminhoSaida = args.Length > 2
                ? args[2]
                : Path.Combine(
                    Path.GetDirectoryName(Path.GetFullPath(caminhoDocumento)) ?? ".",
                    Path.GetFileNameWithoutExtension(caminhoDocumento) + "-proc.xml");

            try
            {
                var documento = JuntadorXml.Carregar(caminhoDocumento);
                var retorno = JuntadorXml.Carregar(caminhoRetorno);

                var resultado = JuntadorXml.Juntar(documento, retorno);
                JuntadorXml.Salvar(resultado, caminhoSaida);

                Console.WriteLine($"Novo arquivo XML criado com sucesso: {caminhoSaida}");
                return 0;
            }
            catch (Exception ex)
            {
                // CORREÇÃO: antes, se a tag não fosse encontrada o programa terminava sem avisar nada,
                // e qualquer erro de leitura derrubava o programa com uma exceção não tratada.
                Console.Error.WriteLine($"Erro: {ex.Message}");
                return 2;
            }
        }
    }
}
