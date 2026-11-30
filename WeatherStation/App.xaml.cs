using Microsoft.Extensions.DependencyInjection;

namespace WeatherStation
{
    public partial class App : Application
    {
        // Static HttpClient shared across the application (same as AlbumList lab)
        public static HttpClient Http = new();

        // Shared ViewModel so all tabs access the same locations, cache, and settings
        public static WeatherViewModel MainViewModel { get; private set; } = new();

        public App()
        {
            InitializeComponent();
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherStation/1.0");

            // Restore saved theme preference on startup
            bool isDark = Preferences.Default.Get("IsDarkMode", false);
            UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}