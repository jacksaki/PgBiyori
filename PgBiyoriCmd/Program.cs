namespace PgBiyoriCmd;
using ConsoleAppFramework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging; 
using ZLogger;
internal class Program
{
    static void Main(string[] args)
    {
        var app = ConsoleApp.Create()
            .ConfigureLogging(x =>
            {
                x.ClearProviders();
                x.SetMinimumLevel(LogLevel.Trace);
                x.AddZLoggerConsole();
            }).ConfigureServices(services =>
            {
                services.AddSingleton<AppConfig>(AppConfig.Load());
            });

        app.Add<CreateTableCommand>();
        app.Add<SelectCommand>();
        app.Add<InsertCommand>();
        app.Add<UpdateCommand>();
        app.Add<DeleteCommand>();
        app.Add<DropCommand>();
        app.Add<TableDependencyCommand>();
        app.Run(args);
    }
}
