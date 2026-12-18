using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.MapControllerRoute("default", "{controller=MyMVC}/{action=Welcome}/{id?}");

if (Environment.GetEnvironmentVariable("MVC_OPEN_BROWSER") == "1")
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        const string url = "http://localhost:5075/MyMVC/Welcome?name=Cenika&numtimes=4";
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception)
        {
            Console.WriteLine("Open this address in your browser: " + url);
        }
    });
}

app.Run();
