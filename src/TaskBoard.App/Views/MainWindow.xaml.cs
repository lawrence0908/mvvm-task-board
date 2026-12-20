using System.Windows;

namespace TaskBoard.App.Views;

/// <summary>
/// The main window of the task board. Its behaviour will live in the view model it is bound to,
/// so this class has no code of its own.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class and builds the controls from the XAML.
    /// </summary>
    public MainWindow()
    {
        // Build the controls declared in MainWindow.xaml.
        InitializeComponent();
    }
}
