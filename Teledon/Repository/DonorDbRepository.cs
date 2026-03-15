using System.Data;
using log4net;
using Teledon.Domain;

namespace Teledon.Repository;

public class DonorDbRepository : IDonorRepository
{
    private readonly DbUtils _dbUtils;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(DonorDbRepository));

    public DonorDbRepository(IDictionary<string, string> props)
    {
        Logger.Info($"Initializing DonorDbRepository with properties: {props}");
        _dbUtils = new DbUtils(props);
    }

    public Donor FindOne(long id)
    {
        Logger.Debug($"Finding donor by id {id}");
        var connection = _dbUtils.GetConnection();
        Donor? donor = null;

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Donors where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var address = reader.GetString(reader.GetOrdinal("address"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                donor = new Donor(firstName, lastName, address, phoneNumber)
                {
                    Id = id
                };
            }
        }

        Logger.Debug($"Exiting with donor {donor}");
        return donor!;
    }

    public IEnumerable<Donor> FindAll()
    {
        Logger.Debug("Finding all donors");
        var connection = _dbUtils.GetConnection();
        var donors = new List<Donor>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Donors";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var address = reader.GetString(reader.GetOrdinal("address"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                var donor = new Donor(firstName, lastName, address, phoneNumber)
                {
                    Id = id
                };
                donors.Add(donor);
            }
        }

        Logger.Debug($"Exiting with {donors}");
        return donors;
    }

    public Donor Save(Donor entity)
    {
        Logger.Debug($"Saving donor {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "insert into Donors (firstName, lastName, address, phoneNumber) values (@firstName, @lastName, @address, @phoneNumber)";

            var paramFirstName = command.CreateParameter();
            paramFirstName.ParameterName = "@firstName";
            paramFirstName.Value = entity.FirstName;
            command.Parameters.Add(paramFirstName);

            var paramLastName = command.CreateParameter();
            paramLastName.ParameterName = "@lastName";
            paramLastName.Value = entity.LastName;
            command.Parameters.Add(paramLastName);

            var paramAddress = command.CreateParameter();
            paramAddress.ParameterName = "@address";
            paramAddress.Value = entity.Address;
            command.Parameters.Add(paramAddress);

            var paramPhoneNumber = command.CreateParameter();
            paramPhoneNumber.ParameterName = "@phoneNumber";
            paramPhoneNumber.Value = entity.PhoneNumber;
            command.Parameters.Add(paramPhoneNumber);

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

    public Donor Delete(long id)
    {
        Logger.Debug($"Deleting donor with id {id}");
        var donor = FindOne(id);
        if (donor == null)
        {
            Logger.Debug($"Donor with id {id} not found");
            return null!;
        }

        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "delete from Donors where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Deleted {result} instance");
        }

        Logger.Debug($"Exiting delete with donor {donor}");
        return donor;
    }

    public Donor Update(Donor entity)
    {
        Logger.Debug($"Updating donor {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "update Donors set firstName=@firstName, lastName=@lastName, address=@address, phoneNumber=@phoneNumber where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = entity.Id;
            command.Parameters.Add(paramId);

            var paramFirstName = command.CreateParameter();
            paramFirstName.ParameterName = "@firstName";
            paramFirstName.Value = entity.FirstName;
            command.Parameters.Add(paramFirstName);

            var paramLastName = command.CreateParameter();
            paramLastName.ParameterName = "@lastName";
            paramLastName.Value = entity.LastName;
            command.Parameters.Add(paramLastName);

            var paramAddress = command.CreateParameter();
            paramAddress.ParameterName = "@address";
            paramAddress.Value = entity.Address;
            command.Parameters.Add(paramAddress);

            var paramPhoneNumber = command.CreateParameter();
            paramPhoneNumber.ParameterName = "@phoneNumber";
            paramPhoneNumber.Value = entity.PhoneNumber;
            command.Parameters.Add(paramPhoneNumber);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Updated {result} instance");

            if (result == 0)
            {
                Logger.Debug($"Donor with id {entity.Id} not found for update");
                return entity;
            }
        }

        Logger.Debug($"Exiting update with entity {entity}");
        return null!;
    }

    public IEnumerable<Donor> FindByNameContaining(string nameSubstring)
    {
        Logger.Debug($"Finding donors by name containing {nameSubstring}");
        var connection = _dbUtils.GetConnection();
        var donors = new List<Donor>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "select * from Donors where firstName like @name or lastName like @name";

            var paramName = command.CreateParameter();
            paramName.ParameterName = "@name";
            paramName.Value = $"%{nameSubstring}%";
            command.Parameters.Add(paramName);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var address = reader.GetString(reader.GetOrdinal("address"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                var donor = new Donor(firstName, lastName, address, phoneNumber)
                {
                    Id = id
                };
                donors.Add(donor);
            }
        }

        Logger.Debug($"Exiting with {donors}");
        return donors;
    }
}