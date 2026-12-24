using System.CommandLine;
using Sentinela.Core.Abstraction;

namespace Sentinela.Cli.Commands;

internal sealed class OrganizeUserFilesCommand : Command
{
    public OrganizeUserFilesCommand(IOrganizeUserFiles organizeUserFiles) 
        : base("organizar", "Organiza os arquivos em um diretório. " +
                            "Os arquivos são redirecionados para caminho_do_diretorio/Sentinela")
    {
        var folder = new Argument<DirectoryInfo>("folder")
        {
            Description = "Diretório a ser organizado",
            DefaultValueFactory = _ => new DirectoryInfo(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"))
        };
        folder.AcceptExistingOnly();
        
        var verboseOption = new Option<bool>("--verbose", "-v")
        {
            Description = "Mostra cada item movido"
        };
        
        Arguments.Add(folder);
        Options.Add(verboseOption);

        SetAction(result =>
        {
            var movements = organizeUserFiles.Execute(result.GetValue(folder)!);
            
            // Foreach nos resultados.
            if (!result.GetValue(verboseOption)) return;
            
            foreach(var movement in movements)
                Console.WriteLine($"{movement.Archive} -> {movement.DestinationDirectory}");
        });
    }
}