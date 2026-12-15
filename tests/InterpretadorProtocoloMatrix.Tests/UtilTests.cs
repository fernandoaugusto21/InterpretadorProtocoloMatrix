using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace InterpretadorProtocoloMatrix.Tests
{
    public class UtilTests
    {
        [Theory]
        [InlineData("ABC", 5, false, "ABC  ")]
        [InlineData("ABC", 5, true, "  ABC")]
        [InlineData("ABCDEF", 5, false, "ABCDE")]
        [InlineData("ABCDEF", 5, true, "ABCDE")]
        [InlineData("", 3, false, "   ")]
        [InlineData(null, 3, true, "   ")]
        public void NormalizeProperty_completa_ou_trunca(string entrada, int largura, bool direita, string esperado)
        {
            Assert.Equal(esperado, entrada.NormalizeProperty(largura, direita));
        }

        [Fact]
        public void OneBasedSubString_conta_a_partir_de_1()
        {
            Assert.Equal("BCD", "ABCDEF".OneBasedSubString(2, 3));
        }

        [Fact]
        public void LoadAlfabeto_devolve_A_a_Z()
        {
            var alfabeto = Util.LoadAlfabeto();

            Assert.Equal(26, alfabeto.Count);
            Assert.Equal("A", alfabeto.First());
            Assert.Equal("Z", alfabeto.Last());
        }

        // Comportamento atual: o laço usa "=+" (atribuição) em vez de "+=", então só o último caractere
        // entra na conta, e o formato "X" não completa com zero à esquerda. Ver #9.
        [Theory]
        [InlineData("A", "41")]
        [InlineData("BA", "41")]
        [InlineData("ZZZZA", "41")]
        [InlineData("A\n", "A")]
        [InlineData("", "0")]
        public void CalcularModulo256_comportamento_atual_usa_so_o_ultimo_caractere(string linha, string esperado)
        {
            Assert.Equal(esperado, Util.CalcularModulo256(linha));
        }

        [Fact]
        public void SalvarArquivoRCB_grava_em_ISO_8859_1_com_nome_padronizado()
        {
            string diretorio = Path.Combine(Path.GetTempPath(), "ipm-testes-" + Guid.NewGuid().ToString("N"), "sub");

            try
            {
                bool ok = Util.SalvarArquivoRCB(diretorio, 123, "AM1", "AÇÃO", out string mensagem);

                Assert.True(ok, mensagem);
                string arquivo = Assert.Single(Directory.GetFiles(diretorio));
                Assert.Matches(new Regex(@"^\d{8}T\d{6}_123_AM1\.RCB$"), Path.GetFileName(arquivo));
                Assert.Equal(new byte[] { 0x41, 0xC7, 0xC3, 0x4F }, File.ReadAllBytes(arquivo));
            }
            finally
            {
                var raiz = Directory.GetParent(diretorio);
                if (raiz.Exists) raiz.Delete(true);
            }
        }

        [Fact]
        public void SalvarArquivoRCB_aceita_diretorio_terminado_em_separador()
        {
            string raiz = Path.Combine(Path.GetTempPath(), "ipm-testes-" + Guid.NewGuid().ToString("N"));

            try
            {
                bool ok = Util.SalvarArquivoRCB(raiz + Path.DirectorySeparatorChar, 7, "AM2", "X", out string mensagem);

                Assert.True(ok, mensagem);
                string arquivo = Assert.Single(Directory.GetFiles(raiz));
                Assert.Equal(raiz, Path.GetDirectoryName(arquivo));
            }
            finally
            {
                if (Directory.Exists(raiz)) Directory.Delete(raiz, true);
            }
        }

        [Fact]
        public void SalvarArquivoRCB_devolve_false_e_mensagem_quando_falha()
        {
            bool ok = Util.SalvarArquivoRCB("C:\\caminho\0invalido", 1, "X", "corpo", out string mensagem);

            Assert.False(ok);
            Assert.StartsWith("Não foi possível salvar o arquivo .RCB em disco.", mensagem);
        }

        [Fact]
        public void Ordem_tem_os_codigos_do_protocolo()
        {
            Assert.Equal(" ", Ordem.Vazia.Valor);
            Assert.Equal("R", Ordem.Reiniciar.Valor);
            Assert.Equal("E", Ordem.Excluir.Valor);
            Assert.Equal("S", Ordem.ExcluirSemResultados.Valor);
            Assert.Equal("C", Ordem.Cancelar.Valor);
        }

        // Comportamento atual: o construtor faz "Valor = Valor" e ignora o argumento. Ver #12.
        [Fact]
        public void TipoDadoAdicional_comportamento_atual_Valor_nulo()
        {
            Assert.Null(TipoDadoAdicional.MIN.Valor);
            Assert.Null(TipoDadoAdicional.TSH.Valor);
        }
    }
}
