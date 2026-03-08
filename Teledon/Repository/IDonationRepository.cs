using Teledon.Domain;

namespace Teledon.Repository;

/// <summary>
/// Specialized repository for Donation entities.
/// </summary>
public interface IDonationRepository : IRepository<long, Donation>
{
    /// <summary>
    /// Returns all donations for a given charity case.
    /// </summary>
    /// <param name="charityCaseId">the id of the charity case</param>
    /// <returns>the donations for the given charity case</returns>
    IEnumerable<Donation> FindByCharityCaseId(long charityCaseId);

    /// <summary>
    /// Returns the total amount donated for a given charity case.
    /// </summary>
    /// <param name="charityCaseId">the id of the charity case</param>
    /// <returns>the total donated amount</returns>
    double GetTotalAmountForCharityCase(long charityCaseId);
}