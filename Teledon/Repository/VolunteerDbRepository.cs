using System.Data;
using log4net;
using Teledon.Domain;

namespace Teledon.Repository;

public class VolunteerDbRepository : IVolunteerRepository
{
    private readonly DbUtils _dbUtils;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(VolunteerDbRepository));

    public VolunteerDbRepository(IDictionary<string, string> props)
    {
        Logger.Info($"Initializing VolunteerDbRepository with properties: {props}");
        _dbUtils = new DbUtils(props);
    }

    public Volunteer FindByUsernameAndPassword(string username, string password)
    {
        Logger.Debug($"Finding volunteer by username {username} and password {password}");
        var connection = _dbUtils.GetConnection();
        Volunteer? volunteer = null;

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Volunteers where username=@username and password=@password";

            var paramUsername = command.CreateParameter();
            paramUsername.ParameterName = "@username";
            paramUsername.Value = username;
            command.Parameters.Add(paramUsername);

            var paramPassword = command.CreateParameter();
            paramPassword.ParameterName = "@password";
            paramPassword.Value = password;
            command.Parameters.Add(paramPassword);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var email = reader.GetString(reader.GetOrdinal("email"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                volunteer = new Volunteer(username, password, firstName, lastName, email, phoneNumber)
                {
                    Id = id
                };
            }
        }

        Logger.Debug($"Exiting with volunteer {volunteer}");
        return volunteer!;
    }

    public Volunteer FindOne(long id)
    {
        Logger.Debug($"Finding volunteer by id {id}");
        var connection = _dbUtils.GetConnection();
        Volunteer? volunteer = null;

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Volunteers where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var username = reader.GetString(reader.GetOrdinal("username"));
                var password = reader.GetString(reader.GetOrdinal("password"));
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var email = reader.GetString(reader.GetOrdinal("email"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                volunteer = new Volunteer(username, password, firstName, lastName, email, phoneNumber)
                {
                    Id = id
                };
            }
        }

        Logger.Debug($"Exiting with volunteer {volunteer}");
        return volunteer!;
    }

    public IEnumerable<Volunteer> FindAll()
    {
        Logger.Debug("Finding all volunteers");
        var connection = _dbUtils.GetConnection();
        var volunteers = new List<Volunteer>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Volunteers";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var username = reader.GetString(reader.GetOrdinal("username"));
                var password = reader.GetString(reader.GetOrdinal("password"));
                var firstName = reader.GetString(reader.GetOrdinal("firstName"));
                var lastName = reader.GetString(reader.GetOrdinal("lastName"));
                var email = reader.GetString(reader.GetOrdinal("email"));
                var phoneNumber = reader.GetString(reader.GetOrdinal("phoneNumber"));
                var volunteer = new Volunteer(username, password, firstName, lastName, email, phoneNumber)
                {
                    Id = id
                };
                volunteers.Add(volunteer);
            }
        }

        Logger.Debug($"Exiting with {volunteers}");
        return volunteers;
    }

    public Volunteer Save(Volunteer entity)
    {
        Logger.Debug($"Saving volunteer {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "insert into Volunteers (username, password, firstName, lastName, email, phoneNumber) values (@username, @password, @firstName, @lastName, @email, @phoneNumber)";

            var paramUsername = command.CreateParameter();
            paramUsername.ParameterName = "@username";
            paramUsername.Value = entity.Username;
            command.Parameters.Add(paramUsername);

            var paramPassword = command.CreateParameter();
            paramPassword.ParameterName = "@password";
            paramPassword.Value = entity.Password;
            command.Parameters.Add(paramPassword);

            var paramFirstName = command.CreateParameter();
            paramFirstName.ParameterName = "@firstName";
            paramFirstName.Value = entity.FirstName;
            command.Parameters.Add(paramFirstName);

            var paramLastName = command.CreateParameter();
            paramLastName.ParameterName = "@lastName";
            paramLastName.Value = entity.LastName;
            command.Parameters.Add(paramLastName);

            var paramEmail = command.CreateParameter();
            paramEmail.ParameterName = "@email";
            paramEmail.Value = entity.Email;
            command.Parameters.Add(paramEmail);

            var paramPhoneNumber = command.CreateParameter();
            paramPhoneNumber.ParameterName = "@phoneNumber";
            paramPhoneNumber.Value = entity.PhoneNumber;
            command.Parameters.Add(paramPhoneNumber);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Saved {result} instance");
        }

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

    public Volunteer Delete(long id)
    {
        Logger.Debug($"Deleting volunteer with id {id}");
        var volunteer = FindOne(id);
        if (volunteer == null)
        {
            Logger.Debug($"Volunteer with id {id} not found");
            return null!;
        }

        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "delete from Volunteers where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Deleted {result} instance");
        }

        Logger.Debug($"Exiting delete with volunteer {volunteer}");
        return volunteer;
    }

    public Volunteer Update(Volunteer entity)
    {
        Logger.Debug($"Updating volunteer {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "update Volunteers set username=@username, password=@password, firstName=@firstName, lastName=@lastName, email=@email, phoneNumber=@phoneNumber where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = entity.Id;
            command.Parameters.Add(paramId);

            var paramUsername = command.CreateParameter();
            paramUsername.ParameterName = "@username";
            paramUsername.Value = entity.Username;
            command.Parameters.Add(paramUsername);

            var paramPassword = command.CreateParameter();
            paramPassword.ParameterName = "@password";
            paramPassword.Value = entity.Password;
            command.Parameters.Add(paramPassword);

            var paramFirstName = command.CreateParameter();
            paramFirstName.ParameterName = "@firstName";
            paramFirstName.Value = entity.FirstName;
            command.Parameters.Add(paramFirstName);

            var paramLastName = command.CreateParameter();
            paramLastName.ParameterName = "@lastName";
            paramLastName.Value = entity.LastName;
            command.Parameters.Add(paramLastName);

            var paramEmail = command.CreateParameter();
            paramEmail.ParameterName = "@email";
            paramEmail.Value = entity.Email;
            command.Parameters.Add(paramEmail);

            var paramPhoneNumber = command.CreateParameter();
            paramPhoneNumber.ParameterName = "@phoneNumber";
            paramPhoneNumber.Value = entity.PhoneNumber;
            command.Parameters.Add(paramPhoneNumber);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Updated {result} instance");

            if (result == 0)
            {
                Logger.Debug($"Volunteer with id {entity.Id} not found for update");
                return entity;
            }
        }

        Logger.Debug($"Exiting update with entity {entity}");
        return null!;
    }
}

