using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

/// <summary>
/// Specialized repository for Donor entities.
/// </summary>
public interface IDonorRepository : IRepository<long, Donor>
{
    /// <summary>
    /// Searches for donors whose name contains the given substring.
    /// </summary>
    /// <param name="nameSubstring">part of the donor's name</param>
    /// <returns>the list of donors whose name contains the given substring</returns>
    IEnumerable<Donor> FindByNameContaining(string nameSubstring);
}