using log4net;
using Microsoft.Data.Sqlite;
using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

public class DonationDbRepository : IDonationRepository
{
    private readonly string _connectionString;
    private readonly IDonorRepository _donorRepo;
    private readonly ICharityCaseRepository _charityCaseRepo;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(DonationDbRepository));

    public DonationDbRepository(string connectionString,
        IDonorRepository donorRepo, ICharityCaseRepository charityCaseRepo)
    {
        _connectionString = connectionString;
        _donorRepo        = donorRepo;
        _charityCaseRepo  = charityCaseRepo;
    }

    public Donation FindOne(long id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Donations WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            var donor       = _donorRepo.FindOne(reader.GetInt64(reader.GetOrdinal("donorId")));
            var charityCase = _charityCaseRepo.FindOne(reader.GetInt64(reader.GetOrdinal("charityCaseId")));
            return new Donation(charityCase, donor, reader.GetDouble(reader.GetOrdinal("amount")))
            {
                Id   = id,
                Date = DateTime.Parse((string)reader.GetString(reader.GetOrdinal("date")))
            };
        }
        return null!;
    }

    public IEnumerable<Donation> FindAll()
    {
        var list = new List<Donation>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Donations";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var donor       = _donorRepo.FindOne(reader.GetInt64(reader.GetOrdinal("donorId")));
            var charityCase = _charityCaseRepo.FindOne(reader.GetInt64(reader.GetOrdinal("charityCaseId")));
            list.Add(new Donation(charityCase, donor, reader.GetDouble(reader.GetOrdinal("amount")))
            {
                Id   = reader.GetInt64(reader.GetOrdinal("id")),
                Date = DateTime.Parse((string)reader.GetString(reader.GetOrdinal("date")))
            });
        }
        return list;
    }

    public Donation Save(Donation entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Donations (amount, date, donorId, charityCaseId) " +
            "VALUES (@amount, @date, @donorId, @charityCaseId)";
        command.Parameters.AddWithValue("@amount",       entity.Amount);
        command.Parameters.AddWithValue("@date",         entity.Date.ToString("o"));
        command.Parameters.AddWithValue("@donorId",      entity.Donor.Id);
        command.Parameters.AddWithValue("@charityCaseId", entity.CharityCase.Id);
        command.ExecuteNonQuery();
        using var idCmd = connection.CreateCommand();
        idCmd.CommandText = "SELECT last_insert_rowid()";
        entity.Id = (long)idCmd.ExecuteScalar()!;
        return entity;
    }

    public Donation Delete(long id)
    {
        var donation = FindOne(id);
        if (donation == null) return null!;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Donations WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
        return donation;
    }

    public Donation Update(Donation entity)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "UPDATE Donations SET amount=@amount, date=@date, " +
            "donorId=@donorId, charityCaseId=@charityCaseId WHERE id=@id";
        command.Parameters.AddWithValue("@id",           entity.Id);
        command.Parameters.AddWithValue("@amount",       entity.Amount);
        command.Parameters.AddWithValue("@date",         entity.Date.ToString("o"));
        command.Parameters.AddWithValue("@donorId",      entity.Donor.Id);
        command.Parameters.AddWithValue("@charityCaseId", entity.CharityCase.Id);
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? entity : null!;
    }
}