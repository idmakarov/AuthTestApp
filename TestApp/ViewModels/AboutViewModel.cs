namespace TestApp.ViewModels;

public class AboutViewModel : PageViewModelBase
{
    public string DeveloperName => "Иван Макаров";
    public string Position => ".NET Frontend Developer (Avalonia UI)";
    public string GitHubText => "https://github.com/idmakarov/AuthTestApp";
    public string GitHubUrl => "https://github.com/idmakarov/AuthTestApp";
    public string TelegramText => "https://t.me/imadiwici";
    public string TelegramUrl => "https://t.me/imadiwici";

    public AboutViewModel()
    {
        Title = "О разработчике (View_2)";
    }
}