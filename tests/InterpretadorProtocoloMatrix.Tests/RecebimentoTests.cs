using System;
using System.IO;
using System.Linq;
using System.Text;
using InterpretadorProtocoloMatrix.Log;
using InterpretadorProtocoloMatrix.Recebimento;
using Xunit;
using static InterpretadorProtocoloMatrix.Tests.Linhas;
using PacienteRecebimento = InterpretadorProtocoloMatrix.Recebimento.Paciente;

namespace InterpretadorProtocoloMatrix.Tests
{
    public class RecebimentoTests
    {
        private static string LinhaPaciente(string registro, string nome) =>
            Montar((1, "11"), (3, registro), (15, nome), (65, "19800102"), (73, "M"), (74, "B"), (249, "7F"));

        private static string LinhaAmostra(string amostra, string registro) =>
            Montar((1, "20"), (3, amostra), (22, "1"), (29, "G1"), (41, "LAB1"), (49, "INS1"), (55, registro),
                   (67, "ONCO"), (75, "SORO"), (83, "R01"), (91, "20201105"), (99, "HEMOLISADO"), (179, "A01"), (249, "1A"));

        private static string LinhaResultado(string exame, string resultado) =>
            Montar((1, "21"), (3, exame), (11, exame), (19, resultado), (217, "20201106"), (225, "1015"),
                   (229, "20201106"), (237, "1100"), (241, "OPER1"), (249, "2B"));

        [Fact]
        public void Paciente_ImportarLinha_le_a_linha_11()
        {
            var paciente = new PacienteRecebimento(LinhaPaciente("P1", "SILVA, JOSÉ"));

            Assert.Equal(TipoLinha.Paciente, paciente.Tipo);
            Assert.Equal("P1".PadRight(12), paciente.RegistroPaciente);
            Assert.Equal("SILVA, JOSÉ".PadRight(50), paciente.Nome);
            Assert.Equal("19800102", paciente.DataNascimento);
            Assert.Equal("M", paciente.Sexo);
            Assert.Equal("B", paciente.Cor);
            Assert.Equal("7F", paciente.DigitosVerificacao);
        }

        [Fact]
        public void AmostraRecebimento_ImportarLinha_le_a_linha_20()
        {
            var amostra = new AmostraRecebimento(LinhaAmostra("A1", "P1"));

            Assert.Equal(TipoLinha.AmostraRecebimento, amostra.Tipo);
            Assert.Equal("A1".PadRight(12), amostra.Amostra);
            Assert.Equal("1".PadRight(7), amostra.Diluicao);
            Assert.Equal("G1".PadRight(12), amostra.Agrupamento);
            Assert.Equal("LAB1".PadRight(8), amostra.Laboratorio);
            Assert.Equal("INS1".PadRight(6), amostra.Instrumento);
            Assert.Equal("P1".PadRight(12), amostra.RegistroPaciente);
            Assert.Equal("ONCO".PadRight(8), amostra.Origem);
            Assert.Equal("SORO".PadRight(8), amostra.Material);
            Assert.Equal("R01".PadRight(8), amostra.Rack);
            Assert.Equal("20201105", amostra.DataColeta);
            Assert.Equal("HEMOLISADO".PadRight(80), amostra.Observacao);
            Assert.Equal("A01".PadRight(6), amostra.Escaninho);
            Assert.Equal("1A", amostra.DigitosVerificacao);
        }

        [Fact]
        public void ResultadoRecebimento_ImportarLinha_le_a_linha_21()
        {
            var resultado = new ResultadoRecebimento(LinhaResultado("GLI", "99"));

            Assert.Equal(TipoLinha.ResultadoRecebimento, resultado.Tipo);
            Assert.Equal("GLI".PadRight(8), resultado.ExameLIS);
            Assert.Equal("GLI".PadRight(8), resultado.ParametroLIS);
            Assert.Equal("99".PadRight(80), resultado.Resultado);
            Assert.Equal("20201106", resultado.DataResultado);
            Assert.Equal("1015", resultado.HoraResultado);
            Assert.Equal("20201106", resultado.DataLiberacao);
            Assert.Equal("1100", resultado.HoraLiberacao);
            Assert.Equal("OPER1".PadRight(8), resultado.OperadorLiberacao);
            Assert.Equal("2B", resultado.DigitosVerificacao);
        }

        [Fact]
        public void FlagRecebimento_ImportarLinha_le_a_linha_23()
        {
            var flag = new FlagRecebimento();

            var retorno = flag.ImportarLinha(Montar((1, "23"), (3, "GLI"), (11, "H"), (19, "ACIMA DO VALOR"), (249, "0C")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.FlagRecebimento, flag.Tipo);
            Assert.Equal("GLI".PadRight(8), flag.ExameLIS);
            Assert.Equal("H".PadRight(8), flag.Flag);
            Assert.Equal("ACIMA DO VALOR".PadRight(80), flag.Descricao);
            Assert.Equal("0C", flag.DigitosVerificacao);
        }

        [Fact]
        public void Repeticao_ImportarLinha_le_a_linha_24()
        {
            var repeticao = new Repeticao();

            var retorno = repeticao.ImportarLinha(
                Montar((1, "24"), (3, "GLI"), (11, "GLI"), (19, "98"), (215, "02"), (217, "20201106"), (225, "1015"),
                       (229, "20201106"), (237, "1100"), (241, "OPER1"), (249, "3C")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.Repeticoes, repeticao.Tipo);
            Assert.Equal("98".PadRight(80), repeticao.Resultado);
            Assert.Equal("02", repeticao.NumeroResultado);
            Assert.Equal("OPER1".PadRight(8), repeticao.OperadorLiberacao);
            Assert.Equal("3C", repeticao.DigitosVerificacao);
        }

        // Comportamento atual: PontoN/DadoN repetem o ponto 1 (há um TODO no código sobre o índice).
        [Fact]
        public void DadosGrafico_ImportarLinha_le_a_linha_25()
        {
            var grafico = new DadosGrafico();

            var retorno = grafico.ImportarLinha(
                Montar((1, "25"), (3, "HEMO"), (11, "LMNE"), (26, "0001"), (30, "00001"), (35, "00010"),
                       (220, "00020"), (225, "00200"), (249, "4D")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.DadosGrafico, grafico.Tipo);
            Assert.Equal("LMNE".PadRight(15), grafico.NomeGrafico);
            Assert.Equal("0001", grafico.Sequencia);
            Assert.Equal("00001", grafico.Ponto1);
            Assert.Equal("00010", grafico.Dado1);
            Assert.Equal(grafico.Ponto1, grafico.PontoN);
            Assert.Equal(grafico.Dado1, grafico.DadoN);
            Assert.Equal("00020", grafico.Ponto20);
            Assert.Equal("00200", grafico.Dado20);
        }

        [Theory]
        [InlineData("MIN")]
        [InlineData("TSH")]
        public void DadosAdicionaisGrafico_ImportarLinha_le_a_linha_26(string mnemonico)
        {
            var adicionais = new DadosAdicionaisGrafico();

            var retorno = adicionais.ImportarLinha(
                Montar((1, "26"), (3, "HEMO"), (11, "LMNE"), (26, mnemonico), (29, "0001"), (33, "00001"), (38, "00010"),
                       (223, "00020"), (228, "00200"), (249, "5E")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.DadosAdicionaisGrafico, adicionais.Tipo);
            Assert.Equal(mnemonico, adicionais.TipoDadoAdicional.Valor);
            Assert.Equal("0001", adicionais.Sequencia);
            Assert.Equal("00001", adicionais.IdPonto1);
            Assert.Equal("00010", adicionais.ValorPonto1);
            Assert.Equal("00020", adicionais.IdPonto20);
            Assert.Equal("00200", adicionais.ValorPonto20);
        }

        [Fact]
        public void ArquivoGrafico_ImportarLinha_le_a_linha_27()
        {
            var arquivo = new ArquivoGrafico();

            var retorno = arquivo.ImportarLinha(
                Montar((1, "27"), (3, "HEMO"), (11, "LMNE"), (26, @"\\servidor\graficos"), (156, "LMNE0001.BMP"), (249, "6F")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.ArquivoGrafico, arquivo.Tipo);
            Assert.Equal(@"\\servidor\graficos".PadRight(130), arquivo.EnderecoGrafico);
            Assert.Equal("LMNE0001.BMP".PadRight(80), arquivo.NomeArquivo);
        }

        [Fact]
        public void FimLote_ImportarLinha_le_a_linha_22()
        {
            var fim = new FimLote();

            var retorno = fim.ImportarLinha("2200005AB");

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(TipoLinha.FimLote, fim.Tipo);
            Assert.Equal("00005", fim.TotalLinhasArquivo);
            Assert.Equal("AB", fim.DigitosVerificacao);
        }

        [Fact]
        public void ImportarLinha_com_linha_curta_devolve_falha()
        {
            var retorno = new FlagRecebimento().ImportarLinha("23GLI");

            Assert.False(retorno.bitSucesso);
            Assert.False(string.IsNullOrEmpty(retorno.Mensagem));
            Assert.IsType<ArgumentOutOfRangeException>(retorno.Excecao);
            Assert.Equal(retorno.Excecao.Message, retorno.Mensagem);
        }

        [Fact]
        public void ImportarLinha_com_sucesso_nao_tem_excecao()
        {
            var retorno = new FlagRecebimento().ImportarLinha(Montar((1, "23"), (3, "GLI")));

            Assert.True(retorno.bitSucesso);
            Assert.Null(retorno.Excecao);
        }

        [Fact]
        public void OcorrenciaLog_ImportarLinha_le_a_linha_30()
        {
            var log = new OcorrenciaLog();

            var retorno = log.ImportarLinha(
                Montar(255, (1, "30"), (3, "ERR"), (6, "FALHA DE COMUNICACAO"), (86, "20201106"), (94, "10:15"),
                       (99, "INS1"), (105, "COM1"), (111, "A1"), (129, "OPER1"), (137, "20201106"), (145, "10:20"),
                       (150, "DETALHES"), (254, "7A")));

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(30, (int)log.Tipo);
            Assert.Equal("ERR", log.TipoLog);
            Assert.Equal("FALHA DE COMUNICACAO".PadRight(80), log.Descricao);
            Assert.Equal("20201106", log.DataOcorrencia);
            Assert.Equal("10:15", log.HoraOcorrencia);
            Assert.Equal("INS1".PadRight(6), log.Instrumento);
            Assert.Equal("COM1".PadRight(6), log.Porta);
            Assert.Equal("A1".PadRight(12), log.Amostra);
            Assert.Equal("OPER1".PadRight(8), log.Usuario);
            Assert.Equal("20201106", log.DataExportacao);
            Assert.Equal("10:20", log.HoraExportacao);
            Assert.Equal("DETALHES".PadRight(104), log.Detalhes);
            Assert.Equal("7A", log.DigitosVerificacao);
        }

        private static string GravarArquivo(Encoding codificacao, params string[] linhas)
        {
            string caminho = Path.Combine(Path.GetTempPath(), "ipm-testes-" + Guid.NewGuid().ToString("N") + ".ENV");
            File.WriteAllLines(caminho, linhas, codificacao);
            return caminho;
        }

        [Fact]
        public void ImportarPacientes_le_arquivo_ENV_em_Windows_1252_com_acentos()
        {
            string caminho = GravarArquivo(Linhas.Windows1252,
                Util.MatrixRuler,
                LinhaPaciente("P1", "CONCEIÇÃO, JOSÉ"),
                LinhaAmostra("A1", "P1"),
                LinhaResultado("GLI", "99"),
                LinhaResultado("COL", "180"),
                "2200005AB");

            try
            {
                var pacientes = PacienteRecebimento.ImportarPacientes(caminho);

                var paciente = Assert.Single(pacientes);
                Assert.Equal("CONCEIÇÃO, JOSÉ".PadRight(50), paciente.Nome);
                var amostra = Assert.Single(paciente.Amostras);
                Assert.Equal("A1".PadRight(12), amostra.Amostra);
                Assert.Equal(new[] { "GLI", "COL" }, amostra.Resultados.Select(r => r.ExameLIS.Trim()));
            }
            finally
            {
                File.Delete(caminho);
            }
        }

        // A leitura é sempre Windows-1252, qualquer que seja a página de código do sistema ou o runtime: inclui os
        // caracteres de 0x80 a 0x9F, que a ISO-8859-1 não tem (aqui, "€" = 0x80 e "–" = 0x96).
        [Fact]
        public void ImportarPacientes_decodifica_bytes_em_Windows_1252()
        {
            string linha = LinhaPaciente("P1", "X");
            byte[] bytes = Encoding.ASCII.GetBytes(linha);
            byte[] nome = { 0x43, 0x4F, 0x4E, 0x43, 0x45, 0x49, 0xC7, 0xC3, 0x4F, 0x20, 0x96, 0x20, 0x80 };
            Array.Copy(nome, 0, bytes, 14, nome.Length);
            string caminho = Path.Combine(Path.GetTempPath(), "ipm-testes-" + Guid.NewGuid().ToString("N") + ".ENV");
            File.WriteAllBytes(caminho, bytes);

            try
            {
                var paciente = Assert.Single(PacienteRecebimento.ImportarPacientes(caminho));

                Assert.Equal("CONCEIÇÃO – €".PadRight(50), paciente.Nome);
            }
            finally
            {
                File.Delete(caminho);
            }
        }

        [Fact]
        public void ImportarPacientes_cada_resultado_vai_para_a_amostra_anterior()
        {
            string caminho = GravarArquivo(Linhas.Windows1252,
                LinhaPaciente("P1", "SILVA, JOSÉ"),
                LinhaAmostra("A1", "P1"),
                LinhaResultado("GLI", "99"),
                LinhaAmostra("A2", "P1"),
                LinhaResultado("COL", "180"));

            try
            {
                var amostras = Assert.Single(PacienteRecebimento.ImportarPacientes(caminho)).Amostras;

                Assert.Equal(2, amostras.Count);
                Assert.Equal(new[] { "GLI" }, amostras[0].Resultados.Select(r => r.ExameLIS.Trim()));
                Assert.Equal(new[] { "COL" }, amostras[1].Resultados.Select(r => r.ExameLIS.Trim()));
            }
            finally
            {
                File.Delete(caminho);
            }
        }

        [Fact]
        public void ImportarPacientes_ignora_linhas_em_branco_e_curtas()
        {
            string caminho = GravarArquivo(Linhas.Windows1252,
                "",
                LinhaPaciente("P1", "SILVA, JOSÉ"),
                "2",
                LinhaAmostra("A1", "P1"),
                LinhaResultado("GLI", "99").Substring(0, 100),
                LinhaResultado("COL", "180"),
                "   ");

            try
            {
                var paciente = Assert.Single(PacienteRecebimento.ImportarPacientes(caminho));
                var amostra = Assert.Single(paciente.Amostras);
                Assert.Equal(new[] { "COL" }, amostra.Resultados.Select(r => r.ExameLIS.Trim()));
            }
            finally
            {
                File.Delete(caminho);
            }
        }

        [Fact]
        public void ImportarPacientes_amostra_sem_linha_11_gera_paciente_so_com_registro()
        {
            string caminho = GravarArquivo(Linhas.Windows1252,
                LinhaAmostra("A1", "P1"),
                LinhaResultado("GLI", "99"),
                "2200003AB");

            try
            {
                var paciente = Assert.Single(PacienteRecebimento.ImportarPacientes(caminho));
                Assert.Equal("P1".PadRight(12), paciente.RegistroPaciente);
                Assert.Null(paciente.Nome);
                Assert.Null(paciente.Linha);
                var amostra = Assert.Single(paciente.Amostras);
                Assert.Equal("A1".PadRight(12), amostra.Amostra);
                Assert.Equal(new[] { "GLI" }, amostra.Resultados.Select(r => r.ExameLIS.Trim()));
            }
            finally
            {
                File.Delete(caminho);
            }
        }

        [Fact]
        public void ImportarPacientes_separa_amostras_por_paciente_mesmo_com_linha_11_depois()
        {
            string caminho = GravarArquivo(Linhas.Windows1252,
                LinhaAmostra("A1", "P1"),
                LinhaResultado("GLI", "99"),
                LinhaPaciente("P2", "SOUZA, ANA"),
                LinhaAmostra("A2", "P2"),
                LinhaResultado("COL", "180"),
                LinhaPaciente("P1", "SILVA, JOSÉ"));

            try
            {
                var pacientes = PacienteRecebimento.ImportarPacientes(caminho);

                Assert.Equal(new[] { "SILVA, JOSÉ", "SOUZA, ANA" }, pacientes.Select(p => p.Nome.Trim()));
                Assert.Equal(new[] { "A1" }, pacientes[0].Amostras.Select(a => a.Amostra.Trim()));
                Assert.Equal(new[] { "A2" }, pacientes[1].Amostras.Select(a => a.Amostra.Trim()));
                Assert.Equal(new[] { "GLI" }, pacientes[0].Amostras[0].Resultados.Select(r => r.ExameLIS.Trim()));
            }
            finally
            {
                File.Delete(caminho);
            }
        }
    }
}
