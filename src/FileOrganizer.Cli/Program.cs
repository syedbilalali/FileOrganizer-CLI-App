using System.Reflection;
using FileOrganizer.Application.Configuration;
using FileOrganizer.Application.Scanning;
using FileOrganizer.Infrastructure.Scanning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using System.CommandLine;

namespace FileOrganizer.Cli;

internal static class Program
{
    private const string ApplicationName = "AI File Organizer";

    public static async Task<int> Main(string[] args)
    {
        using IHost host = BuildHost();
        await host.StartAsync();

        try
        {
            RootCommand rootCommand = CreateRootCommand(host);
            return await rootCommand.Parse(args).InvokeAsync();
        }
        finally
        {
            await host.StopAsync();
        }
    }

    private static IHost BuildHost()
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(
            new HostApplicationBuilderSettings
            {
                Args = [],
                ContentRootPath = AppContext.BaseDirectory
            });

        builder.Services.Configure<FileOrganizerOptions>(
            builder.Configuration.GetSection(FileOrganizerOptions.SectionName));
        builder.Services.AddSingleton<IDriveRootResolver, DriveRootResolver>();
        builder.Services.AddSingleton<IFileScanner, DirectoryFileScanner>();
        builder.Services.AddSingleton<ScanDriveUseCase>();

        builder.Logging.ClearProviders();
        builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
        builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);

        return builder.Build();
    }

    private static RootCommand CreateRootCommand(IHost host)
    {
        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.1.0";
        var rootCommand = new RootCommand("AI-powered file organization CLI. Drive scanning is read-only.");
        rootCommand.SetAction(_ =>
        {
            AnsiConsole.MarkupLine("Use [cyan]--help[/] to list available commands.");
            return 0;
        });

        rootCommand.Subcommands.Add(CreateHealthCommand(host, version));
        rootCommand.Subcommands.Add(CreateScanCommand(host));

        foreach (string commandName in new[]
                 {
                     "analyze", "recommend", "preview", "organize",
                     "undo", "report", "history", "config"
                 })
        {
            rootCommand.Subcommands.Add(CreateNotImplementedCommand(commandName));
        }

        return rootCommand;
    }

    private static Command CreateHealthCommand(IHost host, string version)
    {
        var command = new Command("health", "Check that the application host starts and is responsive.");
        command.SetAction(_ =>
        {
            ILogger logger = host.Services.GetRequiredService<ILoggerFactory>()
                .CreateLogger("FileOrganizer.Health");
            logger.LogInformation("Health check succeeded for {ApplicationName} version {Version}", ApplicationName, version);
            AnsiConsole.MarkupLine($"[green]Healthy[/] — {ApplicationName} {version}; host is running.");
            return 0;
        });
        return command;
    }

    private static Command CreateScanCommand(IHost host)
    {
        var driveArgument = new Argument<string>("drive")
        {
            Description = "Drive letter to scan, for example C or C:."
        };
        var depthArgument = new Argument<int>("depth")
        {
            Description = "Maximum child-directory levels to visit; 0 scans files in the drive root only."
        };
        var command = new Command("scan", "List file metadata on a selected drive up to the requested depth.");
        command.Arguments.Add(driveArgument);
        command.Arguments.Add(depthArgument);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            string? drive = parseResult.GetValue(driveArgument);
            if (drive is null)
            {
                AnsiConsole.MarkupLine("[red]A drive letter is required.[/]");
                return 2;
            }

            int depth = parseResult.GetValue(depthArgument);
            ScanDriveUseCase scanDrive = host.Services.GetRequiredService<ScanDriveUseCase>();
            long fileCount = 0;

            try
            {
                AnsiConsole.WriteLine($"Scanning drive {drive} to depth {depth} (read-only)...");
                await foreach (ScannedFile file in scanDrive
                                   .ScanAsync(drive, depth, cancellationToken)
                                   .ConfigureAwait(false))
                {
                    AnsiConsole.WriteLine(
                        $"{file.FullPath}\t{file.Classification.Extension}\t{file.Classification.Category}\t{file.SizeBytes} bytes\t{file.LastModifiedUtc:O}");
                    fileCount++;
                }

                AnsiConsole.MarkupLine($"[green]Scan finished.[/] Files found: {fileCount}. Check warning logs for skipped entries.");
                return 0;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                AnsiConsole.MarkupLine($"[yellow]Scan cancelled.[/] Files found before cancellation: {fileCount}.");
                return 130;
            }
            catch (Exception exception) when (
                exception is ArgumentException or IOException or UnauthorizedAccessException)
            {
                AnsiConsole.MarkupLine($"[red]Scan failed:[/] {Markup.Escape(exception.Message)}");
                return 2;
            }
        });

        return command;
    }

    private static Command CreateNotImplementedCommand(string name)
    {
        var command = new Command(name, $"{name} workflow (not implemented yet).");
        command.SetAction(_ =>
        {
            AnsiConsole.MarkupLine($"[yellow]{name} is not implemented yet.[/]");
            return 2;
        });
        return command;
    }
}
