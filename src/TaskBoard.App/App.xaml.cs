using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaskBoard.App.Views;

namespace TaskBoard.App;

/// <summary>
/// The application, and the composition root: the one place that decides which classes
/// are created and how they are wired together.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// The dependency injection container. It is created at startup and disposed on exit.
    /// </summary>
    /// <remarks>
    /// Stays null until OnStartup builds the container.
    /// </remarks>
    private ServiceProvider? _services;

    /// <summary>
    /// Builds the container, creates the main window from it and shows the window.
    /// </summary>
    /// <param name="e">The startup arguments.</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        // Let WPF finish its own startup work first.
        base.OnStartup(e);

        // Register every class the container may create.
        ServiceCollection collection = new();
        ConfigureServices(collection);

        // Build the container from those registrations.
        _services = collection.BuildServiceProvider();

        // Ask the container for the main window; it creates the window and anything it needs.
        var window = _services.GetRequiredService<MainWindow>();

        // Show the window.
        window.Show();
    }

    /// <summary>
    /// Disposes the container so any disposable services are released.
    /// </summary>
    /// <param name="e">The exit arguments.</param>
    protected override void OnExit(ExitEventArgs e)
    {
        // Release the container and the services it created, if it was built.
        _services?.Dispose();

        // Let WPF finish its own exit work.
        base.OnExit(e);
    }

    /// <summary>
    /// Registers the classes the container can create.
    /// </summary>
    /// <param name="services">The collection to add the registrations to.</param>
    private static void ConfigureServices(IServiceCollection services)
    {
        // Register the main window; a new one is created each time it is requested.
        services.AddTransient<MainWindow>();
    }
}
