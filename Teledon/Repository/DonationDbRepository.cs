using System.Data;
using log4net;
using Teledon.Domain;

namespace Teledon.Repository;

public class DonationDbRepository : IRepository<long, Donation>
{
    private readonly DbUtils _dbUtils;
    private static readonly ILog Logger = LogManager.GetLogger(typeof(DonationDbRepository));

    private readonly IDonorRepository _donorRepo;
    private readonly ICharityCaseRepository _charityCaseRepo;

    public DonationDbRepository(IDictionary<string, string> props, IDonorRepository donorRepo,
        ICharityCaseRepository charityCaseRepo)
    {
        Logger.Info($"Initializing DonationDbRepository with properties: {props}");
        _dbUtils = new DbUtils(props);
        _donorRepo = donorRepo;
        _charityCaseRepo = charityCaseRepo;
    }

    public Donation FindOne(long id)
    {
        Logger.Debug($"Finding donation by id {id}");
        var connection = _dbUtils.GetConnection();
        Donation? donation = null;

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Donations where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var amount = reader.GetDouble(reader.GetOrdinal("amount"));
                var dateStr = reader.GetString(reader.GetOrdinal("date"));
                var date = DateTime.Parse(dateStr);
                var donorId = reader.GetInt64(reader.GetOrdinal("donorId"));
                var charityCaseId = reader.GetInt64(reader.GetOrdinal("charityCaseId"));
                var donor = _donorRepo.FindOne(donorId);
                var charityCase = _charityCaseRepo.FindOne(charityCaseId);
                donation = new Donation(charityCase, donor, amount)
                {
                    Id = id,
                    Date = date
                };
            }
        }

        Logger.Debug($"Exiting with donation {donation}");
        return donation!;
    }

    public IEnumerable<Donation> FindAll()
    {
        Logger.Debug("Finding all donations");
        var connection = _dbUtils.GetConnection();
        var donations = new List<Donation>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "select * from Donations";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(reader.GetOrdinal("id"));
                var amount = reader.GetDouble(reader.GetOrdinal("amount"));
                var dateStr = reader.GetString(reader.GetOrdinal("date"));
                var date = DateTime.Parse(dateStr);
                var donorId = reader.GetInt64(reader.GetOrdinal("donorId"));
                var charityCaseId = reader.GetInt64(reader.GetOrdinal("charityCaseId"));
                var donor = _donorRepo.FindOne(donorId);
                var charityCase = _charityCaseRepo.FindOne(charityCaseId);
                var donation = new Donation(charityCase, donor, amount)
                {
                    Id = id,
                    Date = date
                };
                donations.Add(donation);
            }
        }

        Logger.Debug($"Exiting with {donations}");
        return donations;
    }

    public Donation Save(Donation entity)
    {
        Logger.Debug($"Saving donation {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "insert into Donations (amount, date, donorId, charityCaseId) values (@amount, @date, @donorId, @charityCaseId)";

            var paramAmount = command.CreateParameter();
            paramAmount.ParameterName = "@amount";
            paramAmount.Value = entity.Amount;
            command.Parameters.Add(paramAmount);

            var paramDate = command.CreateParameter();
            paramDate.ParameterName = "@date";
            paramDate.Value = entity.Date.ToString("o");
            command.Parameters.Add(paramDate);

            var paramDonorId = command.CreateParameter();
            paramDonorId.ParameterName = "@donorId";
            paramDonorId.Value = entity.Donor.Id;
            command.Parameters.Add(paramDonorId);

            var paramCharityCaseId = command.CreateParameter();
            paramCharityCaseId.ParameterName = "@charityCaseId";
            paramCharityCaseId.Value = entity.CharityCase.Id;
            command.Parameters.Add(paramCharityCaseId);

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

    public Donation Delete(long id)
    {
        Logger.Debug($"Deleting donation with id {id}");
        var donation = FindOne(id);
        if (donation == null)
        {
            Logger.Debug($"Donation with id {id} not found");
            return null!;
        }

        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "delete from Donations where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = id;
            command.Parameters.Add(paramId);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Deleted {result} instance");
        }

        Logger.Debug($"Exiting delete with donation {donation}");
        return donation;
    }

    public Donation Update(Donation entity)
    {
        Logger.Debug($"Updating donation {entity}");
        var connection = _dbUtils.GetConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "update Donations set amount=@amount, date=@date, donorId=@donorId, charityCaseId=@charityCaseId where id=@id";

            var paramId = command.CreateParameter();
            paramId.ParameterName = "@id";
            paramId.Value = entity.Id;
            command.Parameters.Add(paramId);

            var paramAmount = command.CreateParameter();
            paramAmount.ParameterName = "@amount";
            paramAmount.Value = entity.Amount;
            command.Parameters.Add(paramAmount);

            var paramDate = command.CreateParameter();
            paramDate.ParameterName = "@date";
            paramDate.Value = entity.Date.ToString("o");
            command.Parameters.Add(paramDate);

            var paramDonorId = command.CreateParameter();
            paramDonorId.ParameterName = "@donorId";
            paramDonorId.Value = entity.Donor.Id;
            command.Parameters.Add(paramDonorId);

            var paramCharityCaseId = command.CreateParameter();
            paramCharityCaseId.ParameterName = "@charityCaseId";
            paramCharityCaseId.Value = entity.CharityCase.Id;
            command.Parameters.Add(paramCharityCaseId);

            var result = command.ExecuteNonQuery();
            Logger.Info($"Updated {result} instance");

            if (result == 0)
            {
                Logger.Debug($"Donation with id {entity.Id} not found for update");
                return entity;
            }
        }

        Logger.Debug($"Exiting update with entity {entity}");
        return null!;
    }
}