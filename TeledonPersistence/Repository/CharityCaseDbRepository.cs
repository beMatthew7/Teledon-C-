using log4net;
using Microsoft.Data.Sqlite;
using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

public class CharityCaseDbRepository : ICharityCaseRepository
{
    private readonly string _connectionString;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(CharityCaseDbRepository));

    public CharityCaseDbRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public CharityCase FindOne(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM charityCases WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new CharityCase(
                reader.GetString(reader.GetOrdinal("name")),
                reader.GetDouble(reader.GetOrdinal("totalAmount")))
            { Id = id };
        }
        return null!;
    }

    public IEnumerable<CharityCase> FindAll()
    {
        var list = new List<CharityCase>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM charityCases";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new CharityCase(
                reader.GetString(reader.GetOrdinal("name")),
                reader.GetDouble(reader.GetOrdinal("totalAmount")))
            { Id = reader.GetInt64(reader.GetOrdinal("id")) });
        }
        return list;
    }

    public CharityCase Save(CharityCase entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO charityCases (name, totalAmount) VALUES (@name, @totalAmount)";
        command.Parameters.AddWithValue("@name",        entity.Name);
        command.Parameters.AddWithValue("@totalAmount", entity.TotalAmount);
        command.ExecuteNonQuery();
        using var idCmd = connection.CreateCommand();
        idCmd.CommandText = "SELECT last_insert_rowid()";
        entity.Id = (long)idCmd.ExecuteScalar()!;
        return entity;
    }

    public CharityCase Delete(long id)
    {
        var charityCase = FindOne(id);
        if (charityCase == null) return null!;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM charityCases WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
        return charityCase;
    }

    public CharityCase Update(CharityCase entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "UPDATE charityCases SET name=@name, totalAmount=@totalAmount WHERE id=@id";
        command.Parameters.AddWithValue("@id",          entity.Id);
        command.Parameters.AddWithValue("@name",        entity.Name);
        command.Parameters.AddWithValue("@totalAmount", entity.TotalAmount);
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? entity : null!;
    }
}