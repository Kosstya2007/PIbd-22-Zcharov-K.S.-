using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public abstract class RepositoryBase
{
    protected RepositoryBase(DataContext dataContext, ILogger logger)
    {
        DataContext = dataContext;
        Logger = logger;
    }

    protected DataContext DataContext { get; }

    protected ILogger Logger { get; }
}
