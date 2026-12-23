using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Sentinela.Cli.Commands;
using Sentinela.Core.Abstraction;
using Sentinela.Core.Services;

namespace Sentinela.Cli;

public static class CliApp
{

    public static int Main(string[] args)
    {
        var serviceCollection = new ServiceCollection();
        ConfigureService(serviceCollection);
        
        using var provider = serviceCollection.BuildServiceProvider();

        return BuildRootCommand(provider).Parse(args).Invoke();
    }

    private static void ConfigureService(IServiceCollection services)
    {
        services.AddSingleton<IOrganizeUserFiles, OrganizeUserFiles>();
        services.AddSingleton<Command, OrganizeUserFilesCommand>();
    }

    private static RootCommand BuildRootCommand(IServiceProvider provider)
    {
        var root = new RootCommand("Sentinela");
        
        foreach (var command in provider.GetServices<Command>())
            root.Subcommands.Add(command);

        return root;
    }
}