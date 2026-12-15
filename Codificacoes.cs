using System.Text;

namespace InterpretadorProtocoloMatrix
{
    /// <summary>
    /// Codificações fixas dos arquivos do protocolo, independentes da página de código do sistema.
    /// </summary>
    internal static class Codificacoes
    {
        /// <summary>
        /// Arquivos .ENV recebidos do MatrixConnect. Equivale ao Encoding.Default do .NET Framework num Windows em
        /// português, que era o que a leitura usava; no .NET moderno, Encoding.Default é UTF-8.
        /// </summary>
        public static Encoding Windows1252 { get; } =
#if NETFRAMEWORK
            Encoding.GetEncoding(1252);
#else
            CodePagesEncodingProvider.Instance.GetEncoding(1252);
#endif

        /// <summary>
        /// Arquivos .RCB gravados para o MatrixConnect.
        /// </summary>
        public static Encoding Iso88591 { get; } = Encoding.GetEncoding("ISO-8859-1");
    }
}
