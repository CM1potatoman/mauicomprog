using Microsoft.Extensions.DependencyInjection;

namespace MAUIApp7;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        string dbPath = FileAccessHelper.GetLocalFilePath("class.db3");
        builder.Services.AddSingleton<StudentRepository>(s =>
            ActivatorUtilities.CreateInstance<StudentRepository>(s, dbPath));

        return builder.Build();
    }
}