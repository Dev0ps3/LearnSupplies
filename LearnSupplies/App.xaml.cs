namespace LearnSupplies;

public partial class App : Application
{
    // We "inject" AppShell here instead of creating it with 'new'
    public App(AppShell shell)
    {
        InitializeComponent();

        MainPage = shell;
    }
}