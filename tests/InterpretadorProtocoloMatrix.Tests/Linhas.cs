using System;
using System.Text;

namespace InterpretadorProtocoloMatrix.Tests
{
    /// <summary>
    /// Monta linhas sintéticas de largura fixa a partir de posições 1-based, como no layout do protocolo.
    /// </summary>
    internal static class Linhas
    {
        /// <summary>Windows-1252 nos dois alvos; no .NET moderno só existe via CodePagesEncodingProvider.</summary>
        public static Encoding Windows1252 { get; } =
#if NETFRAMEWORK
            Encoding.GetEncoding(1252);
#else
            CodePagesEncodingProvider.Instance.GetEncoding(1252);
#endif

        public static string Montar(int largura, params (int posicao, string valor)[] campos)
        {
            var linha = new string(' ', largura).ToCharArray();

            foreach (var (posicao, valor) in campos)
            {
                if (posicao - 1 + valor.Length > largura)
                    throw new ArgumentException($"Campo na posição {posicao} passa da largura {largura}.");

                valor.CopyTo(0, linha, posicao - 1, valor.Length);
            }

            return new string(linha);
        }

        public static string Montar(params (int posicao, string valor)[] campos) => Montar(250, campos);

        public static string Brancos(int n) => new string(' ', n);
    }
}
