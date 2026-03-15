using System.Data;
using Microsoft.Data.Sqlite;
using log4net;

namespace Teledon;

public class DbUtils
{
    private readonly IDictionary<string, string> _props;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(DbUtils));

    private IDbConnection? _instance;

    public DbUtils(IDictionary<string, string> props)
    {
        _props = props;
    }

    private IDbConnection GetNewConnection()
    {
        Logger.Info("Getting new connection...");

        var url = _props["ConnectionString"];
        var user = _props.ContainsKey("User") ? _props["User"] : null;
        var pass = _props.ContainsKey("Password") ? _props["Password"] : null;

        Logger.Info($"Trying to connect to database ... {url}");
        Logger.Info($"User: {user}");
        Logger.Info($"Password: {pass}");

        IDbConnection connection;

        if (user != null && pass != null)
        {
            // For databases that need user/pass appended to connection string
            connection = new SqliteConnection($"{url};User={user};Password={pass}");
        }
        else
        {
            connection = new SqliteConnection(url);
        }

        connection.Open();
        Logger.Info("Connection opened successfully.");
        return connection;
    }

    public IDbConnection GetConnection()
    {
        Logger.Info("Getting connection...");
        try
        {
            if (_instance == null || _instance.State == ConnectionState.Closed)
                _instance = GetNewConnection();
        }
        catch (Exception e)
        {
            Logger.Error(e);
            Console.WriteLine("Error DB " + e);
        }

        Logger.Info($"Exiting with connection {_instance}");
        return _instance!;
    }
}
