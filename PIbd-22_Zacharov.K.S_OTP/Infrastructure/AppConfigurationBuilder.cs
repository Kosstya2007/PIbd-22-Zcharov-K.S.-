using Microsoft.Extensions.Configuration;

namespace Pibd_22_Zacharov.K.S_OTP;

public static class AppConfigurationBuilder
{
    private const string ConfigurationFileName = "appsettings.json";

    public static IConfiguration Build(string basePath)
    {
        return new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile(ConfigurationFileName, optional: false, reloadOnChange: false)
            .Build();
    }
}
