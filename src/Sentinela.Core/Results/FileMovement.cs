namespace Sentinela.Core.Results;

/// <summary>
/// Resultado para movimentação de arquivo
/// </summary>
/// <param name="Archive">Arquivo que foi alterado</param>
/// <param name="TypeExtension">Extensão do arquivo alterado</param>
/// <param name="DestinationDirectory">Destino para o qual o arquivo foi movido</param>
public sealed record FileMovement(string Archive, string TypeExtension, DirectoryInfo DestinationDirectory);