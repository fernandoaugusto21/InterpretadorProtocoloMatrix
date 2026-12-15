using System;
using System.Linq;
using InterpretadorProtocoloMatrix.Envio;
using InterpretadorProtocoloMatrix.Interfaces;
using Xunit;
using static InterpretadorProtocoloMatrix.Tests.Linhas;
using PacienteEnvio = InterpretadorProtocoloMatrix.Envio.Paciente;

namespace InterpretadorProtocoloMatrix.Tests
{
    public class EnvioTests
    {
        private static AmostraEnvio NovaAmostra()
        {
            var amostra = new AmostraEnvio
            {
                Amostra = "A1",
                Ordem = Ordem.Vazia,
                Agrupamento = "G1",
                HoraColeta = "0930",
                Material = "SORO",
                RegistroPaciente = "P1",
                Origem = "ONCO",
                DataColeta = "20201105"
            };
            amostra.Exames["EXAME0"] = "GLI";
            return amostra;
        }

        [Fact]
        public void Paciente_FormatarLinha_monta_a_linha_11()
        {
            var paciente = new PacienteEnvio
            {
                RegistroPaciente = "P1",
                Nome = "SILVA, JOSÉ",
                DataNascimento = "19800102",
                Sexo = "M",
                Cor = "B"
            };

            var retorno = paciente.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            string esperado =
                "11" + "P1".PadRight(12) + "SILVA, JOSÉ".PadRight(50) + Brancos(7) + "19800102" + "M" + "B" + Brancos(167)
                + "20";
            Assert.Equal(esperado, paciente.Linha);
            Assert.Equal(250, paciente.Linha.Length);
            Assert.Equal("20", paciente.DigitosVerificacao);
        }

        [Fact]
        public void Paciente_trunca_campos_maiores_que_o_layout()
        {
            var paciente = new PacienteEnvio { Nome = new string('N', 60) };

            Assert.Equal(new string('N', 50), paciente.Nome);
        }

        [Fact]
        public void AmostraEnvio_nova_tem_Ordem_vazia_e_so_formata_quando_pedido()
        {
            var amostra = new AmostraEnvio();

            Assert.Null(amostra.Linha);
            Assert.Equal(" ", amostra.Ordem.Valor);
            var retorno = amostra.FormatarLinha();
            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(250, amostra.Linha.Length);
        }

        [Fact]
        public void AmostraEnvio_com_Ordem_nula_falha_ao_formatar()
        {
            var amostra = new AmostraEnvio { Ordem = null };

            var retorno = amostra.FormatarLinha();

            Assert.False(retorno.bitSucesso);
            Assert.False(string.IsNullOrEmpty(retorno.Mensagem));
        }

        [Fact]
        public void AmostraEnvio_FormatarLinha_monta_a_linha_10_com_20_exames()
        {
            var amostra = NovaAmostra();

            var retorno = amostra.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            string esperado =
                "10" + "A1".PadRight(12) + Brancos(6) + " " + Brancos(7) + "G1".PadRight(12) + " " + "0930" + "R"
                + "SORO".PadRight(8) + Brancos(6) + "P1".PadRight(12) + "ONCO".PadRight(8) + "20201105"
                + "GLI".PadRight(8) + Brancos(19 * 8)
                + "20";
            Assert.Equal(esperado, amostra.Linha);
            Assert.Equal(250, amostra.Linha.Length);
            Assert.Equal(20, amostra.Exames.Count);
            Assert.Equal(20, AmostraEnvio.QuantidadeExames);
        }

        [Fact]
        public void AmostraEnvio_ajusta_exames_ao_tamanho_do_campo()
        {
            var amostra = NovaAmostra();
            amostra.Exames["EXAME1"] = "COLESTEROL";
            amostra.Exames["EXAME19"] = "TSH";

            var retorno = amostra.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(250, amostra.Linha.Length);
            Assert.Equal("GLI     " + "COLESTER", amostra.Linha.Substring(88, 16));
            Assert.Equal("TSH     ", amostra.Linha.Substring(88 + 19 * 8, 8));
        }

        [Fact]
        public void AmostraEnvio_dicionario_com_menos_chaves_completa_com_brancos()
        {
            var amostra = NovaAmostra();
            amostra.Exames = new System.Collections.Generic.Dictionary<string, string> { ["EXAME0"] = "GLI" };

            var retorno = amostra.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(250, amostra.Linha.Length);
            Assert.Equal("GLI".PadRight(8) + Brancos(19 * 8), amostra.Linha.Substring(88, 160));
        }

        [Theory]
        [InlineData("EXAME20")]
        [InlineData("GLICOSE")]
        public void AmostraEnvio_exame_fora_do_layout_falha_ao_formatar(string chave)
        {
            var amostra = NovaAmostra();
            amostra.Exames[chave] = "TSH";

            var retorno = amostra.FormatarLinha();

            Assert.False(retorno.bitSucesso);
            Assert.Contains(chave, retorno.Mensagem);
            Assert.Null(amostra.Linha);
        }

        [Fact]
        public void AmostraEnvio_chave_extra_em_branco_e_ignorada()
        {
            var amostra = NovaAmostra();
            amostra.Exames["EXAME20"] = "  ";

            var retorno = amostra.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            Assert.Equal(250, amostra.Linha.Length);
        }

        [Fact]
        public void AmostraEnvio_Prioridade_nula_volta_para_rotina()
        {
            var amostra = new AmostraEnvio { Prioridade = null };

            Assert.Equal("R", amostra.Prioridade);
        }

        [Fact]
        public void Atributo_FormatarLinha_monta_a_linha_12()
        {
            var atributo = new Atributo { Amostra = "A1", Instrumento = "INS1", Attributo = "JEJUM", Valor = "8H" };

            atributo.FormatarLinha();

            string esperado =
                "12" + "A1".PadRight(12) + Brancos(12) + "INS1".PadRight(6) + "JEJUM".PadRight(8) + "8H".PadRight(80)
                + Brancos(128) + "20";
            Assert.Equal(esperado, atributo.Linha);
            Assert.Equal(250, atributo.Linha.Length);
        }

        public static TheoryData<IMatrixEnvio> LinhasSemCampos() => new TheoryData<IMatrixEnvio>
        {
            new PacienteEnvio(),
            new Atributo(),
            new DadosExtendidos(),
            new ResultadoAnterior(),
            new AtributosAmostraAnterior()
        };

        // Campo não atribuído entra como brancos; a linha não encurta.
        [Theory]
        [MemberData(nameof(LinhasSemCampos))]
        public void Linha_sem_campos_tem_250_caracteres(IMatrixEnvio linha)
        {
            var retorno = linha.FormatarLinha();

            Assert.True(retorno.bitSucesso, retorno.Mensagem);
            string texto = ((IMatrix)linha).Linha;
            Assert.Equal(250, texto.Length);
            Assert.Equal(((int)((IMatrix)linha).Tipo).ToString(), texto.Substring(0, 2));
            Assert.Equal(Brancos(246), texto.Substring(2, 246));
        }

        [Fact]
        public void DadosExtendidos_FormatarLinha_monta_a_linha_13()
        {
            var dados = new DadosExtendidos { Amostra = "A1", Instrumento = "INS1", CodigoAmostraNoInstrumento = "0042" };

            dados.FormatarLinha();

            string esperado =
                "13" + "A1".PadRight(12) + Brancos(12) + "INS1".PadRight(6) + "0042".PadRight(18) + Brancos(198) + "20";
            Assert.Equal(esperado, dados.Linha);
            Assert.Equal(250, dados.Linha.Length);
        }

        [Fact]
        public void ResultadoAnterior_FormatarLinha_monta_a_linha_14()
        {
            var resultado = new ResultadoAnterior
            {
                Amostra = "A1",
                IdentificacaoAnterior = "A0",
                Instrumento = "INS1",
                RegistroPaciente = "P1",
                ExameLIS = "GLI",
                ParametroLIS = "GLI",
                Resultado = "99",
                DataPedido = "20201001",
                HoraPedido = "0800"
            };

            resultado.FormatarLinha();

            string esperado =
                "14" + "A1".PadRight(12) + Brancos(6) + "A0".PadRight(12) + Brancos(6) + "INS1".PadRight(6)
                + "P1".PadRight(12) + "GLI".PadRight(8) + "GLI".PadRight(8) + "99".PadRight(80) + Brancos(64)
                + "20201001" + "0800" + Brancos(20) + "20";
            Assert.Equal(esperado, resultado.Linha);
            Assert.Equal(250, resultado.Linha.Length);
            Assert.Equal("A0", resultado.Linha.Substring(20, 2));
            Assert.Equal("20201001", resultado.Linha.Substring(216, 8));
        }

        [Fact]
        public void AtributosAmostraAnterior_FormatarLinha_monta_a_linha_15()
        {
            var atributo = new AtributosAmostraAnterior
            {
                Amostra = "A1",
                IdentificacaoAnterior = "A0",
                Instrumento = "INS1",
                RegistroPaciente = "P1",
                Attributo = "JEJUM",
                Valor = "8H",
                DataPedido = "20201001",
                HoraPedido = "0800"
            };

            atributo.FormatarLinha();

            string esperado =
                "15" + "A1".PadRight(12) + Brancos(6) + "A0".PadRight(12) + Brancos(6) + "INS1".PadRight(6)
                + "P1".PadRight(12) + "JEJUM".PadRight(8) + "8H".PadRight(80) + Brancos(72)
                + "20201001" + "0800" + Brancos(20) + "20";
            Assert.Equal(esperado, atributo.Linha);
            Assert.Equal(250, atributo.Linha.Length);
            Assert.Equal("A0", atributo.Linha.Substring(20, 2));
            Assert.Equal("8H", atributo.Linha.Substring(64, 2));
            Assert.Equal("20201001", atributo.Linha.Substring(216, 8));
        }

        private static string[] Linhas(string arquivo) =>
            arquivo.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

        [Fact]
        public void GerarArquivoInterfaceado_formata_e_junta_as_linhas_11_10_12_e_13()
        {
            var a1 = NovaAmostra();
            a1.AtributosAmostra.Add(new Atributo { Attributo = "JEJUM", Valor = "8H" });
            a1.AtributosAmostra.Add(new Atributo { Attributo = "VOLUME", Valor = "5ML" });
            a1.DadosExtendidosAmostra.CodigoAmostraNoInstrumento = "0042";
            var a2 = NovaAmostra();
            a2.Amostra = "A2";
            var paciente = new PacienteEnvio { RegistroPaciente = "P1", Nome = "SILVA, JOSÉ" };
            paciente.AmostrasPaciente.Add(a1);
            paciente.AmostrasPaciente.Add(a2);

            bool ok = paciente.GerarArquivoInterfaceado(out string arquivo);

            Assert.True(ok, arquivo);
            var linhas = Linhas(arquivo);
            Assert.Equal(new[] { "11", "10", "12", "12", "13", "10" }, linhas.Select(l => l.Substring(0, 2)));
            Assert.All(linhas, l => Assert.Equal(250, l.Length));
            Assert.Equal(paciente.Linha, linhas[0]);
            Assert.Equal(a1.Linha, linhas[1]);
            Assert.Equal(a2.Linha, linhas[5]);
            Assert.Equal("A1".PadRight(12), linhas[2].Substring(2, 12));
            Assert.Equal("A1".PadRight(12), linhas[3].Substring(2, 12));
            Assert.Equal("A1".PadRight(12), linhas[4].Substring(2, 12));
            Assert.Equal("VOLUME".PadRight(8), linhas[3].Substring(32, 8));
            Assert.Equal("0042".PadRight(18), linhas[4].Substring(32, 18));
            Assert.Equal(paciente.Linha + Environment.NewLine, arquivo.Substring(0, 250 + Environment.NewLine.Length));
        }

        [Fact]
        public void GerarArquivoInterfaceado_amostra_sem_registro_recebe_o_do_paciente()
        {
            var amostra = NovaAmostra();
            amostra.RegistroPaciente = null;
            var paciente = new PacienteEnvio { RegistroPaciente = "P9", Nome = "SILVA, JOSÉ" };
            paciente.AmostrasPaciente.Add(amostra);

            Assert.True(paciente.GerarArquivoInterfaceado(out string arquivo), arquivo);

            Assert.Equal("P9".PadRight(12), Linhas(arquivo)[1].Substring(60, 12));
        }

        [Fact]
        public void GerarArquivoInterfaceado_mantem_Amostra_informada_nas_linhas_12()
        {
            var amostra = NovaAmostra();
            amostra.AtributosAmostra.Add(new Atributo { Amostra = "OUTRA", Attributo = "JEJUM", Valor = "8H" });
            var paciente = new PacienteEnvio { RegistroPaciente = "P1" };
            paciente.AmostrasPaciente.Add(amostra);

            Assert.True(paciente.GerarArquivoInterfaceado(out string arquivo), arquivo);

            Assert.Equal("OUTRA".PadRight(12), Linhas(arquivo)[2].Substring(2, 12));
        }

        [Fact]
        public void GerarArquivoInterfaceado_sem_dados_estendidos_omite_a_linha_13()
        {
            var amostra = NovaAmostra();
            amostra.DadosExtendidosAmostra = null;
            var paciente = new PacienteEnvio { RegistroPaciente = "P1" };
            paciente.AmostrasPaciente.Add(amostra);
            paciente.AmostrasPaciente.Add(NovaAmostra());

            Assert.True(paciente.GerarArquivoInterfaceado(out string arquivo), arquivo);

            Assert.Equal(new[] { "11", "10", "10" }, Linhas(arquivo).Select(l => l.Substring(0, 2)));
        }

        [Fact]
        public void GerarArquivoInterfaceado_devolve_falha_da_amostra()
        {
            var amostra = NovaAmostra();
            amostra.Exames["EXAME20"] = "TSH";
            var paciente = new PacienteEnvio { RegistroPaciente = "P1" };
            paciente.AmostrasPaciente.Add(amostra);

            bool ok = paciente.GerarArquivoInterfaceado(out string mensagem);

            Assert.False(ok);
            Assert.StartsWith("Amostra A1: ", mensagem);
            Assert.Contains("EXAME20", mensagem);
        }

        [Fact]
        public void Tipos_de_linha_de_envio()
        {
            Assert.Equal(TipoLinha.AmostraEnvio, new AmostraEnvio().Tipo);
            Assert.Equal(TipoLinha.Paciente, new PacienteEnvio().Tipo);
            Assert.Equal(TipoLinha.Atributo, new Atributo().Tipo);
            Assert.Equal(TipoLinha.DadosExtendidos, new DadosExtendidos().Tipo);
            Assert.Equal(TipoLinha.ResultadoAnterior, new ResultadoAnterior().Tipo);
            Assert.Equal(TipoLinha.AtributosAmostraAnterior, new AtributosAmostraAnterior().Tipo);
            Assert.Equal(new[] { 10, 11, 12, 13, 14, 15 },
                new[] { TipoLinha.AmostraEnvio, TipoLinha.Paciente, TipoLinha.Atributo, TipoLinha.DadosExtendidos,
                        TipoLinha.ResultadoAnterior, TipoLinha.AtributosAmostraAnterior }.Select(t => (int)t));
        }
    }
}
