# InterpretadorProtocoloMatrix

Biblioteca .NET para ler e escrever os arquivos `.RCB` e `.ENV` do protocolo Matrix, usados pelo MatrixConnect na troca
de amostras e resultados com o LIS do laboratório.

[![CI](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/actions/workflows/ci.yml/badge.svg)](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/InterpretadorProtocoloMatrix.svg)](https://www.nuget.org/packages/InterpretadorProtocoloMatrix/)

## Instalação

```powershell
dotnet add package InterpretadorProtocoloMatrix
```

Alvos: `net472` e `net10.0`, sem dependências NuGet.

## O protocolo em uma página

Os arquivos são texto, um registro por linha, com campos de largura fixa. Os dois primeiros caracteres dizem o tipo da
linha. As posições seguem o layout do MatrixConnect: o comentário XML de cada propriedade traz o índice, contado a
partir de 1. As linhas têm 250 posições, e as duas últimas são os dígitos de verificação.

| Sentido | Namespace | Arquivo |
|---|---|---|
| LIS → MatrixConnect | `InterpretadorProtocoloMatrix.Envio` | `.RCB`, gravado por `Util.SalvarArquivoRCB` |
| MatrixConnect → LIS | `InterpretadorProtocoloMatrix.Recebimento` | `.ENV`, lido por `Paciente.ImportarPacientes` |
| MatrixConnect → LIS | `InterpretadorProtocoloMatrix.Log` | ocorrências de log |

### Tipos de linha (`TipoLinha`)

| Código | Classe | Conteúdo |
|---|---|---|
| 10 | `Envio.AmostraEnvio` | amostra e até 20 exames |
| 11 | `Envio.Paciente` / `Recebimento.Paciente` | dados do paciente |
| 12 | `Envio.Atributo` | atributo da amostra (ex.: jejum) |
| 13 | `Envio.DadosExtendidos` | código da amostra no instrumento |
| 14 | `Envio.ResultadoAnterior` | resultado anterior do paciente |
| 15 | `Envio.AtributosAmostraAnterior` | atributo de uma amostra anterior |
| 20 | `Recebimento.AmostraRecebimento` | amostra com resultados |
| 21 | `Recebimento.ResultadoRecebimento` | resultado de um exame |
| 22 | `Recebimento.FimLote` | fim de lote |
| 23 | `Recebimento.FlagRecebimento` | flag de um resultado |
| 24 | `Recebimento.Repeticao` | repetição de um exame |
| 25 | `Recebimento.DadosGrafico` | pontos de gráfico |
| 26 | `Recebimento.DadosAdicionaisGrafico` | pontos adicionais (`TipoDadoAdicional`: `MIN`, `TSH`) |
| 27 | `Recebimento.ArquivoGrafico` | arquivo de gráfico |
| 30 | `Log.OcorrenciaLog` | ocorrência de log (fora do enum: `(TipoLinha)30`) |

## Enviar uma amostra (`.RCB`)

Cada classe de envio tem `FormatarLinha()`, que monta `Linha` a partir das propriedades. Nas propriedades de texto, o
valor é completado com espaços ou truncado no tamanho do campo. Os exames ficam num dicionário (`EXAME0`, `EXAME1`, ...)
e não são ajustados: passe cada código já com 8 posições.

```csharp
using InterpretadorProtocoloMatrix;
using InterpretadorProtocoloMatrix.Envio;

var amostra = new AmostraEnvio
{
    Amostra = "A1",
    Ordem = Ordem.Vazia,   // inclusão ou atualização; há também Reiniciar, Excluir, ExcluirSemResultados e Cancelar
    Agrupamento = "G1",
    HoraColeta = "0930",
    Material = "SORO",
    RegistroPaciente = "P1",
    Origem = "ONCO",
    DataColeta = "20201105"
};
amostra.Exames["EXAME0"] = "GLI".PadRight(8);
amostra.FormatarLinha();

var paciente = new Paciente
{
    RegistroPaciente = "P1",
    Nome = "SILVA, JOSÉ",
    DataNascimento = "19800102",
    Sexo = "M",
    Cor = "B"
};
paciente.AmostrasPaciente.Add(amostra);
paciente.FormatarLinha();

if (paciente.GerarArquivoInterfaceado(out string conteudo)
    && Util.SalvarArquivoRCB(@"C:\MatrixConnect\Entrada", 1, "A1", conteudo, out string mensagem))
{
    // gravado como C:\MatrixConnect\Entrada\<yyyyMMddTHHmmss>_1_A1.RCB
}
```

`GerarArquivoInterfaceado` junta a linha do paciente e as linhas 10 das amostras, nessa ordem. Ele não chama
`FormatarLinha`, então formate cada objeto antes. `SalvarArquivoRCB` cria o diretório se ele não existir.

## Receber resultados (`.ENV`)

```csharp
using InterpretadorProtocoloMatrix.Recebimento;

foreach (var paciente in Paciente.ImportarPacientes(@"C:\MatrixConnect\Saida\lote.ENV"))
    foreach (var amostra in paciente.Amostras)
        foreach (var resultado in amostra.Resultados)
            Console.WriteLine($"{amostra.Amostra.Trim()} {resultado.ExameLIS.Trim()} = {resultado.Resultado.Trim()}");
```

Os campos lidos mantêm a largura do layout, com os espaços; use `Trim()` ao exibir. A importação ignora a régua de
posições (`Util.MatrixRuler`).

Para ler uma linha avulsa, cada classe de recebimento tem `ImportarLinha(string)`.

## Erros: `RetornoMatrixConnect`

`FormatarLinha` e `ImportarLinha` não lançam exceção. Elas devolvem um `RetornoMatrixConnect`:

| Propriedade | Conteúdo |
|---|---|
| `bitSucesso` | `true` se a linha foi montada ou lida |
| `Mensagem` | mensagem da exceção, quando houve falha |
| `Excecao` | a exceção original, quando houve falha (desde a 2.0.0) |

```csharp
var retorno = new FlagRecebimento().ImportarLinha(linha);
if (!retorno.bitSucesso)
    Console.Error.WriteLine(retorno.Excecao);
```

Dois casos fogem dessa regra:

- `Paciente.ImportarPacientes` propaga os erros de arquivo e de formato.
- Os construtores que recebem a linha (`Paciente`, `AmostraRecebimento` e `ResultadoRecebimento`, em `Recebimento`)
  descartam o retorno de `ImportarLinha`.

## Codificação

- O `.ENV` é lido em **Windows-1252**, qualquer que seja o runtime ou a página de código do sistema. No .NET moderno, a
  biblioteca usa o `CodePagesEncodingProvider` sem registrá-lo globalmente.
- O `.RCB` é gravado em **ISO-8859-1**.

Até a 1.0.0.7, a leitura usava `Encoding.Default`. No .NET Framework em Windows pt-BR, ela já dava Windows-1252; no
.NET moderno, daria UTF-8.

## Defeitos conhecidos

Os testes de caracterização registram o comportamento atual, inclusive estes defeitos ainda abertos:

- [#9](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/9): `CalcularModulo256` considera só o último caractere da linha.
- [#10](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/10): `AmostraEnvio` sai com 21 exames (`EXAME0` a `EXAME20`) e 258 posições.
- [#11](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/11): nas linhas 14 e 15, `Reservado15` tem 12 posições e a linha, 236.
- [#12](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/12): `TipoDadoAdicional.Valor` é sempre nulo.
- [#13](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/13): `ImportarPacientes` liga todos os resultados a todas as amostras, e uma linha em branco interrompe a leitura.
- [#14](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/issues/14): campos não preenchidos encurtam a linha, e `GerarArquivoInterfaceado` omite as linhas 12 e 13.

## Compilar e testar

```powershell
dotnet build InterpretadorProtocoloMatrix.sln -c Release
dotnet test InterpretadorProtocoloMatrix.sln -c Release
```

Os testes do `net472` rodam no Windows. O CI roda os dois alvos em `windows-latest`.

## Licença

[MIT](https://github.com/fernandoaugusto21/InterpretadorProtocoloMatrix/blob/master/LICENSE).
