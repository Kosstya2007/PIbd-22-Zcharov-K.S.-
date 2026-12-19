using PdfSharp;
using Autofac;
using Serilog;


namespace Pibd_22_Zacharov.K.S_OTP;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var container = ContainerConfigurator.Configure();

        try
        {
            using var scope = container.BeginLifetimeScope();
            Application.Run(scope.Resolve<MainForm>());
        }
        finally
        {
            container.Dispose();
            Log.CloseAndFlush();
        }
    }
}
