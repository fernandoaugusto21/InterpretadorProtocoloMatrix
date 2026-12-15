using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using InterpretadorProtocoloMatrix.Interfaces;

/// <summary>
/// Summary description for Envio
/// </summary>
namespace InterpretadorProtocoloMatrix.Envio
{
    public class AmostraEnvio : IMatrix, IMatrixEnvio
    {
        #region Propriedades
        /// <summary>
        ///Constante "10". Indica que esta linha contém dados da amostra. (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)10;

        /// <summary>
        ///Identificação da amostra, atribuída pelo LIS. (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        public string Amostra
        {
            get => _amostra;
            set => _amostra = value.NormalizeProperty(12);
        }
        private string _amostra = string.Empty.NormalizeProperty(12);

        /// <summary>
        ///Índice = 15
        /// </summary>
        public string Reservado15 { get; } = string.Empty.PadLeft(6, ' ');

        /// <summary>
        ///Verificar objeto "Ordem". Default: <see cref="Ordem.Vazia"/> (inclusão ou atualização). (índice = 21)
        /// </summary>
        [Required()]
        [StringLength(1, MinimumLength = 1)]
        public Ordem Ordem { get; set; } = Ordem.Vazia;

        /// <summary>
        /// Conteúdo numérico inteiro, maior ou igual a 1. Se não informado (em branco), o MatrixConnect assumirá diluição 1:1 para a amostra. (índice = 22)
        /// </summary>
        [StringLength(7, MinimumLength = 7)]
        public string Diluicao
        {
            get => _diluicao;
            set => _diluicao = value.NormalizeProperty(7);
        }
        private string _diluicao = string.Empty.NormalizeProperty(7);

        /// <summary>
        ///Código do agrupamento a que a amostra pertence (pedido, lote, worklist ...) no LIS. (índice = 29)
        /// </summary>
        [StringLength(12, MinimumLength = 12)]
        public string Agrupamento
        {
            get => _agrupamento;
            set => _agrupamento = value.NormalizeProperty(12);
        }
        private string _agrupamento = string.Empty.NormalizeProperty(12);

        /// <summary>
        ///Índice = 41
        /// </summary>
        public string Reservado41 { get; } = string.Empty.PadLeft(1, ' ');

        /// <summary>
        /// Hora em que a amostra foi coletada. Para abdicar da informação da hora de coleta, o LIS deverá enviar este campo em branco. (índice = 42; formato "HHMM")
        /// </summary>
        [StringLength(4, MinimumLength = 4)]
        public string HoraColeta
        {
            get => _horaColeta.NormalizeProperty(4);
            set => _horaColeta = value.NormalizeProperty(4);
        }
        private string _horaColeta = string.Empty.NormalizeProperty(4);

        /// <summary>
        ///Prioridade da amostra: "R" para rotina ou "U" para urgência. Default: "R". (índice = 46)
        /// </summary>
        [StringLength(1, MinimumLength = 1)]
        public string Prioridade
        {
            get => _prioridade;
            set => _prioridade = value ?? "R";
        }
        private string _prioridade = "R";

        /// <summary>
        ///Material biológico da amostra.  Serão aceitos os valores que o cliente cadastrar na tabela Material do MatrixConnect (campo No LIS). Amostras com identificação do material não cadastrado no MatrixConnect serão aceitas, sendo desconsiderado o campo material informado. (índice = 47)
        /// </summary>
        [StringLength(8, MinimumLength = 8)]
        public string Material
        {
            get => _material;
            set => _material = value.NormalizeProperty(8);
        }
        private string _material = string.Empty.NormalizeProperty(8);

        /// <summary>
        /// Instrumento em que os exames dessa amostra serão realizados. Recomenda-se o envio deste campo em branco, deixando a cargo do MatrixConnect a determinação, através do recurso Triagem, de em qual(is) instrumento(s) a amostra deverá ser recebida. (índice = 55)
        /// </summary>
        [StringLength(6, MinimumLength = 6)]
        public string Instrumento
        {
            get => _instrumento;
            set => _instrumento = value.NormalizeProperty(6);
        }
        private string _instrumento = string.Empty.NormalizeProperty(6);

        /// <summary>
        /// Identificação do paciente no LIS. Chave para vinculação da amostra aos dados de paciente enviados nas linhas tipo 11. (índice = 61)
        /// </summary>
        [StringLength(12, MinimumLength = 12)]
        public string RegistroPaciente
        {
            get => _registroPaciente;
            set => _registroPaciente = value.NormalizeProperty(12);
        }
        public string _registroPaciente = string.Empty.NormalizeProperty(12);

        /// <summary>
        /// Código da procedência da amostra. Ex.: "ONCO" - clínica de oncologia; "GINECO" - ambulatório de ginecologia; "RUAX" - posto de coleta da Rua X. (índice = 73)
        /// </summary>
        [StringLength(8, MinimumLength = 8)]
        public string Origem
        {
            get => _origem;
            set => _origem = value.NormalizeProperty(8);
        }
        private string _origem = string.Empty.NormalizeProperty(8);

        /// <summary>
        /// Data em que a amostra foi coletada. Se a data de coleta for informada e a hora de coleta não for informada, a hora de coleta será assumida como 00:00. (índice = 81)
        /// </summary>
        [StringLength(8, MinimumLength = 8)]
        public string DataColeta
        {
            get => _dataColeta;
            set => _dataColeta = value.NormalizeProperty(8);
        }
        private string _dataColeta = string.Empty.NormalizeProperty(8);

        /// <summary>
        ///  De 1 a 20 exames podem ser solicitados para a amostra em cada linha 10. Exames adicionais deverão ser informados através do uso de linha(s) 10 adicional(is). Utilizar identificações de exames conforme nomenclatura utilizada no próprio LIS; as traduções necessárias serão feitas pelo MatrixConnect por ocasião da recepção da amostra. (índice = 89)
        /// </summary>
        [Required()]
        public Dictionary<string, string> Exames
        {
            get
            {
                if (!_exames.Any())
                {
                    for (int i = 0; i < QuantidadeExames; i++)
                        _exames.Add(string.Format("EXAME{0}", i), string.Empty.NormalizeProperty(8));
                }

                return _exames;
            }
            set => _exames = value;
        }
        private Dictionary<string, string> _exames = new Dictionary<string, string>();

        /// <summary>
        /// Quantidade de exames de uma linha 10 (chaves "EXAME0" a "EXAME19").
        /// </summary>
        public const int QuantidadeExames = 20;

        /// <summary>
        ///Índice = 249
        /// </summary>
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; }

        /// <summary>
        /// Linhas 12 da amostra. No arquivo, saem logo depois da linha 10.
        /// </summary>
        public List<Atributo> AtributosAmostra { get; set; } = new List<Atributo>();

        /// <summary>
        /// Linha 13 da amostra. Só sai no arquivo se Instrumento ou CodigoAmostraNoInstrumento estiver preenchido.
        /// </summary>
        public DadosExtendidos DadosExtendidosAmostra { get; set; } = new DadosExtendidos();

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    Amostra +
                    Reservado15 +
                    Ordem.Valor +
                    Diluicao +
                    Agrupamento +
                    Reservado41 +
                    HoraColeta +
                    Prioridade +
                    Material +
                    Instrumento +
                    RegistroPaciente +
                    Origem +
                    DataColeta;

                var chaves = Enumerable.Range(0, QuantidadeExames).Select(i => string.Format("EXAME{0}", i)).ToList();
                var excedentes = Exames
                    .Where(e => !chaves.Contains(e.Key) && !string.IsNullOrWhiteSpace(e.Value))
                    .Select(e => e.Key)
                    .ToList();
                if (excedentes.Any())
                {
                    Linha = null;
                    rmc.bitSucesso = false;
                    rmc.Mensagem = string.Format(
                        "A linha 10 aceita no máximo {0} exames (EXAME0 a EXAME{1}); informe os demais em outra linha 10. Chaves fora do layout: {2}.",
                        QuantidadeExames, QuantidadeExames - 1, string.Join(", ", excedentes));
                    return rmc;
                }

                foreach (var chave in chaves)
                    Linha += Exames.TryGetValue(chave, out var exame) ? exame.NormalizeProperty(8) : string.Empty.NormalizeProperty(8);

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        #endregion
    }

    public class Paciente : IMatrix, IMatrixEnvio
    {
        #region Propriedades
        /// <summary>
        ///Constante "11". Indica que esta linha contém dados do paciente. (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)11;

        /// <summary>
        /// Identificação do paciente no LIS. Chave para vinculação da(s) amostra(s) enviada(s) na(s) linha(s) tipo 10 ao respectivo paciente. (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        public string RegistroPaciente
        {
            get => _registroPaciente;
            set => _registroPaciente = value.NormalizeProperty(12);
        }
        private string _registroPaciente = string.Empty.NormalizeProperty(12);

        /// <summary>
        /// Nome do paciente. Sugestão: formato sobrenome, nome, para facilidade de consultas futuras no MatrixConnect. (índice = 15)
        /// </summary>
        [Required()]
        [StringLength(50, MinimumLength = 50)]
        public string Nome
        {
            get => _nome;
            set => _nome = value.NormalizeProperty(50);
        }
        private string _nome = string.Empty.NormalizeProperty(50);

        /// <summary>
        /// Idade do paciente, para cálculo da data de nascimento. A informação da data de nascimento prevalece sobre este campo. Se ambas forem informadas, a idade informada neste campo será desprezada. (índice = 65; formato AAAMMDD)
        /// </summary>
        [StringLength(7, MinimumLength = 7)]
        public string Idade
        {
            get => _idade;
            set => _idade = value.NormalizeProperty(7);
        }
        private string _idade = string.Empty.NormalizeProperty(7);

        /// <summary>
        /// Data de nascimento do paciente. Tem prevalência sobre a idade informada no campo anterior. (índice = 72; formato AAAAMMDD)
        /// </summary>
        [StringLength(8, MinimumLength = 8)]
        public string DataNascimento
        {
            get => _dataNascimento;
            set => _dataNascimento = value.NormalizeProperty(8);
        }
        private string _dataNascimento = string.Empty.NormalizeProperty(8);

        /// <summary>
        /// Sexo do paciente. Serão aceitos os valores cadastrados no MatrixConnect. (índice = 80)
        /// </summary>
        [StringLength(1, MinimumLength = 1)]
        public string Sexo
        {
            get => _sexo;
            set => _sexo = value.NormalizeProperty(1);
        }
        private string _sexo = string.Empty.NormalizeProperty(1);

        /// <summary>
        /// Cor do paciente. Serão aceitos os valores cadastrados no MatrixConnect. (índice = 81)
        /// </summary>
        [StringLength(1, MinimumLength = 1)]
        public string Cor
        {
            get => _cor;
            set => _cor = value.NormalizeProperty(1);
        }
        private string _cor = string.Empty.NormalizeProperty(1);

        /// <summary>
        ///Índice = 82
        /// </summary>
        public string Reservado82 { get; } = string.Empty.PadLeft(167, ' ');

        /// <summary>
        ///Índice = 249
        /// </summary>
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; } = string.Empty.PadLeft(2, ' ');

        public List<AmostraEnvio> AmostrasPaciente { get; set; } = new List<AmostraEnvio>();

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    RegistroPaciente +
                    Nome +
                    Idade +
                    DataNascimento +
                    Sexo +
                    Cor +
                    Reservado82;

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        /// <summary>
        /// Formata e junta as linhas do arquivo: a linha 11 do paciente e, para cada amostra, a linha 10, as linhas 12
        /// (<see cref="AmostraEnvio.AtributosAmostra"/>) e a linha 13 (<see cref="AmostraEnvio.DadosExtendidosAmostra"/>,
        /// quando preenchida). Amostra sem RegistroPaciente recebe o do paciente, e linhas 12 e 13 sem Amostra recebem a
        /// identificação da linha 10. Se alguma linha não puder ser formatada, devolve false e a mensagem em
        /// <paramref name="strArquivoInterfaceado"/>.
        /// </summary>
        public bool GerarArquivoInterfaceado(out string strArquivoInterfaceado)
        {
            var sbArquivoInterfaceado = new System.Text.StringBuilder();

            try
            {
                if (!Acrescentar(sbArquivoInterfaceado, this, "Paciente", out strArquivoInterfaceado))
                    return false;

                foreach (var amostra in AmostrasPaciente.Where(a => a != null))
                {
                    if (string.IsNullOrWhiteSpace(amostra.RegistroPaciente))
                        amostra.RegistroPaciente = RegistroPaciente;

                    string nome = string.Format("Amostra {0}", amostra.Amostra.Trim());
                    if (!Acrescentar(sbArquivoInterfaceado, amostra, nome, out strArquivoInterfaceado))
                        return false;

                    foreach (var atributo in amostra.AtributosAmostra.Where(a => a != null))
                    {
                        if (string.IsNullOrWhiteSpace(atributo.Amostra))
                            atributo.Amostra = amostra.Amostra;

                        if (!Acrescentar(sbArquivoInterfaceado, atributo, nome + ", atributo " + atributo.Attributo.Trim(), out strArquivoInterfaceado))
                            return false;
                    }

                    var dados = amostra.DadosExtendidosAmostra;
                    if (dados != null
                        && (!string.IsNullOrWhiteSpace(dados.Instrumento) || !string.IsNullOrWhiteSpace(dados.CodigoAmostraNoInstrumento)))
                    {
                        if (string.IsNullOrWhiteSpace(dados.Amostra))
                            dados.Amostra = amostra.Amostra;

                        if (!Acrescentar(sbArquivoInterfaceado, dados, nome + ", dados estendidos", out strArquivoInterfaceado))
                            return false;
                    }
                }

                strArquivoInterfaceado = sbArquivoInterfaceado.ToString();
                return true;
            }
            catch (Exception ex)
            {
                strArquivoInterfaceado = ex.Message;
                return false;
            }
        }

        private static bool Acrescentar<T>(System.Text.StringBuilder sb, T linha, string nome, out string mensagem)
            where T : IMatrix, IMatrixEnvio
        {
            var retorno = linha.FormatarLinha();
            if (!retorno.bitSucesso)
            {
                mensagem = string.Format("{0}: {1}", nome, retorno.Mensagem);
                return false;
            }

            sb.AppendLine(linha.Linha);
            mensagem = null;
            return true;
        }
        #endregion
    }

    public class Atributo : IMatrix, IMatrixEnvio
    {
        #region Propriedades
        /// <summary>
        ///Constante "12". Indica que esta linha contém atributos da amostra. (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)12;

        /// <summary>
        /// Identificação da amostra, atribuída pelo LIS. (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string amostra = string.Empty.NormalizeProperty(12);
        public string Amostra
        {
            get => amostra;
            set => amostra = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 15
        /// </summary>
        public string Reservado15 { get; } = string.Empty.PadLeft(12, ' ');

        /// <summary>
        /// Como uma amostra pode, em determinado momento, estar vinculada a um ou mais instrumentos, o LIS pode indicar que o atributo sendo recebido aplica-se apenas ao instrumento designado neste campo. Caso este campo seja enviado pelo LIS em branco, o MatrixConnect associará o atributo a todas as ocorrências da amostra indicada, em todos os instrumentos aos quais esteja a amostra vinculada. É necessário, entretanto, que o atributo esteja definido no MatrixConnect para o instrumento em questão; caso contrário, mesmo que a amostra esteja vinculada ao instrumento, o atributo será desconsiderado. (índice = 27)
        /// </summary>
        [StringLength(6, MinimumLength = 6)]
        private string instrumento = string.Empty.NormalizeProperty(6);
        public string Instrumento
        {
            get => instrumento;
            set => instrumento = value.NormalizeProperty(6);
        }

        /// <summary>
        /// Código do atributo, conforme definido no cadastro de atributos do MatrixConnect. (índice = 33)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string attributo = string.Empty.NormalizeProperty(8);
        public string Attributo
        {
            get => attributo;
            set => attributo = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Valor assumido pelo atributo. (índice = 41)
        /// </summary>
        [Required()]
        [StringLength(80, MinimumLength = 80)]
        private string valor = string.Empty.NormalizeProperty(80);
        public string Valor
        {
            get => valor;
            set => valor = value.NormalizeProperty(80);
        }

        /// <summary>
        ///Índice = 121
        /// </summary>
        public string Reservado121 { get; set; } = string.Empty.PadLeft(128, ' ');

        /// <summary>
        ///Índice = 249
        /// </summary>
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; } = string.Empty.PadLeft(2, ' ');

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    Amostra +
                    Reservado15 +
                    Instrumento +
                    Attributo +
                    Valor +
                    Reservado121;

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        #endregion
    }

    public class DadosExtendidos : IMatrix, IMatrixEnvio
    {
        #region Properties
        /// <summary>
        /// Constante "13". Indica que esta linha contém outros dados da amostra (extensão da linha tipo 10). (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)13;

        /// <summary>
        /// Identificação da amostra, atribuída pelo LIS. (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string amostra = string.Empty.NormalizeProperty(12);
        public string Amostra
        {
            get => amostra;
            set => amostra = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 15
        /// </summary>
        public string Reservado15 { get; } = string.Empty.PadLeft(12, ' ');

        /// <summary>
        /// Como uma amostra pode, em determinado momento, estar vinculada a um ou mais instrumentos, o LIS pode indicar que os dados sendo recebido aplicam-se apenas ao instrumento designado neste campo. Caso este campo seja enviado pelo LIS em branco, o MatrixConnect associará os dados a todas as ocorrências da amostra indicada, em todos os instrumentos aos quais esteja a amostra vinculada. (alguns desses dados, para serem aceitos, dependem de configuração específica no MatrixConnect). (índice = 27)
        /// </summary>
        [StringLength(6, MinimumLength = 6)]
        private string instrumento = string.Empty.NormalizeProperty(6);
        public string Instrumento
        {
            get => instrumento;
            set => instrumento = value.NormalizeProperty(6);
        }

        /// <summary>
        ///  Identifica se qual é código pelo qual a amostra será referenciada no instrumento. Este campo é utilizado para instrumentos que não trabalham com a identificação da amostra propriamente dita, mas sim com uma numeração interna (geralmente um número sequencial do próprio instrumento). Este dado apenas será recebido, se no MatrixConnect o instrumento estiver configurado para trabalhar com identificação interna de amostra. Além de poder ser enviado pelo LIS, este campo poderá ser editado posteriormente pelo usuário. (índice = 33)
        /// </summary>
        [StringLength(18, MinimumLength = 18)]
        private string codigoAmostraNoInstrumento = string.Empty.NormalizeProperty(18);
        public string CodigoAmostraNoInstrumento
        {
            get => codigoAmostraNoInstrumento;
            set => codigoAmostraNoInstrumento = value.NormalizeProperty(18);
        }

        /// <summary>
        ///Índice = 51
        /// </summary>
        public string Reservado51 { get; } = string.Empty.PadLeft(198, ' ');

        /// <summary>
        ///Índice = 249
        /// </summary>
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; } = string.Empty.PadLeft(2, ' ');

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    Amostra +
                    Reservado15 +
                    Instrumento +
                    CodigoAmostraNoInstrumento +
                    Reservado51;

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        #endregion
    }

    /// <summary>
    /// Opcional.
    /// </summary>
    public class ResultadoAnterior : IMatrix, IMatrixEnvio
    {
        #region Propriedades
        /// <summary>
        /// Constante "14". Indica que está linha contém um resultado anterior do paciente. (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)14;

        /// <summary>
        ///  Identificação atual da amostra em que serão gravados os resultados anteriores. (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string amostra = string.Empty.NormalizeProperty(12);
        public string Amostra
        {
            get => amostra;
            set => amostra = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 15
        /// </summary>
        public string Reservado15 { get; } = string.Empty.PadLeft(6, ' ');

        /// <summary>
        /// Identificação anterior da amostra que possui resultados anteriores. (índice = 21)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string identificacaoAnterior = string.Empty.NormalizeProperty(12);
        public string IdentificacaoAnterior
        {
            get => identificacaoAnterior;
            set => identificacaoAnterior = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 33
        /// </summary>
        public string Reservado33 { get; } = string.Empty.PadLeft(6, ' ');

        /// <summary>
        /// Campo opcional usada na gravação do resultado. Caso ele seja omitido, o MatrixConnect irá gravar o resultado anterior em todos os instrumentos em que for encontrado o mesmo número de amostra. (índice = 39)
        /// </summary>
        [StringLength(6, MinimumLength = 6)]
        private string instrumento = string.Empty.NormalizeProperty(6);
        public string Instrumento
        {
            get => instrumento;
            set => instrumento = value.NormalizeProperty(6);
        }

        /// <summary>
        /// Campo opcional usado para a consistência do resultado. Caso ele seja enviado, o MatrixConnect irá verificar se o registro é o mesmo que se encontra na amostra atual que está no MatrixConnect. (índice = 45)
        /// </summary>
        [StringLength(12, MinimumLength = 12)]
        private string registroPaciente = string.Empty.NormalizeProperty(12);
        public string RegistroPaciente
        {
            get => registroPaciente;
            set => registroPaciente = value.NormalizeProperty(12);
        }

        /// <summary>
        /// Identificação do exame no LIS. Caso esta identificação não esteja cadastrada no MatrixConnect, o resultado será rejeitado. (índice = 57)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string exameLIS = string.Empty.NormalizeProperty(8);
        public string ExameLIS
        {
            get => exameLIS;
            set => exameLIS = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Identificação do parâmetro no LIS. Caso esta identificação não esteja cadastrada no MatrixConnect, o resultado será rejeitado. (índice = 65)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string parametroLIS = string.Empty.NormalizeProperty(8);
        public string ParametroLIS
        {
            get => parametroLIS;
            set => parametroLIS = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Resultado do parâmetro na amostra anterior. (índice = 73)
        /// </summary>
        [Required()]
        [StringLength(80, MinimumLength = 80)]
        private string resultado = string.Empty.NormalizeProperty(80);
        public string Resultado
        {
            get => resultado;
            set => resultado = value.NormalizeProperty(80);
        }

        /// <summary>
        ///Índice = 153
        /// </summary>
        public string Reservado153 { get; } = string.Empty.PadLeft(64, ' ');

        /// <summary>
        /// Data do pedido da amostra anterior. (índice = 217; formato AAAAMMDD)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string dataPedido = string.Empty.NormalizeProperty(8);
        public string DataPedido
        {
            get => dataPedido;
            set => dataPedido = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Hora do pedido da amostra anterior. (índice = 225; formato HHMM)
        /// </summary>
        [Required()]
        [StringLength(4, MinimumLength = 4)]
        private string horaPedido = string.Empty.NormalizeProperty(4);
        public string HoraPedido
        {
            get => horaPedido;
            set => horaPedido = value.NormalizeProperty(4);
        }

        /// <summary>
        ///Índice = 229
        /// </summary>
        public string Reservado229 { get; } = string.Empty.PadLeft(20, ' ');

        /// <summary>
        ///Índice = 249
        /// </summary>
        [Required()]
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; } = string.Empty.PadLeft(2, ' ');

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    Amostra +
                    Reservado15 +
                    IdentificacaoAnterior +
                    Reservado33 +
                    Instrumento +
                    RegistroPaciente +
                    ExameLIS +
                    ParametroLIS +
                    Resultado +
                    Reservado153 +
                    DataPedido +
                    HoraPedido +
                    Reservado229;

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        #endregion
    }

    /// <summary>
    /// Opcional.
    /// </summary>
    public class AtributosAmostraAnterior : IMatrix, IMatrixEnvio
    {
        #region Propriedades
        /// <summary>
        ///  Constante "15". Indica que está linha contém dados de atributo da amostra anterior. (índice = 1)
        /// </summary>
        public TipoLinha Tipo { get; } = (TipoLinha)15;

        /// <summary>
        /// Identificação atual da amostra em que serão gravados os resultados anteriores (índice = 3)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string amostra = string.Empty.NormalizeProperty(12);
        public string Amostra
        {
            get => amostra;
            set => amostra = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 15
        /// </summary>
        public string Reservado15 { get; } = string.Empty.PadLeft(6, ' ');

        /// <summary>
        /// Identificação anterior da amostra que possui resultados anteriores. (índice = 21)
        /// </summary>
        [Required()]
        [StringLength(12, MinimumLength = 12)]
        private string identificacaoAnterior = string.Empty.NormalizeProperty(12);
        public string IdentificacaoAnterior
        {
            get => identificacaoAnterior;
            set => identificacaoAnterior = value.NormalizeProperty(12);
        }

        /// <summary>
        ///Índice = 33
        /// </summary>
        public string Reservado33 { get; } = string.Empty.PadLeft(6, ' ');

        /// <summary>
        /// Campo opcional usada na gravação do resultado. Caso ele seja omitido, o MatrixConnect irá gravar o resultado anterior em todos os instrumentos em que for encontrado o mesmo número de amostra .(índice = 39)
        /// </summary>
        [StringLength(6, MinimumLength = 6)]
        private string instrumento = string.Empty.NormalizeProperty(6);
        public string Instrumento
        {
            get => instrumento;
            set => instrumento = value.NormalizeProperty(6);
        }

        /// <summary>
        /// Campo opcional usado para a consistência do resultado. Caso ele seja enviado, o MatrixConnect irá verificar se o registro é o mesmo que se encontra na amostra atual que está no MatrixConnect. (índice = 45)
        /// </summary>
        [StringLength(12, MinimumLength = 12)]
        private string registroPaciente = string.Empty.NormalizeProperty(12);
        public string RegistroPaciente
        {
            get => registroPaciente;
            set => registroPaciente = value.NormalizeProperty(12);
        }

        /// <summary>
        /// Identificação do atributo na amostra anterior. Caso o atributo não esteja cadastrado no MatrixConnect, o atributo será rejeitado. (índice = 57)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string attributo = string.Empty.NormalizeProperty(8);
        public string Attributo
        {
            get => attributo;
            set => attributo = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Valor do atributo na amostra anterior. (índice = 65)
        /// </summary>
        [Required()]
        [StringLength(80, MinimumLength = 80)]
        private string valor = string.Empty.NormalizeProperty(80);
        public string Valor
        {
            get => valor;
            set => valor = value.NormalizeProperty(80);
        }

        /// <summary>
        ///Índice = 145
        /// </summary>
        public string Reservado145 { get; } = string.Empty.PadLeft(72, ' ');

        /// <summary>
        /// Data do pedido da amostra anterior. (índice = 217; formato AAAAMMDD)
        /// </summary>
        [Required()]
        [StringLength(8, MinimumLength = 8)]
        private string dataPedido = string.Empty.NormalizeProperty(8);
        public string DataPedido
        {
            get => dataPedido;
            set => dataPedido = value.NormalizeProperty(8);
        }

        /// <summary>
        /// Hora do pedido da amostra anterior. (índice = 225; formato HHMM)
        /// </summary>
        [Required()]
        [StringLength(4, MinimumLength = 4)]
        private string horaPedido = string.Empty.NormalizeProperty(4);
        public string HoraPedido
        {
            get => horaPedido;
            set => horaPedido = value.NormalizeProperty(4);
        }

        /// <summary>
        ///Índice = 229
        /// </summary>
        public string Reservado229 { get; } = string.Empty.PadLeft(20, ' ');

        /// <summary>
        ///Índice = 249
        /// </summary>
        [Required()]
        [StringLength(2, MinimumLength = 2)]
        public string DigitosVerificacao { get; private set; } = string.Empty.PadLeft(2, ' ');

        public string Linha { get; private set; }
        #endregion

        #region Métodos
        public RetornoMatrixConnect FormatarLinha()
        {
            RetornoMatrixConnect rmc = new RetornoMatrixConnect();
            rmc.bitSucesso = true;

            try
            {
                Linha =
                    (int)Tipo +
                    Amostra +
                    Reservado15 +
                    IdentificacaoAnterior +
                    Reservado33 +
                    Instrumento +
                    RegistroPaciente +
                    Attributo +
                    Valor +
                    Reservado145 +
                    DataPedido +
                    HoraPedido +
                    Reservado229;

                DigitosVerificacao = Util.CalcularModulo256(Linha);
                Linha += DigitosVerificacao;

                return rmc;
            }
            catch (Exception ex)
            {
                rmc.bitSucesso = false;
                rmc.Mensagem = ex.Message;
                rmc.Excecao = ex;

                return rmc;
            }
        }
        #endregion
    }
}