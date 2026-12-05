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

    protected TResult Query<TResult>(string operation, Func<TResult> query)
    {
        try
        {
            return query();
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при выполнении операции: {Operation}", operation);
            throw;
        }
    }

    protected void Execute(string operation, Action command)
    {
        try
        {
            command();
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при выполнении операции: {Operation}", operation);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }
}
