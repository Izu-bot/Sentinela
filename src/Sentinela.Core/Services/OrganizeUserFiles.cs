using Sentinela.Core.Abstraction;
using Sentinela.Core.Results;

namespace Sentinela.Core.Services;

public class OrganizeUserFiles : IOrganizeUserFiles
{
    // Esse método posteriormente deve apontar para os diretorios do usuario
    private Dictionary<string, string> _destinationByExtension = new()
    {
        [".jpg"] = "Images",
        [".jpeg"] = "Images",
        [".png"] = "Images",
    };
    public IReadOnlyList<FileMovement> Execute(DirectoryInfo directory)
    {
        foreach (var files in directory.EnumerateFiles())
        {
            Console.WriteLine($"{files.Extension}");
        }

        return [];
    }
}