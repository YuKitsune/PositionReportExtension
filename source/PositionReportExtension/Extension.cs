using System.IO;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PositionReportExtension.Core;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Core.BackgroundWork;
using VatSysExtensions.Hosting;
using VatSysExtensions.MediatR;
using VatSysExtensions.Messaging;
using VatSysExtensions.Windows;

namespace PositionReportExtension;

/// <summary>
/// The vatSys extension. The vatSys Extension Host starts and stops it while vatSys runs.
/// </summary>
public class Extension : IExtension
{
#if DEBUG
    public const string Name = "Position Report - Debug";
#else
    public const string Name = "Position Report";
#endif

    /// <summary>
    /// The name that other plugins use to send messages to this extension.
    /// Should be the same as the ID in extension.json.
    /// </summary>
    public const string MailboxName = "dev.eoinmotherway.position-report";

    // The actions that undo things performed during startup, in the opposite sequence of the startup
    readonly Stack<Action> _stopActions = new();

    IMediator _mediator = null!;

    // The service collection already contains the logging services and ExtensionContext
    public void ConfigureExtension(IServiceCollection services, ExtensionContext context)
    {
        services
            // Write logs to a file in the vatSys Files folder, with a new file each day
            .AddLogging(logging => logging.AddFile(Path.Combine(Helpers.GetFilesFolder(), "PositionReportExtension-{Date}.log")))
            .AddErrorWindow(Name)
            .AddWindowManager()
            .AddWorkQueue()
            .AddPluginMessenger(MailboxName)
            .AddMediatR(c => c
                .RegisterServicesFromAssembly(typeof(Extension).Assembly)
                .RegisterServicesFromAssembly(typeof(Levels).Assembly))
            .AddSingleton<PositionReportWindow>();
    }

    public Task StartAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        _mediator = serviceProvider.GetRequiredService<IMediator>();

        // A right-click on the CFL opens the position report window
        CflRightClickPatch.Apply(
            serviceProvider.GetRequiredService<PositionReportWindow>(),
            serviceProvider.GetRequiredService<IErrorWindow>());
        _stopActions.Push(CflRightClickPatch.Remove);

        // Connect the MediatR handlers that have [PluginMessageHandler] to the messages from other plugins.
        // Make sure you add all the handlers here before you start the messenger.
        var messenger = serviceProvider.GetRequiredService<IPluginMessenger>();
        var handlers = messenger.SubscribeHandlers(
            typeof(Extension).Assembly,
            _mediator,
            new JsonMessageSerializer());
        _stopActions.Push(handlers.Dispose);
        messenger.Start();

        serviceProvider.GetRequiredService<ILogger<Extension>>().LogInformation("{Name} started", Name);
        return Task.CompletedTask;
    }

    // Undo all that StartAsync did.
    // After the extension is stopped, the extension host will dispose all services registered in IServiceProvider for
    // you, so the messenger closes its mailbox, the work queue stops, etc.
    // Anything you've configured yourself, or anything non-IDisposable that needs to be undone should be done here.
    public Task StopAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        while (_stopActions.Count > 0)
            _stopActions.Pop()();

        return Task.CompletedTask;
    }
}
