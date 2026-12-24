using Microsoft.Extensions.Logging;
using Sentinela.Core.Abstraction;
using Sentinela.Core.Results;

namespace Sentinela.Core.Services;

internal class OrganizeUserFiles(ILogger<OrganizeUserFiles> logger) : IOrganizeUserFiles
{
    private static readonly Dictionary<string, string> DestinationByExtension = BuildDestinationsByExtension();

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
        if (!DestinationByExtension.TryGetValue(source.Extension, out var destination))
        {
            logger.LogWarning("Não encontrou destino para o arquivo: {Name}",  source.Name);
            return null;
        }

        var target = Path.Combine(destination, source.Name);

        if (Path.Exists(target))
        {
            logger.LogWarning("Já existe um arquivo {Target}; {FileName} não foi movido", target, source.FullName);
            return null;
        }
        
        try
        {
            Directory.CreateDirectory(destination);
            var fileName = source.FullName;
            File.Move(fileName, target);

            logger.LogInformation("O arquivo {FileName} foi movido para {Destination}", fileName, destination);

            return new FileMovement(source.Name, new DirectoryInfo(destination));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogError(ex, "Falha ao mover {FileName}", source.FullName);
            return null;
        }
    }

    private static Dictionary<string, string> BuildDestinationsByExtension()
    {
        var destination = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        Add(Environment.SpecialFolder.MyPictures,
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".bmp");
        
        Add(Environment.SpecialFolder.MyDocuments,
            ".pdf", ".docx", ".odt", ".xlsx", ".ods", ".pptx", ".txt", ".md");
        
        Add(Environment.SpecialFolder.MyVideos,
            ".mp4", ".mkv", ".webm", ".mov", ".avi");
        
        Add(Environment.SpecialFolder.MyMusic,
            ".mp3", ".flac", ".ogg", ".wav", ".m4a");

        return destination;

        void Add(Environment.SpecialFolder folder, params string[] extensions)
        {
            var path = Path.Combine(
                Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify), "Sentinela");

            foreach (var extension in extensions)
                destination[extension] = path;
        }
    }
}