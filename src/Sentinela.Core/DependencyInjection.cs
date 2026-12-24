using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sentinela.Core.Abstraction;
using Sentinela.Core.Services;
using Serilog;

namespace Sentinela.Core;

public static class DependencyInjection
{
    public static void AddSentinelaCore(this IServiceCollection services)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        
        var serilog = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();
        
        services.AddLogging(logging =>
        {
            logging.AddConfiguration(configuration.GetSection("Logging"));
            logging.AddConsole();
            logging.AddSerilog(serilog, dispose: true);
        });
        
        services.AddSingleton<IOrganizeUserFiles, OrganizeUserFiles>();
    }
}