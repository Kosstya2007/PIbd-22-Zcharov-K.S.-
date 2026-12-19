using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public static class ContainerConfigurator
{
    public static IContainer Configure()
    {
        var builder = new ContainerBuilder();

        RegisterInfrastructure(builder);
        RegisterRepositories(builder);
        RegisterReports(builder);
        RegisterForms(builder);

        return builder.Build();
    }

    private static void RegisterInfrastructure(ContainerBuilder builder)
    {
        var configuration = AppConfigurationBuilder.Build(AppContext.BaseDirectory);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        builder.RegisterInstance(configuration).As<IConfiguration>();
        builder.RegisterInstance(new SerilogLoggerFactory(Log.Logger)).As<ILoggerFactory>();
        builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();
        builder.RegisterType<DataContext>().AsSelf().InstancePerDependency();
    }

    private static void RegisterRepositories(ContainerBuilder builder)
    {
        builder.RegisterType<WeekDayRepository>().As<IWeekDayRepository>();
        builder.RegisterType<AircraftRepository>().As<IAircraftRepository>();
        builder.RegisterType<FlightRepository>().As<IFlightRepository>();
        builder.RegisterType<FlightOperationRepository>().As<IFlightOperationRepository>();
        builder.RegisterType<DailySalesRepository>().As<IDailySalesRepository>();
    }

    private static void RegisterReports(ContainerBuilder builder)
    {
        builder.RegisterType<WordBuilder>().AsSelf();
        builder.RegisterType<ExcelBuilder>().AsSelf();
        builder.RegisterType<PdfBuilder>().AsSelf();
        builder.RegisterType<ReferenceBooksWordReport>().AsSelf();
        builder.RegisterType<FlightOperationsExcelReport>().AsSelf();
        builder.RegisterType<DailySalesPdfReport>().AsSelf();
    }

    private static void RegisterForms(ContainerBuilder builder)
    {
        builder.RegisterType<MainForm>().AsSelf();
        builder.RegisterType<AircraftListForm>().AsSelf();
        builder.RegisterType<AircraftEditForm>().AsSelf();
        builder.RegisterType<FlightListForm>().AsSelf();
        builder.RegisterType<FlightEditForm>().AsSelf();
        builder.RegisterType<FlightOperationListForm>().AsSelf();
        builder.RegisterType<FlightOperationAddForm>().AsSelf();
        builder.RegisterType<DailySalesListForm>().AsSelf();
        builder.RegisterType<DailySalesAddForm>().AsSelf();
        builder.RegisterType<ReferenceBooksReportForm>().AsSelf();
        builder.RegisterType<FlightOperationsReportForm>().AsSelf();
        builder.RegisterType<DailySalesReportForm>().AsSelf();
    }
}
