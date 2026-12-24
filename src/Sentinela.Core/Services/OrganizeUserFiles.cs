using Microsoft.Extensions.Logging;
using Sentinela.Core.Abstraction;
using Sentinela.Core.Results;

namespace Sentinela.Core.Services;

internal class OrganizeUserFiles(ILogger<OrganizeUserFiles> logger) : IOrganizeUserFiles
{
    private readonly ILogger<OrganizeUserFiles> _logger = logger;
    
    // Esse método posteriormente deve apontar para os diretórios do usuário
    private readonly Dictionary<string, string> _destinationByExtension = new()
    {
        [".jpg"] = "/home/kauan/Pictures",
        [".jpeg"] = "/home/kauan/Pictures",
        [".png"] = "/home/kauan/Pictures",
    };

    public IReadOnlyList<FileMovement> Execute(DirectoryInfo directory)
    {
        var movements = new List<FileMovement>();
        
        foreach (var file in directory.EnumerateFiles())
        {
            if (MoveFile(file) is { } movement)
                movements.Add(movement);
        }

        return movements;
    }

    /// <summary>
    /// Método usado para mover os arquivos
    /// </summary>
    /// <param name="source">É o arquivo atual do tipo FileInfo</param>
    /// <returns>Retorna <see cref="FileMovement"/> ou null</returns>
    private FileMovement? MoveFile(FileInfo source)
    {
        if (!_destinationByExtension.TryGetValue(source.Extension, out var destination))
        {
            _logger.LogWarning("Não encontrou destino para o arquivo: {Name}",  source.Name);
            return null;
        }

        var target = Path.Combine(destination, source.Name);

        if (Path.Exists(target))
        {
            _logger.LogWarning("Já existe um arquivo {Target}; {FileName} não foi movido", target, source.FullName);
            return null;
        }
        
        try
        {
            Directory.CreateDirectory(destination);
            var fileName = source.FullName;
            File.Move(fileName, target);

            _logger.LogInformation("O arquivo {FileName} foi movido para {Destination}", fileName, destination);

            return new FileMovement(source.Name, new DirectoryInfo(destination));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogError(ex, "Falha ao mover {FileName}", source.FullName);
            return null;
        }
    }
}