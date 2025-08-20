using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Supabase;
using TurismoCR.Servicios;

namespace TurismoCR
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            // 1) Declare builder
            var builder = MauiApp.CreateBuilder();

            // 2) Configure MAUI
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // 3) Initialize Supabase client (string, not Uri):
            var supabaseUrl = "https://zslkgmgttwkvljundzwl.supabase.co";
            var supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InpzbGtnbWd0dHdrdmxqdW5kendsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTM3MzQ5NTIsImV4cCI6MjA2OTMxMDk1Mn0.9Csz3hmQfjTy5SfHj0bWJ79Yp2nb9G1tvTZ36WJVCXU";
            var supabaseClient = new Client(supabaseUrl, supabaseKey);
            supabaseClient.InitializeAsync().GetAwaiter().GetResult();

            // 4) Register in DI
            builder.Services.AddSingleton(supabaseClient);
            builder.Services.AddTransient<SupabaseService>();

            // 5) Build and return
            return builder.Build();
        }
    }
}
