using log4net;
using Microsoft.Data.Sqlite;
using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

public class VolunteerDbRepository : IVolunteerRepository
{
    private readonly string _connectionString;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(VolunteerDbRepository));

    public VolunteerDbRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Volunteer FindByUsernameAndPassword(string username, string password)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        Logger.Debug("Finding volunteer with username: " + username);
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT * FROM Volunteers WHERE username=@username AND password=@password";
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@password", password);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Volunteer(
                reader.GetString(reader.GetOrdinal("username")),
                reader.GetString(reader.GetOrdinal("password")),
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("email")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) };
        }
        
        return null!;
    }

    public Volunteer FindOne(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Volunteers WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Volunteer(
                reader.GetString(reader.GetOrdinal("username")),
                reader.GetString(reader.GetOrdinal("password")),
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("email")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = id };
        }
        return null!;
    }

    public IEnumerable<Volunteer> FindAll()
    {
        var list = new List<Volunteer>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Volunteers";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Volunteer(
                reader.GetString(reader.GetOrdinal("username")),
                reader.GetString(reader.GetOrdinal("password")),
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("email")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) });
        }
        return list;
    }

    public Volunteer Save(Volunteer entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Volunteers (username, password, firstName, lastName, email, phoneNumber) " +
            "VALUES (@username, @password, @firstName, @lastName, @email, @phoneNumber)";
        command.Parameters.AddWithValue("@username",    entity.Username);
        command.Parameters.AddWithValue("@password",    entity.Password);
        command.Parameters.AddWithValue("@firstName",   entity.FirstName);
        command.Parameters.AddWithValue("@lastName",    entity.LastName);
        command.Parameters.AddWithValue("@email",       entity.Email);
        command.Parameters.AddWithValue("@phoneNumber", entity.PhoneNumber);
        command.ExecuteNonQuery();
        using var idCmd = connection.CreateCommand();
        idCmd.CommandText = "SELECT last_insert_rowid()";
        entity.Id = (long)idCmd.ExecuteScalar()!;
        return entity;
    }

    public Volunteer Delete(long id)
    {
        var volunteer = FindOne(id);
        if (volunteer == null) return null!;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Volunteers WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
        return volunteer;
    }

    public Volunteer Update(Volunteer entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "UPDATE Volunteers SET username=@username, password=@password, firstName=@firstName, " +
            "lastName=@lastName, email=@email, phoneNumber=@phoneNumber WHERE id=@id";
        command.Parameters.AddWithValue("@id",          entity.Id);
        command.Parameters.AddWithValue("@username",    entity.Username);
        command.Parameters.AddWithValue("@password",    entity.Password);
        command.Parameters.AddWithValue("@firstName",   entity.FirstName);
        command.Parameters.AddWithValue("@lastName",    entity.LastName);
        command.Parameters.AddWithValue("@email",       entity.Email);
        command.Parameters.AddWithValue("@phoneNumber", entity.PhoneNumber);
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? entity : null!;
    }

    public Volunteer FindByUsername(string username)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        Logger.Debug("Finding volunteer with username: " + username);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Volunteers WHERE username=@username";
        command.Parameters.AddWithValue("@username", username);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Volunteer(
                reader.GetString(reader.GetOrdinal("username")),
                reader.GetString(reader.GetOrdinal("password")),
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("email")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) };
        }
        return null!;
    }
}