using HomeLibrary.Application;
using HomeLibrary.Infrastructure;
using HomeLibrary.Web.WebForms.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using App = System.Windows.Forms.Application;

namespace HomeLibrary.Web.WebForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(true);

        builder.Services.AddTransient<BooksWinFormsController>();

        App.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        App.EnableVisualStyles();
        App.SetCompatibleTextRenderingDefault(false);

        builder.Services.AddTransient<HomeLibrary.Web.WebForms.Forms.LibraryForm>();


        using var host = builder.Build();
        using var scope = host.Services.CreateScope();


        var mainForm = scope.ServiceProvider.GetRequiredService<Forms.LibraryForm>();
        App.Run(mainForm);
    }
}
