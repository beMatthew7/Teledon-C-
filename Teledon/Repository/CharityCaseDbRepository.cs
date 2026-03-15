using System.Data;
using log4net;
using Teledon.Domain;

namespace Teledon.Repository;

public class CharityCaseDbRepository : ICharityCaseRepository
{
    private readonly DbUtils _dbUtils;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(CharityCaseDbRepository));

    public CharityCaseDbRepository(IDictionary<string, string> props)
    {
        Logger.Info($"Initializing CharityCaseDbRepository with properties: {props}");
        _dbUtils = new DbUtils(props);
    }

    public CharityCase FindOne(long id)
    {
        Logger.Debug($"Finding charity case by id {id}");
        var connection = _dbUtils.GetConnection();
        CharityCase? charityCase = null;

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from CharityCases where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var name = reader.GetString(reader.GetOrdinal("name"));
                var totalAmount = reader.GetDouble(reader.GetOrdinal("totalAmount"));
                charityCase = new CharityCase(name, totalAmount)
                {
                    Id = id
                };
            }
        }

        Logger.Debug($"Exiting with charity case {charityCase}");
        return charityCase!;
    }

    public IEnumerable<CharityCase> FindAll()
    {
        Logger.Debug("Finding all charity cases");
        var connection = _dbUtils.GetConnection();
        var charityCases = new List<CharityCase>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from CharityCases";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var name = reader.GetString(reader.GetOrdinal("name"));
                var totalAmount = reader.GetDouble(reader.GetOrdinal("totalAmount"));
                var charityCase = new CharityCase(name, totalAmount)
                {
                    Id = id
                };
                charityCases.Add(charityCase);
            }
        }

        Logger.Debug($"Exiting with {charityCases}");
        return charityCases;
    }

    public CharityCase Save(CharityCase entity)
    {
        Logger.Debug($"Saving charity case {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "insert into CharityCases (name, totalAmount) values (@name, @totalAmount)";

            var paramName = command.CreateParameter();
            paramName.ParameterName = "@name";
            paramName.Value = entity.Name;
            command.Parameters.Add(paramName);

            var paramTotalAmount = command.CreateParameter();
            paramTotalAmount.ParameterName = "@totalAmount";
            paramTotalAmount.Value = entity.TotalAmount;
            command.Parameters.Add(paramTotalAmount);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Saved {result} instance");
        }

        // Ia ID-ul generat automat de baza de date si il pune pe entitate
        using (var idCommand = connection.CreateCommand())
        {
            idCommand.CommandText = "select last_insert_rowid()";
            var insertedId = idCommand.ExecuteScalar();
            if (insertedId != null)
            {
                entity.Id = (long)insertedId;
            }
        }

        Logger.Debug($"Exiting save with entity {entity}");
        return entity;
    }

    public CharityCase Delete(long id)
    {
        Logger.Debug($"Deleting charity case with id {id}");
        var charityCase = FindOne(id);
        if (charityCase == null)
        {
            Logger.Debug($"CharityCase with id {id} not found");
            return null!;
        }

        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "delete from CharityCases where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Deleted {result} instance");
        }

        Logger.Debug($"Exiting delete with charity case {charityCase}");
        return charityCase;
    }

    public CharityCase Update(CharityCase entity)
    {
        Logger.Debug($"Updating charity case {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "update CharityCases set name=@name, totalAmount=@totalAmount where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = entity.Id;
            command.Parameters.Add(paramId);

            var paramName = command.CreateParameter();
            paramName.ParameterName = "@name";
            paramName.Value = entity.Name;
            command.Parameters.Add(paramName);

            var paramTotalAmount = command.CreateParameter();
            paramTotalAmount.ParameterName = "@totalAmount";
            paramTotalAmount.Value = entity.TotalAmount;
            command.Parameters.Add(paramTotalAmount);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Updated {result} instance");

            if (result == 0)
            {
                Logger.Debug($"CharityCase with id {entity.Id} not found for update");
                return entity;
            }
        }

        Logger.Debug($"Exiting update with entity {entity}");
        return null!;
    }
}