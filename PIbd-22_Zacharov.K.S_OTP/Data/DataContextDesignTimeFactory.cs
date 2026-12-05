using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Logging.Abstractions;

namespace Pibd_22_Zacharov.K.S_OTP;

public class DataContextDesignTimeFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args)
    {
        var configuration = AppConfigurationBuilder.Build(Directory.GetCurrentDirectory());

        return new DataContext(configuration, NullLoggerFactory.Instance);
    }
}
