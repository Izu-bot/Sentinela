using System.CommandLine;
using Sentinela.Core.Abstraction;

namespace Sentinela.Cli.Commands;

internal sealed class OrganizeUserFilesCommand : Command
{
    public OrganizeUserFilesCommand(IOrganizeUserFiles organizeUserFiles) 
        : base("organizar", "Organiza os arquivos por diretorio")
    {
        var folder = new Argument<DirectoryInfo>("folder")
        {
            Description = "The directory to save the files to.",
            DefaultValueFactory = _ => new DirectoryInfo(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"))
        };
        folder.AcceptExistingOnly();
        Arguments.Add(folder);

        SetAction(result =>
        {
            foreach (var o in organizeUserFiles.Execute(result.GetValue(folder)!))
                Console.WriteLine($"{o.Archive} -> {o.TypeExtension} -> {o.DestinationDirectory}");
        });
    }
}