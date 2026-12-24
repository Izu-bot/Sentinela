using Sentinela.Core.Results;

namespace Sentinela.Core.Abstraction;

public interface IOrganizeUserFiles
{
    /// <summary>
    /// Método responsável por organizar o diretório e retornar uma lista somente leitura dos arquivos movimentados
    /// </summary>
    /// <param name="directory">Diretório a ser organizado</param>
    /// <returns>Lista de <see cref="FileMovement"/>, um para cada arquivo movido</returns>
    IReadOnlyList<FileMovement> Execute(DirectoryInfo directory);
}