using log4net;
using Microsoft.Data.Sqlite;
using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

public class DonorDbRepository : IDonorRepository
{
    private readonly string _connectionString;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(DonorDbRepository));

    public DonorDbRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Donor FindOne(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Donors WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Donor(
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("address")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = id };
        }
        return null!;
    }

    public IEnumerable<Donor> FindAll()
    {
        var donors = new List<Donor>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Donors";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            donors.Add(new Donor(
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("address")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) });
        }
        return donors;
    }

    public Donor Save(Donor entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Donors (firstName, lastName, address, phoneNumber) " +
            "VALUES (@firstName, @lastName, @address, @phoneNumber)";
        command.Parameters.AddWithValue("@firstName",   entity.FirstName);
        command.Parameters.AddWithValue("@lastName",    entity.LastName);
        command.Parameters.AddWithValue("@address",     entity.Address);
        command.Parameters.AddWithValue("@phoneNumber", entity.PhoneNumber);
        command.ExecuteNonQuery();
        using var idCmd = connection.CreateCommand();
        idCmd.CommandText = "SELECT last_insert_rowid()";
        entity.Id = (long)idCmd.ExecuteScalar()!;
        return entity;
    }

    public Donor Delete(long id)
    {
        var donor = FindOne(id);
        if (donor == null) return null!;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Donors WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
        return donor;
    }

    public Donor Update(Donor entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "UPDATE Donors SET firstName=@firstName, lastName=@lastName, " +
            "address=@address, phoneNumber=@phoneNumber WHERE id=@id";
        command.Parameters.AddWithValue("@id",          entity.Id);
        command.Parameters.AddWithValue("@firstName",   entity.FirstName);
        command.Parameters.AddWithValue("@lastName",    entity.LastName);
        command.Parameters.AddWithValue("@address",     entity.Address);
        command.Parameters.AddWithValue("@phoneNumber", entity.PhoneNumber);
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? entity : null!;
    }

    public IEnumerable<Donor> FindByNameContaining(string nameSubstring)
    {
        var donors = new List<Donor>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT * FROM Donors WHERE firstName LIKE @name OR lastName LIKE @name";
        command.Parameters.AddWithValue("@name", $"%{nameSubstring}%");
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            donors.Add(new Donor(
                reader.GetString(reader.GetOrdinal("firstName")),
                reader.GetString(reader.GetOrdinal("lastName")),
                reader.GetString(reader.GetOrdinal("address")),
                reader.GetString(reader.GetOrdinal("phoneNumber")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) });
        }
        return donors;
    }
}